using Identity.Contracts;
using MasterData.Application.Common;
using MasterData.Domain.Common;

namespace MasterData.Application.Imports;

public sealed class ImporterResolver(IEnumerable<IRowImporter> importers, ICurrentActor actor)
{
    // Every record type has its own import permission, and the type is only known from the request or the batch
    public IRowImporter GetAllowed(ImportEntityKind kind)
    {
        var importer = importers.FirstOrDefault(candidate => candidate.Kind == kind)
            ?? throw ValidationException.ForField("entityKind", "This record type can't be imported.");

        actor.Require(importer.ImportPermission);
        return importer;
    }

    public static void EnsureColumns(IRowImporter importer, ImportTable table)
    {
        var missing = importer.RequiredColumns
            .Where(column => !table.Headers.Contains(column, StringComparer.OrdinalIgnoreCase))
            .ToArray();

        if (missing.Length > 0)
            throw ValidationException.ForField("file", $"Missing columns: {string.Join(", ", missing)}.");
    }
}
