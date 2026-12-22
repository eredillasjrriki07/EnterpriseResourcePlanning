namespace MasterData.Application.Options;

public sealed class CodeNumberingOptions
{
    public const string SectionName = "MasterData:CodeNumbering";

    public CodeFormat BusinessPartner { get; set; } = new() { Prefix = "BP-", Digits = 6 };
    public CodeFormat Item { get; set; } = new() { Prefix = "ITM-", Digits = 6 };
    public CodeFormat ItemCategory { get; set; } = new() { Prefix = "CAT-", Digits = 4 };
}

public sealed class CodeFormat
{
    public string Prefix { get; set; } = string.Empty;
    public int Digits { get; set; } = 6;

    public string Format(long number) => Prefix + number.ToString().PadLeft(Digits, '0');
}
