using System.Security.Claims;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Interface.IdentitySection;

public interface IApplicationUserManager : IDisposable
{
    #region BaseMembers

    string? GetUserName(ClaimsPrincipal principal);
    string? GetUserId(ClaimsPrincipal principal);
    Task<clsUserInfo> GetUserAsync(ClaimsPrincipal principal);
    Task<string> GenerateConcurrencyStampAsync(clsUserInfo user);
    Task<IdentityResult> CreateAsync(clsUserInfo user);
    Task<IdentityResult> CreateAsync(clsUserInfo user, string password);
    Task<IdentityResult> UpdateAsync(clsUserInfo user);
    Task<IdentityResult> DeleteAsync(clsUserInfo user);
    Task<clsUserInfo> FindByIdAsync(string userId);
    Task<clsUserInfo?> FindByNameAsync(string userName);
    string NormalizeName(string name);
    string NormalizeEmail(string email);
    Task UpdateNormalizedUserNameAsync(clsUserInfo user);
    Task<string?> GetUserNameAsync(clsUserInfo user);
    Task<IdentityResult> SetUserNameAsync(clsUserInfo user, string userName);
    Task<string> GetUserIdAsync(clsUserInfo user);
    Task<bool> CheckPasswordAsync(clsUserInfo user, string password);
    Task<bool> HasPasswordAsync(clsUserInfo user);
    Task<IdentityResult> AddPasswordAsync(clsUserInfo user, string password);
    Task<IdentityResult> ChangePasswordAsync(clsUserInfo user, string currentPassword, string newPassword);
    Task<IdentityResult> RemovePasswordAsync(clsUserInfo user);
    Task<string> GetSecurityStampAsync(clsUserInfo user);
    Task<IdentityResult> UpdateSecurityStampAsync(clsUserInfo user);
    Task<string> GeneratePasswordResetTokenAsync(clsUserInfo user);
    Task<IdentityResult> ResetPasswordAsync(clsUserInfo user, string token, string newPassword);
    Task<clsUserInfo> FindByLoginAsync(string loginProvider, string providerKey);
    Task<IdentityResult> RemoveLoginAsync(clsUserInfo user, string loginProvider, string providerKey);
    Task<IdentityResult> AddLoginAsync(clsUserInfo user, UserLoginInfo login);
    Task<IList<UserLoginInfo>> GetLoginsAsync(clsUserInfo user);
    Task<IdentityResult> AddClaimAsync(clsUserInfo user, Claim claim);
    Task<IdentityResult> AddClaimsAsync(clsUserInfo user, IEnumerable<Claim> claims);
    Task<IdentityResult> ReplaceClaimAsync(clsUserInfo user, Claim claim, Claim newClaim);
    Task<IdentityResult> RemoveClaimAsync(clsUserInfo user, Claim claim);
    Task<IdentityResult> RemoveClaimsAsync(clsUserInfo user, IEnumerable<Claim> claims);
    Task<IList<Claim>> GetClaimsAsync(clsUserInfo user);
    Task<IdentityResult> AddToRoleAsync(clsUserInfo user, string role);
    Task<IdentityResult> AddToRolesAsync(clsUserInfo user, IEnumerable<string> roles);
    Task<IdentityResult> RemoveFromRoleAsync(clsUserInfo user, string role);
    Task<IdentityResult> RemoveFromRolesAsync(clsUserInfo user, IEnumerable<string> roles);
    Task<IList<string>> GetRolesAsync(clsUserInfo user);
    Task<bool> IsInRoleAsync(clsUserInfo user, string role);
    Task<string?> GetEmailAsync(clsUserInfo user);
    Task<IdentityResult> SetEmailAsync(clsUserInfo user, string email);
    Task<clsUserInfo> FindByEmailAsync(string email);
    Task UpdateNormalizedEmailAsync(clsUserInfo user);
    Task<string> GenerateEmailConfirmationTokenAsync(clsUserInfo user);
    Task<IdentityResult> ConfirmEmailAsync(clsUserInfo user, string token);
    Task<bool> IsEmailConfirmedAsync(clsUserInfo user);
    Task<string> GenerateChangeEmailTokenAsync(clsUserInfo user, string newEmail);
    Task<IdentityResult> ChangeEmailAsync(clsUserInfo user, string newEmail, string token);
    Task<string?> GetPhoneNumberAsync(clsUserInfo user);
    Task<IdentityResult> SetPhoneNumberAsync(clsUserInfo user, string phoneNumber);
    Task<IdentityResult> ChangePhoneNumberAsync(clsUserInfo user, string phoneNumber, string token);
    Task<bool> IsPhoneNumberConfirmedAsync(clsUserInfo user);
    Task<string> GenerateChangePhoneNumberTokenAsync(clsUserInfo user, string phoneNumber);
    Task<bool> VerifyChangePhoneNumberTokenAsync(clsUserInfo user, string token, string phoneNumber);
    Task<bool> VerifyUserTokenAsync(clsUserInfo user, string tokenProvider, string purpose, string token);
    Task<string> GenerateUserTokenAsync(clsUserInfo user, string tokenProvider, string purpose);
    void RegisterTokenProvider(string providerName, IUserTwoFactorTokenProvider<clsUserInfo> provider);
    Task<IList<string>> GetValidTwoFactorProvidersAsync(clsUserInfo user);
    Task<bool> VerifyTwoFactorTokenAsync(clsUserInfo user, string tokenProvider, string token);
    Task<string> GenerateTwoFactorTokenAsync(clsUserInfo user, string tokenProvider);
    Task<bool> GetTwoFactorEnabledAsync(clsUserInfo user);
    Task<IdentityResult> SetTwoFactorEnabledAsync(clsUserInfo user, bool enabled);
    Task<bool> IsLockedOutAsync(clsUserInfo user);
    Task<IdentityResult> SetLockoutEnabledAsync(clsUserInfo user, bool enabled);
    Task<bool> GetLockoutEnabledAsync(clsUserInfo user);
    Task<DateTimeOffset?> GetLockoutEndDateAsync(clsUserInfo user);
    Task<IdentityResult> SetLockoutEndDateAsync(clsUserInfo user, DateTimeOffset? lockoutEnd);
    Task<IdentityResult> AccessFailedAsync(clsUserInfo user);
    Task<IdentityResult> ResetAccessFailedCountAsync(clsUserInfo user);
    Task<int> GetAccessFailedCountAsync(clsUserInfo user);
    Task<IList<clsUserInfo>> GetUsersForClaimAsync(Claim claim);
    Task<IList<clsUserInfo>> GetUsersInRoleAsync(string roleName);
    Task<string?> GetAuthenticationTokenAsync(clsUserInfo user, string loginProvider, string tokenName);
    Task<IdentityResult> SetAuthenticationTokenAsync(clsUserInfo user, string loginProvider, string tokenName, string tokenValue);
    Task<IdentityResult> RemoveAuthenticationTokenAsync(clsUserInfo user, string loginProvider, string tokenName);
    Task<string?> GetAuthenticatorKeyAsync(clsUserInfo user);
    Task<IdentityResult> ResetAuthenticatorKeyAsync(clsUserInfo user);
    string GenerateNewAuthenticatorKey();
    Task<IEnumerable<string>?> GenerateNewTwoFactorRecoveryCodesAsync(clsUserInfo user, int number);
    Task<IdentityResult> RedeemTwoFactorRecoveryCodeAsync(clsUserInfo user, string code);
    Task<int> CountRecoveryCodesAsync(clsUserInfo user);
    Task<byte[]> CreateSecurityTokenAsync(clsUserInfo user);
    ILogger Logger { get; set; }
    IPasswordHasher<clsUserInfo> PasswordHasher { get; set; }
    IList<IUserValidator<clsUserInfo>> UserValidators { get; }
    IList<IPasswordValidator<clsUserInfo>> PasswordValidators { get; }
    ILookupNormalizer KeyNormalizer { get; set; }
    IdentityErrorDescriber ErrorDescriber { get; set; }
    IdentityOptions Options { get; set; }
    bool SupportsUserAuthenticationTokens { get; }
    bool SupportsUserAuthenticatorKey { get; }
    bool SupportsUserTwoFactorRecoveryCodes { get; }
    bool SupportsUserTwoFactor { get; }
    bool SupportsUserPassword { get; }
    bool SupportsUserSecurityStamp { get; }
    bool SupportsUserRole { get; }
    bool SupportsUserLogin { get; }
    bool SupportsUserEmail { get; }
    bool SupportsUserPhoneNumber { get; }
    bool SupportsUserClaim { get; }
    bool SupportsUserLockout { get; }
    bool SupportsQueryableUsers { get; }
    IQueryable<clsUserInfo> Users { get; }

    #endregion

    #region CustomMembers

    Guid GetLoggedInUserId();

    #endregion
}