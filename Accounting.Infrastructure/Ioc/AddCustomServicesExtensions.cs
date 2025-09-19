using System.Security.Claims;
using System.Security.Principal;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Mappings;
using Accounting.Application.Mappings.Salary;
using Accounting.Common.Helpers;
using Accounting.Common.Mvc;
using Accounting.Domain.Entities.Identity;
using Accounting.Persistence.Context;
using Accounting.Persistence.IdentityServices;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace Accounting.Infrastructure.Ioc;

public static class AddCustomServicesExtensions
{
    public static IServiceCollection AddCustomServices(this IServiceCollection services)
    {
        //services.AddSingleton<ISerializationProvider, SerializationProvider>();

        services.AddSingleton<IMvcActionsDiscoveryService, MvcActionsDiscoveryService>();

        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddScoped<IViewRendererService, ViewRendererService>();
        services.AddScoped<IPrincipal>(provider =>
                                           provider.GetRequiredService<IHttpContextAccessor>().HttpContext?.User ??
                                           ClaimsPrincipal.Current);

        services.AddScoped<ILookupNormalizer, CustomNormalizer>();
        //services.AddScoped<IPasswordRules, PasswordRules>();

        services.AddScoped<ISecurityStampValidator, CustomSecurityStampValidator>();
        services.AddScoped<SecurityStampValidator<clsUserInfo>, CustomSecurityStampValidator>();

        services.AddScoped<IPasswordValidator<clsUserInfo>, CustomPasswordValidator>();
        services.AddScoped<PasswordValidator<clsUserInfo>, CustomPasswordValidator>();

        services.AddScoped<IUserValidator<clsUserInfo>, CustomUserValidator>();
        services.AddScoped<UserValidator<clsUserInfo>, CustomUserValidator>();

        services.AddScoped<IUserClaimsPrincipalFactory<clsUserInfo>, ApplicationClaimsPrincipalFactory>();
        services.AddScoped<UserClaimsPrincipalFactory<clsUserInfo, clsRole>, ApplicationClaimsPrincipalFactory>();

        services.AddScoped<IdentityErrorDescriber, CustomIdentityErrorDescriber>();

        services.AddScoped<IApplicationUserStore, ApplicationUserStore>();
        services.AddScoped<UserStore<clsUserInfo, clsRole, DataBaseContext, Guid, UserClaim, clsUserInRole, UserLogin, UserToken,
                RoleClaim>, ApplicationUserStore>();

        services.AddScoped<IApplicationUserManager, ApplicationUserManager>();
        services.AddScoped<UserManager<clsUserInfo>, ApplicationUserManager>();

        services.AddScoped<IApplicationRoleManager, ApplicationRoleManager>();
        services.AddScoped<RoleManager<clsRole>, ApplicationRoleManager>();

        services.AddScoped<IApplicationSignInManager, ApplicationSignInManager>();
        services.AddScoped<SignInManager<clsUserInfo>, ApplicationSignInManager>();

        services.AddScoped<IApplicationRoleStore, ApplicationRoleStore>();
        services.AddScoped<RoleStore<clsRole, DataBaseContext, Guid, clsUserInRole, RoleClaim>, ApplicationRoleStore>();
        
        services.AddScoped<ISecurityTrimmingService, SecurityTrimmingService>();
        services.RegisterServices();

        var mapperConfig = new MapperConfiguration(mc =>
        {
            mc.AddMaps(typeof(CategoryMappingProfile).Assembly);
        });
        var mapper = mapperConfig.CreateMapper();
        services.AddSingleton(mapper);
        services.AddAutoMapper(typeof(CategoryMappingProfile).Assembly);
        services.AddAutoMapper(typeof(PersonnelMappingProfile).Assembly);
        return services;
    }
}