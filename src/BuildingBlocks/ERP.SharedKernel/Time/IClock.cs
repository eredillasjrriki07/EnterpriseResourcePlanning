namespace ERP.SharedKernel.Time;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
