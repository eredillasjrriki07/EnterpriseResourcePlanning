using MasterData.Domain.Items;

namespace MasterData.Application.Abstractions;

public interface ISupplierItemReferenceRepository : IRepository<SupplierItemReference>
{
    Task<bool> ExistsAsync(Guid supplierPartnerId, Guid itemId, CancellationToken ct);
    Task<bool> SupplierCodeExistsAsync(Guid supplierPartnerId, string supplierItemCode, Guid excludingId, CancellationToken ct);
    Task<IReadOnlyList<SupplierItemReference>> GetPreferredForItemAsync(Guid itemId, CancellationToken ct);
    void Remove(SupplierItemReference reference);
}
