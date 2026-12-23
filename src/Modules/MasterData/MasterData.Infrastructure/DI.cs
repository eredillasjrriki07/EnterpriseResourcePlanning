using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Contracts.Directories;
using MasterData.Infrastructure.Audit;
using MasterData.Infrastructure.Directories;
using MasterData.Infrastructure.Files;
using MasterData.Infrastructure.Outbox;
using MasterData.Infrastructure.Persistence;
using MasterData.Infrastructure.Persistence.Queries;
using MasterData.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MasterData.Infrastructure;

public static class DI
{
    // Also needs, from other projects:
    // - Identity: IDomainEventDispatcher, IEventBus, ICurrentActor and IUserDirectory
    // - MasterData.Api: IRequestContext, because it reads the HTTP request
    public static IServiceCollection AddMasterDataInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        // ---------- Options ----------
        services.AddOptions<FileStorageOptions>()
            .Bind(configuration.GetSection(FileStorageOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.RootPath),
                "MasterData:FileStorage:RootPath is missing. Set it to a folder for attachments and import files.")
            .ValidateOnStart();   // the app refuses to start without a place for its files

        services.Configure<OutboxOptions>(configuration.GetSection(OutboxOptions.SectionName));

        // ---------- Shared building blocks ----------
        // TryAdd, because other modules register the same clock
        services.TryAddSingleton<IClock, SystemClock>();

        // ---------- Database ----------
        var connectionString = configuration.GetConnectionString(MasterDataDbContext.ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"The connection string '{MasterDataDbContext.ConnectionStringName}' is missing.");

        services.AddScoped<ActorStampInterceptor>();

        services.AddDbContext<MasterDataDbContext>((provider, options) => options
            .UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", MasterDataDbContext.SchemaName))
            .AddInterceptors(provider.GetRequiredService<ActorStampInterceptor>()));

        // ---------- Unit of work ----------
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICodeSequence, CodeSequence>();

        // ---------- Repositories ----------
        services.AddScoped<IBusinessPartnerRepository, BusinessPartnerRepository>();
        services.AddScoped<IPartyRelationshipRepository, PartyRelationshipRepository>();
        services.AddScoped<IItemRepository, ItemRepository>();
        services.AddScoped<ISupplierItemReferenceRepository, SupplierItemReferenceRepository>();
        services.AddScoped<IItemCategoryRepository, ItemCategoryRepository>();
        services.AddScoped<IAttributeDefinitionRepository, AttributeDefinitionRepository>();
        services.AddScoped<IUomClassRepository, UomClassRepository>();
        services.AddScoped<IUomConversionRepository, UomConversionRepository>();
        services.AddScoped<IAttachmentRepository, AttachmentRepository>();
        services.AddScoped<IImportBatchRepository, ImportBatchRepository>();

        // ---------- Queries ----------
        services.AddScoped<IBusinessPartnerQueries, BusinessPartnerQueries>();
        services.AddScoped<IItemQueries, ItemQueries>();
        services.AddScoped<ICategoryQueries, CategoryQueries>();
        services.AddScoped<IUomQueries, UomQueries>();
        services.AddScoped<IAttachmentQueries, AttachmentQueries>();
        services.AddScoped<IImportQueries, ImportQueries>();
        services.AddScoped<IAuditQueries, AuditQueries>();

        // ---------- Directories (other modules) ----------
        services.AddScoped<IBusinessPartnerDirectory, BusinessPartnerDirectory>();
        services.AddScoped<IItemDirectory, ItemDirectory>();
        services.AddScoped<IUomDirectory, UomDirectory>();

        // ---------- Audit ----------
        services.AddScoped<IAuditWriter, AuditWriter>();

        // ---------- Files ----------
        services.AddSingleton<IFileStorage, LocalFileStorage>();
        services.AddSingleton<IImportFileParser, CsvImportFileParser>();
        services.AddSingleton<IExportWriter, CsvExportWriter>();

        // ---------- Outbox ----------
        services.AddScoped<IMasterDataOutbox, MasterDataOutbox>();
        services.AddHostedService<OutboxProcessor>();

        return services;
    }
}
