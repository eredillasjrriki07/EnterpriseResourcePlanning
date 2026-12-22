namespace MasterData.Application.Abstractions;

// Dispatches the domain events, then saves everything in one transaction
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct);
}
