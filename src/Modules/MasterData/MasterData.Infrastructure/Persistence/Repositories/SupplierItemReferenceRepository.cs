using MasterData.Application.Abstractions;
using MasterData.Domain.Items;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence.Repositories;

public sealed class SupplierItemReferenceRepository(MasterDataDbContext db)
    : Repository<SupplierItemReference>(db), ISupplierItemReferenceRepository
{
    public Task<bool> ExistsAsync(Guid supplierPartnerId, Guid itemId, CancellationToken ct) =>
        Db.SupplierItemReferences.AnyAsync(r => r.SupplierPartnerId == supplierPartnerId && r.ItemId == itemId, ct);

    public Task<bool> SupplierCodeExistsAsync(
        Guid supplierPartnerId, string supplierItemCode, Guid excludingId, CancellationToken ct) =>
        Db.SupplierItemReferences.AnyAsync(
            r => r.SupplierPartnerId == supplierPartnerId &&
                 r.SupplierItemCode == supplierItemCode &&
                 r.Id != excludingId,
            ct);

    public async Task<IReadOnlyList<SupplierItemReference>> GetPreferredForItemAsync(Guid itemId, CancellationToken ct) =>
        await Db.SupplierItemReferences.Where(r => r.ItemId == itemId && r.IsPreferred).ToListAsync(ct);

    public void Remove(SupplierItemReference reference) => Db.SupplierItemReferences.Remove(reference);
}
