namespace Identity.Application.Abstractions;

public interface IPostCommitQueue
{
    // Runs after the transaction is committed. Dropped if the save fails.
    void Enqueue(Func<CancellationToken, Task> action);
}