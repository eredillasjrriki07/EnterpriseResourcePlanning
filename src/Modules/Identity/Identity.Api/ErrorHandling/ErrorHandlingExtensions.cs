using Microsoft.Extensions.DependencyInjection;

namespace Identity.Api.ErrorHandling;

public static class ErrorHandlingExtensions
{
    public static IServiceCollection AddIdentityErrorHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}