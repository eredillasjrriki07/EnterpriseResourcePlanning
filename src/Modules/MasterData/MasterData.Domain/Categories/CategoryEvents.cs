using ERP.SharedKernel.Primitives;
using MasterData.Domain.Common;

namespace MasterData.Domain.Categories;

public sealed record ItemCategoryChanged(Guid EventId, DateTimeOffset OccurredAt, Guid CategoryId, string CategoryCode, ChangeKind Change, IReadOnlyList<string> ChangedProperties)
    : DomainEvent(EventId, OccurredAt);