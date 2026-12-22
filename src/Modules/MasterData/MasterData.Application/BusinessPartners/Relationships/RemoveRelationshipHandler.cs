using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.Relationships;

public sealed class RemoveRelationshipHandler(
    IPartyRelationshipRepository relationships,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid relationshipId, CancellationToken ct)
    {
        var relationship = await relationships.GetByIdAsync(relationshipId, ct)
            ?? throw ApplicationErrors.RelationshipNotFound();

        relationship.MarkRemoved(clock); // raises the event before the row is gone
        relationships.Remove(relationship);

        await uow.SaveChangesAsync(ct);
    }
}
