using MasterData.Application.Abstractions;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Repositories;

public sealed class PartyRelationshipRepository(MasterDataDbContext db)
    : Repository<PartyRelationship>(db), IPartyRelationshipRepository
{
    public Task<bool> ExistsAsync(Guid fromPartyId, Guid toPartyId, RelationshipType type, CancellationToken ct) =>
        Db.PartyRelationships.AnyAsync(
            r => r.FromPartyId == fromPartyId && r.ToPartyId == toPartyId && r.RelationshipType == type, ct);

    // One query per level: parents, then grandparents... An organization can have more than one parent.
    public async Task<IReadOnlyCollection<Guid>> GetAncestorIdsAsync(Guid partnerId, CancellationToken ct)
    {
        var ancestors = new HashSet<Guid>();
        List<Guid> level = [partnerId];

        while (level.Count > 0)
        {
            var parents = await Db.PartyRelationships
                .AsNoTracking()
                .Where(r => r.RelationshipType == RelationshipType.ParentOrganization && level.Contains(r.FromPartyId))
                .Select(r => r.ToPartyId)
                .Distinct()
                .ToListAsync(ct);

            // Only the ones not seen before, so this ends even if the data ever contained a cycle
            level = parents.Where(id => id != partnerId && ancestors.Add(id)).ToList();
        }

        return ancestors;
    }

    public void Remove(PartyRelationship relationship) => Db.PartyRelationships.Remove(relationship);
}
