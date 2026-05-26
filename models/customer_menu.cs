public class CustomerMenuRequest
{
    public string ScreenKey { get; set; } = default!;
    public string ActionId { get; set; } = default!;
    public CustomerMenuContext Context { get; set; } = default!;
}

public class CustomerMenuContext
{
    public string CustomerId { get; set; } = default!;
}

public class CustomerMenuResponse
{
    public string BundleId { get; set; } = default!;
    public CustomerMenuInstruction Instruction { get; set; } = default!;
}

public class CustomerMenuInstruction
{
    public string Id { get; set; } = default!;
    public string Type { get; set; } = default!;
    public CustomerBottomSheet Payload { get; set; } = default!;
}

public class CustomerBottomSheet
{
    public string Title { get; set; } = default!;
    public List<CustomerMenuItem> Items { get; set; } = new();
}

public class CustomerMenuItem
{
    public string Id { get; set; } = default!;
    public string Label { get; set; } = default!;
    public string? Tone { get; set; }
    public CustomerAction Action { get; set; } = default!;
    public CustomerConfirmation? Confirmation { get; set; }
}

public class CustomerAction
{
    public string Type { get; set; } = default!;
    public string Endpoint { get; set; } = default!;
    public CustomerActionPayload Payload { get; set; } = default!;
}

public class CustomerActionPayload
{
    public string CustomerId { get; set; } = default!;
}

public class CustomerConfirmation
{
    public string Title { get; set; } = default!;
    public string Message { get; set; } = default!;
}