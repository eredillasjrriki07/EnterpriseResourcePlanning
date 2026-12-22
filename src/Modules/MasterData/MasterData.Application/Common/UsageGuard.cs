using MasterData.Contracts.UsageChecks;

namespace MasterData.Application.Common;

// Asks every module that registered a check. With no module registered, nothing is in use.
public sealed class UsageGuard(IEnumerable<IMasterDataUsageCheck> checks)
{
    public async Task EnsureNoOpenReferencesAsync(MasterDataRecordType type, Guid id, CancellationToken ct)
    {
        if ((await GetAsync(type, id, ct)).HasOpenReferences)
            throw ApplicationErrors.InUse();
    }

    public async Task<bool> HasAnyReferencesAsync(MasterDataRecordType type, Guid id, CancellationToken ct) =>
        (await GetAsync(type, id, ct)).HasAnyReferences;

    private async Task<MasterDataUsage> GetAsync(MasterDataRecordType type, Guid id, CancellationToken ct)
    {
        var open = false;
        var any = false;

        foreach (var check in checks)
        {
            var usage = await check.CheckAsync(type, id, ct);
            open |= usage.HasOpenReferences;
            any |= usage.HasAnyReferences || usage.HasOpenReferences;
        }

        return new MasterDataUsage(open, any);
    }
}
