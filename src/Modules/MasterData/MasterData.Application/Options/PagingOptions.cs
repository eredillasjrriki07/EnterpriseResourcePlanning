namespace MasterData.Application.Options;

public sealed class PagingOptions
{
    public const string SectionName = "MasterData:Paging";

    public int DefaultPageSize { get; set; } = 25;
    public int MaxPageSize { get; set; } = 100;
}
