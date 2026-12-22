using MasterData.Domain.Support;

namespace MasterData.Application.Abstractions;

public interface IAttachmentRepository : IRepository<Attachment>
{
    void Remove(Attachment attachment);
}
