using Identity.Application.Abstractions;

namespace Identity.Infrastructure.Persistence;

public sealed class PostCommitQueue : IPostCommitQueue
{
    private readonly List<Func<CancellationToken, Task>> _actions = [];

    public void Enqueue(Func<CancellationToken, Task> action) => _actions.Add(action);

    public void Discard() => _actions.Clear();

    public async Task RunAsync(CancellationToken ct)
    {
        var actions = _actions.ToList();
        _actions.Clear();

        foreach (var action in actions)
            await action(ct);
    }
}
