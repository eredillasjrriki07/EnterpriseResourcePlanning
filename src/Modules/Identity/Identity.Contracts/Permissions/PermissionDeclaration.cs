namespace Identity.Contracts.Permissions;

public sealed record PermissionDeclaration(
    string Code,                                        // "sales.invoice.submit"
    string Description,                                 // shown in the role editor
    string? ScopeType = null,                           // Phase 2: "Warehouse", "Branch"...
    bool Delegable = false,                             // Phase 3
    string? FieldGroup = null,                          // Phase 3
    IReadOnlyCollection<string>? Requires = null        // Phase 3: "edit requires view"
);      