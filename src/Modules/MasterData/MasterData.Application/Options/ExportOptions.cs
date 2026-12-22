namespace MasterData.Application.Options;

public sealed class ExportOptions
{
    public const string SectionName = "MasterData:Exports";

    public int MaxRows { get; set; } = 50_000;
}
