using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using MasterData.Application.Options;
using MasterData.Domain.BusinessPartners;
using Microsoft.Extensions.Options;

namespace MasterData.Application.BusinessPartners;

public sealed class SearchBusinessPartnersHandler(IBusinessPartnerQueries queries, IOptions<PagingOptions> paging)
{
    public Task<PagedResult<BusinessPartnerListItem>> HandleAsync(SearchBusinessPartnersRequest input, CancellationToken ct) =>
        queries.SearchAsync(ToSearch(input, PageRequest.Create(input.Page, input.Size, paging.Value)), ct);

    // The export uses the same filters with its own page size
    internal static BusinessPartnerSearch ToSearch(SearchBusinessPartnersRequest input, PageRequest page) => new(
        QueryParsing.TrimToNull(input.Text),
        input.Role,
        input.Status,
        input.PartyType,
        QueryParsing.TrimToNull(input.CountryCode)?.ToUpperInvariant(),
        QueryParsing.TrimToNull(input.Classification),
        QueryParsing.TrimToNull(input.Identifier) is { } identifier ? PartyIdentifier.Normalize(identifier) : null,
        input.UpdatedFrom,
        input.UpdatedTo,
        QueryParsing.ParseSort(input.SortBy, BusinessPartnerSortField.DisplayName),
        input.Descending,
        page
    );
}
