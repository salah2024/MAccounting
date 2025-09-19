using Accounting.Common.Dto.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Infrastructure.Ioc;

public static class IdentityServicesRegistry
{
    /// <summary>
    /// Adds all of the ASP.NET Core Identity related services and configurations at once.
    /// </summary>
    public static void AddCustomIdentityServices(this IServiceCollection services, IConfiguration configuration)
    {
        var siteSettings = configuration.GetSiteSettings();
        services.AddIdentityOptions(siteSettings);
        services.AddConfiguredDbContext(siteSettings);
        services.AddCustomServices();
        //services.AddCustomTicketStore(siteSettings);
        //services.AddDynamicPermissions();
    }
    public static SiteSettings GetSiteSettings(this IConfiguration configuration)
    {
        return configuration.Get<SiteSettings>()!;
    }
}
