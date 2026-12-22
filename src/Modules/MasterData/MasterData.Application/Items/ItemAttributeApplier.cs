using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Domain.Categories;
using MasterData.Domain.Items;

namespace MasterData.Application.Items;

// Sets, clears and checks an item's attributes against its category. Shared by create, update, reactivate and import.
public sealed class ItemAttributeApplier(
    IAttributeDefinitionRepository attributes,
    IItemCategoryRepository categories,
    IClock clock
)
{
    private IReadOnlyList<AttributeDefinition>? _definitions; // loaded once per request, an import calls this per row

    public async Task ApplyAsync(Item item, IReadOnlyDictionary<string, string?>? values, CancellationToken ct)
    {
        var definitions = _definitions ??= await attributes.GetAllAsync(ct);

        var path = item.PrimaryCategoryId is { } categoryId
            ? await categories.GetPathIdsAsync(categoryId, ct)
            : [];

        item.PruneInapplicableAttributes(definitions, path, clock);

        foreach (var (code, value) in values ?? new Dictionary<string, string?>())
        {
            var definition = definitions.FirstOrDefault(d => string.Equals(d.Code, code.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw ValidationException.ForField("attributes", $"'{code}' is not a known attribute.");

            if (string.IsNullOrWhiteSpace(value)) item.ClearAttributeValue(definition, clock);
            else item.SetAttributeValue(definition, value, path, clock);
        }

        item.EnsureRequiredAttributes(definitions, path);
    }
}
