using MasterData.Application.Abstractions;
using MasterData.Domain.Support;

namespace MasterData.Infrastructure.Persistence.Repositories;

public sealed class AttachmentRepository(MasterDataDbContext db) : Repository<Attachment>(db), IAttachmentRepository
{
    public void Remove(Attachment attachment) => Db.Attachments.Remove(attachment);
}
