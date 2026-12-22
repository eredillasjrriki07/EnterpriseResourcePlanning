using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;

namespace MasterData.Application.BusinessPartners.Relationships;

public sealed class ChangeRelationshipValidityHandler(
    IPartyRelationshipRepository relationships,
    IClock clock,
    IUnitOfWork uow
)
{
    public async Task HandleAsync(Guid relationshipId, ChangeRelationshipValidityRequest input, CancellationToken ct)
    {
        var relationship = await relationships.GetByIdAsync(relationshipId, ct)
            ?? throw ApplicationErrors.RelationshipNotFound();

        relationships.SetExpectedVersion(relationship, input.Version);
        relationship.ChangeValidity(input.ValidFrom, input.ValidTo, clock);

        await uow.SaveChangesAsync(ct);
    }
}
