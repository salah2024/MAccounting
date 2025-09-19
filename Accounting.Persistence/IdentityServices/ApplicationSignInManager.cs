using Accounting.Application.Interface.IdentitySection;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Accounting.Persistence.IdentityServices;

public class ApplicationSignInManager
    : SignInManager<clsUserInfo>, IApplicationSignInManager
{
    public ApplicationSignInManager(
        IApplicationUserManager userManager,
        IHttpContextAccessor contextAccessor,
        IUserClaimsPrincipalFactory<clsUserInfo> claimsFactory,
        IOptions<IdentityOptions> optionsAccessor,
        ILogger<ApplicationSignInManager> logger,
        IAuthenticationSchemeProvider schemes,
        IUserConfirmation<clsUserInfo> confirmation)
        : base((UserManager<clsUserInfo>)userManager,
            contextAccessor, claimsFactory, optionsAccessor, logger, schemes, confirmation)
    {
    }
}
