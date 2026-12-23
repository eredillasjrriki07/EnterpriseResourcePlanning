using MasterData.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace MasterData.Api.Web;

public sealed class RequestContext(IHttpContextAccessor accessor) : IRequestContext
{
    // All three are empty when there is no web request, for example in the outbox processor or at startup.

    public string? IpAddress
    {
        get
        {
            var address = accessor.HttpContext?.Connection.RemoteIpAddress;

            if (address is null)
                return null;

            // "::ffff:203.0.113.5" is the same address as "203.0.113.5"
            return (address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address).ToString();
        }
    }

    public string? UserAgent
    {
        get
        {
            var value = accessor.HttpContext?.Request.Headers.UserAgent.ToString();

            if (string.IsNullOrEmpty(value))
                return null;

            return value.Length > 512 ? value[..512] : value;   // the column holds 512 characters
        }
    }

    public string? CorrelationId =>
        accessor.HttpContext is { } http ? Correlation.GetId(http) : null;
}
