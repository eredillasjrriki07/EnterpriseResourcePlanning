using ERP.SharedKernel.Integration;

namespace Identity.Contracts.IntegrationEvents;

public sealed record UserActivated(Guid EventId, DateTimeOffset OccurredAt, Guid UserId): IIntegrationEvent;
