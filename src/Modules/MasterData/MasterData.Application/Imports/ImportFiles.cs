namespace MasterData.Application.Imports;

public static class ImportFiles
{
    // The batch has no storage key of its own, so the key is always derived from its id
    public static string KeyFor(Guid batchId) => $"imports/{batchId:N}";
}
