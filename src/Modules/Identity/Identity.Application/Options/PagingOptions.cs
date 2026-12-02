namespace Identity.Application.Options;

public sealed class PagingOptions
{
    public const string SectionName = "Identity:Paging";

    public int DefaultPageSize { get; set; } = 20;
    public int MaxPageSize { get; set; } = 100;
}