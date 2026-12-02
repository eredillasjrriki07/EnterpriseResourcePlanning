using ERP.SharedKernel.Integration;

namespace Identity.Contracts.IntegrationEvents;

public sealed record UserDeactivated(Guid EventId, DateTimeOffset OccurredAt, Guid UserId) : IIntegrationEvent;
