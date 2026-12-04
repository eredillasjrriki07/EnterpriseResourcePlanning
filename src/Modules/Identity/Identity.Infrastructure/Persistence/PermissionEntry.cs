namespace Identity.Infrastructure.Persistence;

public sealed class PermissionEntry
{
    public string Code { get; private set; } = default!;          // "sales.invoice.submit"
    public string Description { get; private set; } = default!;
    public bool IsObsolete { get; private set; }

    private PermissionEntry() { }   // EF Core

    public PermissionEntry(string code, string description)
    {
        Code = code;
        Description = description;
    }

    // The code is declared in code today, so it's current (even if it was obsolete before)
    public void Update(string description)
    {
        Description = description;
        IsObsolete = false;
    }

    // The code is stored here, but no module declares it anymore
    public void MarkObsolete() => IsObsolete = true;
}