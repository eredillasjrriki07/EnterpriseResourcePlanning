namespace MasterData.Infrastructure.Files;

public sealed class FileStorageOptions
{
    public const string SectionName = "MasterData:FileStorage";

    // A folder outside the source code and outside any web root. Back it up together with the database.
    public string RootPath { get; set; } = string.Empty;
}
