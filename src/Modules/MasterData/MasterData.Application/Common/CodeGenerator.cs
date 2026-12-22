using MasterData.Application.Abstractions;
using MasterData.Application.Options;
using Microsoft.Extensions.Options;

namespace MasterData.Application.Common;

// BP-000001, ITM-000001, CAT-0001. Gaps are allowed, and a number is never used twice.
public sealed class CodeGenerator(ICodeSequence sequence, IOptions<CodeNumberingOptions> options)
{
    public Task<string> NextPartnerCodeAsync(Func<string, Task<bool>> isTaken, CancellationToken ct) =>
        NextAsync(CodeSequenceKind.BusinessPartner, options.Value.BusinessPartner, isTaken, ct);

    public Task<string> NextItemCodeAsync(Func<string, Task<bool>> isTaken, CancellationToken ct) =>
        NextAsync(CodeSequenceKind.Item, options.Value.Item, isTaken, ct);

    public Task<string> NextCategoryCodeAsync(Func<string, Task<bool>> isTaken, CancellationToken ct) =>
        NextAsync(CodeSequenceKind.ItemCategory, options.Value.ItemCategory, isTaken, ct);

    private async Task<string> NextAsync(
        CodeSequenceKind kind, CodeFormat format, Func<string, Task<bool>> isTaken, CancellationToken ct)
    {
        while (true)
        {
            var code = format.Format(await sequence.NextAsync(kind, ct));

            // Someone may have typed this code by hand already
            if (!await isTaken(code))
                return code;
        }
    }
}
