using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.DependencyInjection;
using Accounting.Common.Dto.Settings;
using Accounting.Infrastructure.Services;
using Accounting.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Infrastructure.Ioc;

public static class DbContextOptionsExtensions
{
    public static IServiceCollection AddConfiguredDbContext(
        this IServiceCollection serviceCollection, SiteSettings siteSettings)
    {
        ArgumentNullException.ThrowIfNull(siteSettings);

        serviceCollection.AddInterceptors();

        serviceCollection.AddScoped<IDataBaseContext>(serviceProvider =>
        {
            var context = serviceProvider.GetRequiredService<DataBaseContext>();
            return context;
        });
        serviceCollection.AddDbContextPool<DataBaseContext>(
            (serviceProvider, optionsBuilder) =>
            {
                optionsBuilder.UseSqlServer(siteSettings.ConnectionStrings.DefaultConnection,
                    x => x.MigrationsHistoryTable(
                        HistoryRepository.DefaultTableName,
                        "dbo"));

                optionsBuilder.AddInterceptors(serviceProvider.GetRequiredService<AuditableEntitiesInterceptor>()
                );
            });
        return serviceCollection;
    }

    /// <summary>
    /// Creates and seeds the database.
    /// </summary>
    public static void InitializeDb(this IServiceProvider serviceProvider)
    {
        serviceProvider.RunScopedService<IDbInitializer>(identityDbInitialize =>
        {
            identityDbInitialize.Initialize();
            identityDbInitialize.SeedData();
        });
    }

    private static void AddInterceptors(this IServiceCollection services)
    {
        services.AddSingleton<AuditableEntitiesInterceptor>();
    }
}