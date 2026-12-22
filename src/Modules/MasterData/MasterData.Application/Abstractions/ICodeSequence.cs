namespace MasterData.Application.Abstractions;

public enum CodeSequenceKind { BusinessPartner, Item, ItemCategory }

// A database sequence. It never returns the same number twice, even after a rollback.
public interface ICodeSequence
{
    Task<long> NextAsync(CodeSequenceKind kind, CancellationToken ct);
}
