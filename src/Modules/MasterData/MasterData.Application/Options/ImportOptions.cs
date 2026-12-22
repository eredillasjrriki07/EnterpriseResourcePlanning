namespace MasterData.Application.Options;

public sealed class ImportOptions
{
    public const string SectionName = "MasterData:Imports";

    public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;
    public int MaxRows { get; set; } = 5000;
}
