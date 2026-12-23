using MasterData.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace MasterData.Infrastructure.Persistence;

public sealed class CodeSequence(MasterDataDbContext db) : ICodeSequence
{
    public const string BusinessPartnerSequence = "BusinessPartnerCodes";
    public const string ItemSequence = "ItemCodes";
    public const string ItemCategorySequence = "ItemCategoryCodes";

    public async Task<long> NextAsync(CodeSequenceKind kind, CancellationToken ct)
    {
        var name = kind switch
        {
            CodeSequenceKind.BusinessPartner => BusinessPartnerSequence,
            CodeSequenceKind.Item => ItemSequence,
            CodeSequenceKind.ItemCategory => ItemCategorySequence,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };

        // Sent as a parameter. The quotes keep the capital letters of the name.
        var sequence = $"{MasterDataDbContext.SchemaName}.\"{name}\"";

        var numbers = await db.Database
            .SqlQuery<long>($"SELECT nextval({sequence}::regclass) AS \"Value\"")
            .ToListAsync(ct);

        return numbers[0];
    }
}
