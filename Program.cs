using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/mobile/v1/screens/crm.customers.list", () =>
{
    return Results.Ok(new ScreenTree
    {
        ProtocolVersion = "2026-05",
        Screen = new ScreenDto
        {
            Key = "crm.customers.list",
            Title = "Customers",
            Revision = "42"
        },
        Body = new List<BodyItem>
        {
            new BodyItem
            {
                Id = "customers",
                Type = "core.list.v1",
                DataSource = new DataSourceDto
                {
                    Url = "/mobile/v1/data/customers?status=active"
                },
                ItemTemplate = new ItemTemplateDto
                {
                    Type = "crm.customerRow.v1",
                    Bindings = new ItemBindings
                    {
                        Title = "$item.name",
                        Subtitle = "$item.company",
                        Badge = "$item.status"
                    }
                },
                Actions = new BodyActions
                {
                    OnTap = "openCustomer",
                    OnLongPress = "openCustomerMenu"
                }
            }
        },
        Actions = new ScreenActions
        {
            OpenCustomer = new ServerAction
            {
                Type = "server.invoke.v1",
                Endpoint = "/mobile/v1/actions/open-customer"
            },
            OpenCustomerMenu = new ServerAction
            {
                Type = "server.invoke.v1",
                Endpoint = "/mobile/v1/actions/customer-menu"
            }
        }
    });
}).Produces<ScreenTree>(200);

app.MapGet("/mobile/v1/data/customers", (string? status) =>
{
    var allCustomers = new List<CustomerDto>
    {
        new CustomerDto
        {
            Id = "1",
            Name = "Juan Dela Cruz",
            Company = "Acme Corp",
            Status = "active"
        },
        new CustomerDto
        {
            Id = "2",
            Name = "Maria Santos",
            Company = "Globex Inc",
            Status = "inactive"
        },
        new CustomerDto
        {
            Id = "3",
            Name = "John Smith",
            Company = "Initech",
            Status = "active"
        }
    };

    var filtered = string.IsNullOrWhiteSpace(status)
        ? allCustomers
        : allCustomers.Where(x => x.Status == status);

    return Results.Ok(filtered);
}).Produces<List<CustomerDto>>(200);

app.MapPost("/mobile/v1/actions/customer-menu", (CustomerMenuRequest req) =>
{
    var customerId = req.Context.CustomerId;

    if (string.IsNullOrWhiteSpace(customerId))
    {
        return Results.BadRequest(new
        {
            message = "customerId is required"
        });
    }

    var response = new CustomerMenuResponse
    {
        BundleId = Guid.NewGuid().ToString(),
        Instruction = new CustomerMenuInstruction
        {
            Id = "open-customer-menu",
            Type = "ui.openBottomSheet.v1",
            Payload = new CustomerBottomSheet
            {
                Title = "Customer actions",
                Items = new List<CustomerMenuItem>
                {
                    new CustomerMenuItem
                    {
                        Id = "edit",
                        Label = "Edit",
                        Action = new CustomerAction
                        {
                            Type = "server.invoke.v1",
                            Endpoint = "/mobile/v1/actions/edit-customer",
                            Payload = new CustomerActionPayload
                            {
                                CustomerId = customerId
                            }
                        }
                    },
                    new CustomerMenuItem
                    {
                        Id = "archive",
                        Label = "Archive",
                        Tone = "danger",
                        Confirmation = new CustomerConfirmation
                        {
                            Title = "Archive customer?",
                            Message = "Customer will become inactive."
                        },
                        Action = new CustomerAction
                        {
                            Type = "server.invoke.v1",
                            Endpoint = "/mobile/v1/actions/archive-customer",
                            Payload = new CustomerActionPayload
                            {
                                CustomerId = customerId
                            }
                        }
                    }
                }
            }
        }
    };

    return Results.Ok(response);
}).Produces<CustomerMenuResponse>(200);

app.Run();