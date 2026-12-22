using MasterData.Application.Exports;

namespace MasterData.Application.Abstractions;

public interface IExportWriter
{
    // CSV. Must neutralize cells that start with = + - @ so a spreadsheet does not run them.
    byte[] Write(ExportTable table);
}
