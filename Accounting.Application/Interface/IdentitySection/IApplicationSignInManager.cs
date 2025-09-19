using System.Security.Claims;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Interface.IdentitySection;

public interface IApplicationSignInManager
{
    #region BaseMembers

    Task<ClaimsPrincipal> CreateUserPrincipalAsync(clsUserInfo user);
    bool IsSignedIn(ClaimsPrincipal principal);
    Task<bool> CanSignInAsync(clsUserInfo user);
    Task RefreshSignInAsync(clsUserInfo user);
    Task SignInAsync(clsUserInfo user, bool isPersistent, string? authenticationMethod = null);
    Task SignInAsync(clsUserInfo user, AuthenticationProperties authenticationProperties, string authenticationMethod);
    Task SignInWithClaimsAsync(clsUserInfo user, bool isPersistent, IEnumerable<Claim> additionalClaims);
    Task SignInWithClaimsAsync(clsUserInfo user, AuthenticationProperties authenticationProperties, IEnumerable<Claim> additionalClaims);
    Task SignOutAsync();
    Task<clsUserInfo> ValidateSecurityStampAsync(ClaimsPrincipal principal);
    Task<bool> ValidateSecurityStampAsync(clsUserInfo user, string securityStamp);
    Task<clsUserInfo> ValidateTwoFactorSecurityStampAsync(ClaimsPrincipal principal);
    Task<SignInResult> PasswordSignInAsync(clsUserInfo user, string password, bool isPersistent, bool lockoutOnFailure);
    Task<SignInResult> PasswordSignInAsync(string userName, string password, bool isPersistent, bool lockoutOnFailure);
    Task<SignInResult> CheckPasswordSignInAsync(clsUserInfo user, string password, bool lockoutOnFailure);
    Task<bool> IsTwoFactorClientRememberedAsync(clsUserInfo user);
    Task RememberTwoFactorClientAsync(clsUserInfo user);
    Task ForgetTwoFactorClientAsync();
    Task<SignInResult> TwoFactorRecoveryCodeSignInAsync(string recoveryCode);
    Task<SignInResult> TwoFactorAuthenticatorSignInAsync(string code, bool isPersistent, bool rememberClient);
    Task<SignInResult> TwoFactorSignInAsync(string provider, string code, bool isPersistent, bool rememberClient);
    Task<clsUserInfo> GetTwoFactorAuthenticationUserAsync();
    Task<SignInResult> ExternalLoginSignInAsync(string loginProvider, string providerKey, bool isPersistent);
    Task<SignInResult> ExternalLoginSignInAsync(string loginProvider, string providerKey, bool isPersistent, bool bypassTwoFactor);
    Task<IEnumerable<AuthenticationScheme>> GetExternalAuthenticationSchemesAsync();
    Task<ExternalLoginInfo?> GetExternalLoginInfoAsync(string expectedXsrf);
    Task<IdentityResult> UpdateExternalAuthenticationTokensAsync(ExternalLoginInfo externalLogin);
    AuthenticationProperties ConfigureExternalAuthenticationProperties(string provider, string redirectUrl, string userId);
    ILogger Logger { get; set; }
    UserManager<clsUserInfo> UserManager { get; set; }
    IUserClaimsPrincipalFactory<clsUserInfo> ClaimsFactory { get; set; }
    IdentityOptions Options { get; set; }
    HttpContext Context { get; set; }

    #endregion
}