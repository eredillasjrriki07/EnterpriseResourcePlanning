namespace Identity.Application.Abstractions;

public interface IPermissionCatalog
{
    // Codes that exist in code today. Obsolete codes are left out.
    Task<IReadOnlySet<string>> GetActiveCodesAsync(CancellationToken ct);
}
