using ERP.SharedKernel.Primitives;
using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Application.Items;
using MasterData.Contracts.Permissions;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;
using MasterData.Domain.Items;
using MasterData.Domain.Support;

namespace MasterData.Application.Imports;

public sealed class ItemImporter(
    IItemRepository items,
    ItemBuilder builder,
    ICategoryQueries categories,
    IUomQueries units,
    CodeGenerator codes
) : IRowImporter
{
    private const string AttributePrefix = "attr:";
    private static readonly ItemCode PreviewCode = ItemCode.Create("PREVIEW");

    private readonly Dictionary<string, Guid?> _categoryIds = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Guid?> _unitIds = new(StringComparer.OrdinalIgnoreCase);

    public ImportEntityKind Kind => ImportEntityKind.Item;
    public string ImportPermission => MasterDataPermissions.ItemsImport;
    public IReadOnlyList<string> RequiredColumns => ["Name", "ItemType"];

    // Attributes have one column each: "attr:COLOR"
    public IReadOnlyList<string> OptionalColumns =>
    [
        "ItemCode", "Description", "CategoryCode", "BaseUom", "SalesUom", "PurchaseUom",
        "IsSellable", "IsPurchasable", "Gtin", "Barcode"
    ];

    public async Task<IReadOnlyList<ImportRowData>> RunAsync(ImportTable table, ImportRunMode mode, CancellationToken ct)
    {
        var results = new List<ImportRowData>();
        var seenCodes = new HashSet<string>();
        var seenIdentifiers = new HashSet<string>();

        // Codes typed in the file are taken, even by a row further down
        var typedCodes = table.Rows
            .Select(row => row.Text("ItemCode")?.ToUpperInvariant())
            .OfType<string>()
            .ToHashSet();

        foreach (var row in table.Rows)
        {
            var typedCode = row.Text("ItemCode");
            var key = typedCode ?? row.Text("Name");

            try
            {
                var code = typedCode is null ? PreviewCode : ItemCode.Create(typedCode);

                if (typedCode is not null &&
                    (!seenCodes.Add(code.Value) || await items.CodeExistsAsync(code.Value, ct)))
                {
                    results.Add(new(row.Number, ImportRowOutcome.Skipped, key, null, "The item code already exists."));
                    continue;
                }

                var request = await ToRequestAsync(row, ct);
                var item = await builder.BuildAsync(request, code, ct);

                // Rows of the same file are not in the database yet, so compare them with each other too
                if (item.Identifiers.Any(i => !seenIdentifiers.Add($"{i.Type}|{i.Value}|{i.Scope}")))
                    throw ApplicationErrors.ItemIdentifierTaken();

                if (mode.Apply)
                    items.Add(typedCode is not null ? item : await builder.BuildAsync(request, await NextCodeAsync(typedCodes, ct), ct));

                results.Add(new(row.Number, ImportRowOutcome.Created, key, null, null));
            }
            catch (DomainException ex)
            {
                results.Add(new(row.Number, ImportRowOutcome.Failed, key, ex.Code, ex.Message));
            }
        }

        return results;
    }

    private async Task<ItemCode> NextCodeAsync(HashSet<string> typedCodes, CancellationToken ct) =>
        ItemCode.Create(await codes.NextItemCodeAsync(
            async value => typedCodes.Contains(value) || await items.CodeExistsAsync(value, ct), ct));

    private async Task<CreateItemRequest> ToRequestAsync(ImportRow row, CancellationToken ct)
    {
        var baseUom = await UnitIdAsync(row, "BaseUom", ct);
        var salesUom = await UnitIdAsync(row, "SalesUom", ct);
        var purchaseUom = await UnitIdAsync(row, "PurchaseUom", ct);

        if (baseUom is null && (salesUom ?? purchaseUom) is not null)
            throw MasterDataErrors.BaseUomRequired();

        var identifiers = new List<ItemIdentifierInput>();
        if (row.Text("Gtin") is { } gtin) identifiers.Add(new(ItemIdentifierType.Gtin, gtin, null, true));
        if (row.Text("Barcode") is { } barcode) identifiers.Add(new(ItemIdentifierType.Barcode, barcode, null, true));

        return new CreateItemRequest(
            null, // the code is passed to the builder
            row.Text("Name") ?? string.Empty,
            row.Text("Description"),
            row.Choice<ItemType>("ItemType"),
            await CategoryIdAsync(row, ct),
            row.Flag("IsSellable", true),
            row.Flag("IsPurchasable", true),
            baseUom is { } id ? new UnitProfileInput(id, salesUom, purchaseUom, null) : null,
            null,
            identifiers,
            row.WithPrefix(AttributePrefix)
        );
    }

    private async Task<Guid?> CategoryIdAsync(ImportRow row, CancellationToken ct)
    {
        if (row.Text("CategoryCode") is not { } code)
            return null;

        if (!_categoryIds.TryGetValue(code, out var id))
            _categoryIds[code] = id = await categories.FindIdByCodeAsync(code.ToUpperInvariant(), ct);

        return id ?? throw ValidationException.ForField("CategoryCode", $"Category '{code}' was not found.");
    }

    private async Task<Guid?> UnitIdAsync(ImportRow row, string column, CancellationToken ct)
    {
        if (row.Text(column) is not { } code)
            return null;

        if (!_unitIds.TryGetValue(code, out var id))
            _unitIds[code] = id = await units.FindUnitIdByCodeAsync(code.ToUpperInvariant(), ct);

        return id ?? throw ValidationException.ForField(column, $"{column}: unit '{code}' was not found.");
    }
}
