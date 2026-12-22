using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Common;

namespace MasterData.Application.Options;

// Which identifiers may belong to one partner only. Empty by default: the business decides per
// type and country (spec 12). Without a rule, a shared identifier is only a duplicate warning.
public sealed class PartnerIdentifierOptions
{
    public const string SectionName = "MasterData:PartnerIdentifiers";

    public List<UniqueIdentifierRule> UniqueRules { get; set; } = [];

    public bool MustBeUnique(PartyIdentifier identifier) => UniqueRules.Any(rule =>
        rule.Type == identifier.Type &&
        (string.IsNullOrEmpty(rule.Country) ||
         string.Equals(rule.Country, identifier.IssuingCountry, StringComparison.OrdinalIgnoreCase)));
}

public sealed class UniqueIdentifierRule
{
    public PartyIdentifierType Type { get; set; }
    public string? Country { get; set; } // empty = every country
}
