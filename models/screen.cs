public class ScreenTree
{
    public string ProtocolVersion { get; set; } = default!;
    public ScreenDto Screen { get; set; } = default!;

    public List<BodyItem>? Body { get; set; }
    public ScreenActions? Actions { get; set; }
}

public class ScreenDto
{
    public string Key { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Revision { get; set; } = default!;
}

public class BodyItem
{
    public string Id { get; set; } = default!;
    public string Type { get; set; } = default!;
    public DataSourceDto DataSource { get; set; } = default!;
    public ItemTemplateDto ItemTemplate { get; set; } = default!;
    public BodyActions Actions { get; set; } = default!;
}

public class DataSourceDto
{
    public string Url { get; set; } = default!;
}

public class ItemTemplateDto
{
    public string Type { get; set; } = default!;
    public ItemBindings Bindings { get; set; } = default!;
}

public class ItemBindings
{
    public string Title { get; set; } = default!;
    public string Subtitle { get; set; } = default!;
    public string Badge { get; set; } = default!;
}

public class ScreenActions
{
    public ServerAction OpenCustomer { get; set; } = default!;
    public ServerAction OpenCustomerMenu { get; set; } = default!;
}

public class ServerAction
{
    public string Type { get; set; } = default!;
    public string Endpoint { get; set; } = default!;
}

public class BodyActions
{
    public string OnTap { get; set; } = default!;
    public string OnLongPress { get; set; } = default!;
}