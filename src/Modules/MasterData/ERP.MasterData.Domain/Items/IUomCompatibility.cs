namespace ERP.MasterData.Domain.Items;

/// <summary>
/// Domain port implemented in Application. It answers "does an effective conversion (or same-class
/// reference factors) connect these two units?" so Item does not load the UoM aggregates.
/// </summary>
public interface IUomCompatibility
{
    bool CanConvert(Guid fromUomId, Guid toUomId, DateOnly asOf);
}