using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.Common;

/// <summary>
/// Guid v7 identity plus audit metadata (spec 4.1). Concurrency uses the PostgreSQL xmin
/// shadow property, mapped in Infrastructure, so there is no version field here.
/// </summary>
public abstract class MasterDataAggregateRoot : AggregateRoot<Guid>
{
    protected MasterDataAggregateRoot() { }

    protected MasterDataAggregateRoot(Guid id, DateTimeOffset now) : base(id)
    {
        CreatedAt = now;
        UpdatedAt = now;
    }

    public DateTimeOffset CreatedAt { get; private set; }
    public Guid? CreatedBy { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public Guid? UpdatedBy { get; private set; }

    protected void Touch(DateTimeOffset now) => UpdatedAt = now;

    /// <summary>Called by the SaveChanges interceptor in Infrastructure.</summary>
    public void StampActor(Guid? actorId, bool isNew)
    {
        if (isNew) CreatedBy = actorId;
        UpdatedBy = actorId;
    }
}