using Accounting.Common.Dto.Settings;
using Accounting.Persistence.IdentityServices;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Infrastructure.Ioc;

public static class CustomTicketStoreExtensions
{
    public static IServiceCollection AddCustomTicketStore(
        this IServiceCollection services, SiteSettings siteSettings)
    {
        ArgumentNullException.ThrowIfNull(siteSettings);

        // To manage large identity cookies
        var cookieOptions = siteSettings.CookieOptions;
        if (!cookieOptions.UseDistributedCacheTicketStore)
        {
            return services;
        }

        services.AddDistributedSqlServerCache(options =>
        {
            var cacheOptions = cookieOptions.DistributedSqlServerCacheOptions;
            options.ConnectionString = string.IsNullOrWhiteSpace(cacheOptions.ConnectionString)
                ? siteSettings.ConnectionStrings.DefaultConnection
                : cacheOptions.ConnectionString;
            options.SchemaName = cacheOptions.SchemaName;
            options.TableName = cacheOptions.TableName;
        });
        services.AddScoped<ITicketStore, DistributedCacheTicketStore>();

        return services;
    }
}