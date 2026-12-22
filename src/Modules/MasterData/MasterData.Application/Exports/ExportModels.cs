namespace MasterData.Application.Exports;

public sealed record ExportTable(IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyList<string?>> Rows);
public sealed record ExportFile(string FileName, string ContentType, byte[] Content);
