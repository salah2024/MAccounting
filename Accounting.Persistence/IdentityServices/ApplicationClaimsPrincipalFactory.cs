using System.Security.Claims;
using System.Security.Principal;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Accounting.Persistence.IdentityServices;

/// <summary>
/// Customizing claims transformation in ASP.NET Core Identity
/// More info: http://www.dntips.ir/post/2580
/// </summary>
public class ApplicationClaimsPrincipalFactory : UserClaimsPrincipalFactory<clsUserInfo, clsRole>
{
    public ApplicationClaimsPrincipalFactory(
        IApplicationUserManager userManager,
        IApplicationRoleManager roleManager,
        IOptions<IdentityOptions> optionsAccessor)
        : base((UserManager<clsUserInfo>)userManager, (RoleManager<clsRole>)roleManager, optionsAccessor)
    {
    }

    public override async Task<ClaimsPrincipal> CreateAsync(clsUserInfo user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var
            principal = await base
                .CreateAsync(
                    user); // adds all `Options.ClaimsIdentity.RoleClaimType -> Role Claims` automatically + `Options.ClaimsIdentity.UserIdClaimType -> userId` & `Options.ClaimsIdentity.UserNameClaimType -> userName`
        //AddCustomClaims(user, principal);
         return principal;
    }

    private static void AddCustomClaims(clsUserInfo user, IPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(principal);

        ((ClaimsIdentity?)principal.Identity)?.AddClaims(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            
        });
    }
}