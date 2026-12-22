using MasterData.Application.Audit;

namespace MasterData.Application.Abstractions;

public interface IAuditWriter
{
    void Add(AuditEntry entry);
}
