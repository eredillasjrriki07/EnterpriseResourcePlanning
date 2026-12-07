using Identity.Api.Authentication;
using Identity.Api.Authorization;
using Identity.Api.ErrorHandling;
using Identity.Api.RateLimiting;
using Identity.Api.Routing;
using Identity.Api.Web;
using Identity.Application;
using Identity.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

namespace Identity.Api;

public static class IdentityModule
{
    // The host calls this once. It wires up the whole Identity module.
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentityApplication(configuration);
        services.AddIdentityInfrastructure(configuration);

        services.AddIdentityAuthentication();
        services.AddIdentityAuthorization();
        services.AddIdentityErrorHandling();
        services.AddIdentityRateLimiting(configuration);

        return services;
    }

    // Used as: builder.Services.AddControllers().AddIdentityApi();
    public static IMvcBuilder AddIdentityApi(this IMvcBuilder mvc)
    {
        // The controllers live in this project, so the host has to be told to look here
        mvc.AddApplicationPart(typeof(IdentityModule).Assembly);

        // /api/v1/AuditLogs becomes /api/v1/audit-logs
        mvc.AddMvcOptions(options =>
            options.Conventions.Add(new RouteTokenTransformerConvention(new KebabCaseParameterTransformer())));

        // Enums travel as text ("Active"), not as numbers
        mvc.AddJsonOptions(options =>
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        // A request that can't be bound gets the same body shape as every other error
        mvc.ConfigureApiBehaviorOptions(options =>
            options.InvalidModelStateResponseFactory = BuildValidationResponse);

        return mvc;
    }

    private static IActionResult BuildValidationResponse(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "The value is not valid."
                        : error.ErrorMessage)
                    .ToArray());

        var problem = ProblemResponses.Create(context.HttpContext, StatusCodes.Status400BadRequest, "validation.failed", "Validation failed", errors);

        return new ObjectResult(problem)
        {
            StatusCode = StatusCodes.Status400BadRequest,
            ContentTypes = { "application/problem+json" }
        };
    }
}
