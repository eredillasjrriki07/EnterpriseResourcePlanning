using MasterData.Application.BusinessPartners;
using MasterData.Application.Common;

namespace MasterData.Application.Abstractions;

public interface IBusinessPartnerQueries
{
    Task<PagedResult<BusinessPartnerListItem>> SearchAsync(BusinessPartnerSearch search, CancellationToken ct);
    Task<BusinessPartnerDetails?> GetAsync(Guid id, CancellationToken ct); // every section, plus the version

    // A wide net: partners sharing a name word, contact value or identifier. DuplicateFinder scores them.
    Task<IReadOnlyList<DuplicateSource>> FindPossibleDuplicatesAsync(DuplicateProbe probe, CancellationToken ct);
}
