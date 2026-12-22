using MasterData.Domain.BusinessPartners;
using MasterData.Domain.Common;

namespace MasterData.Application.Abstractions;

public interface IBusinessPartnerRepository : IRepository<BusinessPartner>
{
    Task<bool> CodeExistsAsync(string code, CancellationToken ct);
    Task<bool> ExternalReferenceExistsAsync(string externalReference, CancellationToken ct);
    Task<bool> IdentifierExistsAsync(PartyIdentifierType type, string issuingCountry, string normalizedValue, Guid excludingPartnerId, CancellationToken ct);
}
