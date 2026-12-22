using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Primitives;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.Items;

public sealed record ItemIdentifierData(ItemIdentifierType Type, string Value, string? Scope, bool IsPrimary);

/// <summary>
/// GTIN, barcode, manufacturer part number. Unique within type and scope across items (checked in Application).
/// Scope is the manufacturer or issuing organization for part numbers, and empty for GTIN or barcode.
/// </summary>
public sealed class ItemIdentifier : Entity<Guid>
{
    public Guid ItemId { get; private set; }
    public ItemIdentifierType Type { get; private set; }
    public string Value { get; private set; } = null!;
    public string Scope { get; private set; } = "";
    public bool IsPrimary { get; internal set; }

    private ItemIdentifier() { }

    private ItemIdentifier(Guid itemId, ItemIdentifierData d) : base(GuidV7.New())
    {
        ItemId = itemId;
        Apply(d);
    }

    internal static ItemIdentifier Create(Guid itemId, ItemIdentifierData d) => new(itemId, d);

    internal bool Matches(ItemIdentifierData d) =>
        Type == d.Type && Value == NormalizeValue(d.Type, d.Value) && Scope == (d.Scope?.Trim().ToUpperInvariant() ?? "");

    private void Apply(ItemIdentifierData d)
    {
        Type = d.Type;
        Value = NormalizeValue(d.Type, d.Value);
        Scope = Guard.OptionalText(d.Scope, "Scope", 100)?.ToUpperInvariant() ?? "";
        IsPrimary = d.IsPrimary;
    }

    private static string NormalizeValue(ItemIdentifierType type, string? raw)
    {
        var v = Guard.Text(raw, "Identifier", 60).ToUpperInvariant();

        if (type == ItemIdentifierType.Gtin)
        {
            if (!v.All(char.IsDigit) || v.Length is not (8 or 12 or 13 or 14))
                throw MasterDataErrors.ItemIdentifierInvalid("A GTIN has 8, 12, 13 or 14 digits.");
            if (!HasValidCheckDigit(v))
                throw MasterDataErrors.ItemIdentifierInvalid("The GTIN check digit is not valid.");
        }
        return v;
    }

    /// <summary>GS1 mod-10: weights alternate 3,1 from the digit left of the check digit.</summary>
    private static bool HasValidCheckDigit(string digits)
    {
        var sum = 0;
        for (var i = digits.Length - 2; i >= 0; i--)
        {
            var weight = (digits.Length - 2 - i) % 2 == 0 ? 3 : 1;
            sum += (digits[i] - '0') * weight;
        }
        return (10 - sum % 10) % 10 == digits[^1] - '0';
    }
}