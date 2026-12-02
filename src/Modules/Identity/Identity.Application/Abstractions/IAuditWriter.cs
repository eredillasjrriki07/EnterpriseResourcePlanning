using Identity.Application.Audit;

namespace Identity.Application.Abstractions;

public interface IAuditWriter
{
    void Add(AuditEntry entry);
}