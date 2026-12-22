using ERP.Messaging.Outbox;

namespace MasterData.Application.Abstractions;

// Master Data's own outbox. A plain IOutbox resolves to Identity's, which writes to Identity's
// DbContext, so an event added there would not be saved with a Master Data change.
public interface IMasterDataOutbox : IOutbox;
