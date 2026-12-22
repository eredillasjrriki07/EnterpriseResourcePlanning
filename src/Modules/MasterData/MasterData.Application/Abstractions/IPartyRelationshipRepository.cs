using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Common;

namespace MasterData.Application.Abstractions;

public interface IPartyRelationshipRepository : IRepository<PartyRelationship>
{
    Task<bool> ExistsAsync(Guid fromPartyId, Guid toPartyId, RelationshipType type, CancellationToken ct);

    // Every ancestor along ParentOrganization links, without the partner itself
    Task<IReadOnlyCollection<Guid>> GetAncestorIdsAsync(Guid partnerId, CancellationToken ct);

    void Remove(PartyRelationship relationship);
}
