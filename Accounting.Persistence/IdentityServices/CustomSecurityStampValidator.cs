using Accounting.Application.Interface.IdentitySection;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Accounting.Persistence.IdentityServices;

/// <summary>
///     Keep track of on-line users
/// </summary>
public class CustomSecurityStampValidator : SecurityStampValidator<clsUserInfo>
{
    private readonly ISystemClock _clock;
    private readonly IOptions<SecurityStampValidatorOptions> _options;
    private readonly IApplicationSignInManager _signInManager;

    public CustomSecurityStampValidator(
        IOptions<SecurityStampValidatorOptions> options,
        IApplicationSignInManager signInManager,
        ISystemClock clock,
        ILoggerFactory logger)
        : base(options, (SignInManager<clsUserInfo>)signInManager, clock, logger)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
        _clock = clock;
    }

    public override async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        await base.ValidateAsync(context);
    }
}