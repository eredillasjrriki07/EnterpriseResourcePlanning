namespace Identity.Contracts;

public enum ActorType { User, ServiceAccount, System }

// Plain version of a scope for other modules. Only Global is used in the MVP.
public sealed record ScopeRef(string Type, Guid? Id)
{
    public static readonly ScopeRef Global = new("Global", null);
}

public interface ICurrentActor
{
    bool IsAuthenticated { get; }
    Guid Id { get; }
    ActorType Type { get; }
    Guid? SessionId { get; }
    Guid? ActingFor { get; } // stays empty until delegation (Phase 3)

    bool Has(string permission); // same as Has(permission, ScopeRef.Global)
    bool Has(string permission, ScopeRef scope);
}
