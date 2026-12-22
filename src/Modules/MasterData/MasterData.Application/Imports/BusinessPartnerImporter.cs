using ERP.SharedKernel.Primitives;
using MasterData.Application.Abstractions;
using MasterData.Application.BusinessPartners;
using MasterData.Application.Common;
using MasterData.Contracts.Permissions;
using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Common;
using MasterData.Domain.Support;

namespace MasterData.Application.Imports;

public sealed class BusinessPartnerImporter(
    IBusinessPartnerRepository partners,
    BusinessPartnerBuilder builder,
    DuplicateFinder duplicateFinder,
    CodeGenerator codes
) : IRowImporter
{
    private static readonly PartnerCode PreviewCode = PartnerCode.Create("PREVIEW");

    public ImportEntityKind Kind => ImportEntityKind.BusinessPartner;
    public string ImportPermission => MasterDataPermissions.BusinessPartnersImport;
    public IReadOnlyList<string> RequiredColumns => ["LegalName", "PartyType"];

    public IReadOnlyList<string> OptionalColumns =>
    [
        "DisplayName", "ExternalReference", "Notes", "Roles", "Email", "Phone", "TaxId", "TaxIdCountry",
        "AddressType", "AddressLine1", "AddressLine2", "City", "AdminArea", "PostalCode", "CountryCode"
    ];

    public async Task<IReadOnlyList<ImportRowData>> RunAsync(ImportTable table, ImportRunMode mode, CancellationToken ct)
    {
        var results = new List<ImportRowData>();
        var seenReferences = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenIdentifiers = new HashSet<string>();

        foreach (var row in table.Rows)
        {
            var reference = row.Text("ExternalReference");
            var key = reference ?? row.Text("LegalName");

            try
            {
                // The external reference is the key that makes a repeated import safe
                if (reference is not null &&
                    (!seenReferences.Add(reference) || await partners.ExternalReferenceExistsAsync(reference, ct)))
                {
                    results.Add(new(row.Number, ImportRowOutcome.Skipped, key, null, "The external reference already exists."));
                    continue;
                }

                var partner = await builder.BuildAsync(ToRequest(row), PreviewCode, ct);

                // Rows of the same file are not in the database yet, so compare them with each other too
                if (builder.UniqueIdentifiers(partner).Any(i => !seenIdentifiers.Add($"{i.Type}|{i.IssuingCountry}|{i.NormalizedValue}")))
                    throw ApplicationErrors.PartnerIdentifierTaken();

                var duplicates = await duplicateFinder.FindAsync(partner, ct);
                var warning = duplicates.Count == 0
                    ? null
                    : $"Possible duplicate of {string.Join(", ", duplicates.Take(3).Select(d => d.PartnerCode))}.";

                if (warning is not null && mode.SkipPossibleDuplicates)
                {
                    results.Add(new(row.Number, ImportRowOutcome.Skipped, key, null, warning));
                    continue;
                }

                if (mode.Apply)
                    partners.Add(await builder.BuildAsync(ToRequest(row), await NextCodeAsync(ct), ct));

                results.Add(new(row.Number, ImportRowOutcome.Created, key, null, warning));
            }
            catch (DomainException ex)
            {
                results.Add(new(row.Number, ImportRowOutcome.Failed, key, ex.Code, ex.Message));
            }
        }

        return results;
    }

    private async Task<PartnerCode> NextCodeAsync(CancellationToken ct) =>
        PartnerCode.Create(await codes.NextPartnerCodeAsync(value => partners.CodeExistsAsync(value, ct), ct));

    private static CreateBusinessPartnerRequest ToRequest(ImportRow row)
    {
        var contactPoints = new List<ContactPointInput>();
        if (row.Text("Email") is { } email) contactPoints.Add(new(ContactPointType.Email, email, ContactPointUsage.General, true, null, null));
        if (row.Text("Phone") is { } phone) contactPoints.Add(new(ContactPointType.Phone, phone, ContactPointUsage.General, true, null, null));

        List<IdentifierInput> identifiers = [];
        if (row.Text("TaxId") is { } taxId)
            identifiers.Add(new(PartyIdentifierType.TaxId, row.Text("TaxIdCountry") ?? row.Text("CountryCode") ?? string.Empty, taxId, null, null));

        List<AddressInput> addresses = [];
        if (row.Text("AddressLine1") is { } line1)
            addresses.Add(new(
                row.Choice<AddressType>("AddressType", AddressType.Registered), null, line1, row.Text("AddressLine2"), null,
                row.Text("City") ?? string.Empty, row.Text("AdminArea"), row.Text("PostalCode"),
                row.Text("CountryCode") ?? string.Empty, null, null, null, true));

        return new CreateBusinessPartnerRequest(
            row.Choice<PartyType>("PartyType"),
            row.Text("LegalName") ?? string.Empty,
            row.Text("DisplayName"),
            row.Text("Notes"),
            row.Text("ExternalReference"),
            row.Choices<RoleType>("Roles"),
            addresses,
            contactPoints,
            identifiers,
            null
        );
    }
}
