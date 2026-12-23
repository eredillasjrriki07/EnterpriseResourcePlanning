using MasterData.Application.BusinessPartners;
using MasterData.Application.Items;
using MasterData.Domain.Common;

namespace MasterData.Api.Controllers;

// Used by the customer and supplier lists too, where the endpoint decides the role
public class PartnerSearchQuery
{
    public string? Text { get; set; }
    public PartyStatus? Status { get; set; }
    public PartyType? PartyType { get; set; }
    public string? CountryCode { get; set; }
    public string? Classification { get; set; }
    public string? Identifier { get; set; }
    public DateTimeOffset? UpdatedFrom { get; set; }
    public DateTimeOffset? UpdatedTo { get; set; }
    public string? SortBy { get; set; }
    public bool Descending { get; set; }
    public int? Page { get; set; }
    public int? Size { get; set; }

    internal SearchBusinessPartnersRequest ToRequest(RoleType? role) => new(
        Text, role, Status, PartyType, CountryCode, Classification, Identifier,
        UpdatedFrom, UpdatedTo, SortBy, Descending, Page, Size);
}

public sealed class BusinessPartnerSearchQuery : PartnerSearchQuery
{
    public RoleType? Role { get; set; }

    internal SearchBusinessPartnersRequest ToRequest() => ToRequest(Role);
}

public sealed class ItemSearchQuery
{
    public string? Text { get; set; }
    public ItemStatus? Status { get; set; }
    public ItemType? ItemType { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? UomId { get; set; }
    public bool? IsSellable { get; set; }
    public bool? IsPurchasable { get; set; }
    public bool? IsStockTracked { get; set; }
    public DateTimeOffset? UpdatedFrom { get; set; }
    public DateTimeOffset? UpdatedTo { get; set; }
    public string? SortBy { get; set; }
    public bool Descending { get; set; }
    public int? Page { get; set; }
    public int? Size { get; set; }

    internal SearchItemsRequest ToRequest() => new(
        Text, Status, ItemType, CategoryId, UomId, IsSellable, IsPurchasable, IsStockTracked,
        UpdatedFrom, UpdatedTo, SortBy, Descending, Page, Size);
}

public sealed class ImportSearchQuery
{
    public ImportEntityKind? EntityKind { get; set; }
    public ImportBatchStatus? Status { get; set; }
    public int? Page { get; set; }
    public int? Size { get; set; }
}

public class RecordHistoryQuery
{
    public Guid? ActorId { get; set; }
    public string? Action { get; set; }
    public DateTimeOffset? From { get; set; }
    public DateTimeOffset? To { get; set; }
    public bool Descending { get; set; } = true;   // newest first
    public int? Page { get; set; }
    public int? Size { get; set; }
}

public sealed class AuditHistoryQuery : RecordHistoryQuery
{
    public string? SubjectType { get; set; }
    public Guid? SubjectId { get; set; }
}
