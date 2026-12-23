using MasterData.Api.ErrorHandling;
using MasterData.Api.Web;
using MasterData.Application;
using MasterData.Application.Abstractions;
using MasterData.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MasterData.Api;

public static class MasterDataModule
{
    // The host calls this once, BEFORE AddIdentityModule: exception handlers run in the order they are
    // registered, and Identity's handles every exception, so ours would never be asked.
    public static IServiceCollection AddMasterDataModule(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMasterDataApplication(configuration);
        services.AddMasterDataInfrastructure(configuration);

        services.AddHttpContextAccessor();
        services.AddScoped<IRequestContext, RequestContext>();
        services.AddExceptionHandler<MasterDataExceptionHandler>();

        return services;
    }

    // Used as: builder.Services.AddControllers().AddMasterDataApi();
    // Kebab-case URLs, enums as text and the body of a binding error are settings of the whole
    // application. AddIdentityApi already makes them, so they are not repeated here.
    public static IMvcBuilder AddMasterDataApi(this IMvcBuilder mvc) =>
        mvc.AddApplicationPart(typeof(MasterDataModule).Assembly);
}
