using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Primitives;

namespace ERP.MasterData.Domain.Categories;

public sealed record ItemCategoryChanged(Guid EventId, DateTimeOffset OccurredAt, Guid CategoryId, string CategoryCode, ChangeKind Change, IReadOnlyList<string> ChangedProperties)
    : DomainEvent(EventId, OccurredAt);