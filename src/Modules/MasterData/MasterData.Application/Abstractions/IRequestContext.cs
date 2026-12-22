namespace MasterData.Application.Abstractions;

// Reads details of the current HTTP request, so Application never touches HttpContext.
public interface IRequestContext
{
    string? IpAddress { get; }
    string? UserAgent { get; }
    string? CorrelationId { get; }
}
