using System.Security.Claims;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.Interface.IdentitySection;

public interface IApplicationUserStore : IDisposable
{
    #region BaseMembers
    Task<string> GetUserIdAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<string?> GetUserNameAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task SetUserNameAsync(clsUserInfo user, string userName, CancellationToken cancellationToken);
    Task<string?> GetNormalizedUserNameAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task SetNormalizedUserNameAsync(clsUserInfo user, string normalizedName, CancellationToken cancellationToken);
    Task<IdentityResult> CreateAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<IdentityResult> UpdateAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<IdentityResult> DeleteAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<clsUserInfo> FindByIdAsync(string userId, CancellationToken cancellationToken);
    Guid ConvertIdFromString(string? id);
    string? ConvertIdToString(Guid id);
    Task<clsUserInfo> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken);
    Task SetPasswordHashAsync(clsUserInfo user, string passwordHash, CancellationToken cancellationToken);
    Task<string?> GetPasswordHashAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<bool> HasPasswordAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<IList<Claim>> GetClaimsAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task AddClaimsAsync(clsUserInfo user, IEnumerable<Claim> claims, CancellationToken cancellationToken);
    Task ReplaceClaimAsync(clsUserInfo user, Claim claim, Claim newClaim, CancellationToken cancellationToken);
    Task RemoveClaimsAsync(clsUserInfo user, IEnumerable<Claim> claims, CancellationToken cancellationToken);
    Task AddLoginAsync(clsUserInfo user, UserLoginInfo login, CancellationToken cancellationToken);
    Task RemoveLoginAsync(clsUserInfo user, string loginProvider, string providerKey, CancellationToken cancellationToken);
    Task<IList<UserLoginInfo>> GetLoginsAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<clsUserInfo> FindByLoginAsync(string loginProvider, string providerKey, CancellationToken cancellationToken);
    Task<bool> GetEmailConfirmedAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task SetEmailConfirmedAsync(clsUserInfo user, bool confirmed, CancellationToken cancellationToken);
    Task SetEmailAsync(clsUserInfo user, string email, CancellationToken cancellationToken);
    Task<string?> GetEmailAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<string?> GetNormalizedEmailAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task SetNormalizedEmailAsync(clsUserInfo user, string normalizedEmail, CancellationToken cancellationToken);
    Task<clsUserInfo> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken);
    Task<DateTimeOffset?> GetLockoutEndDateAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task SetLockoutEndDateAsync(clsUserInfo user, DateTimeOffset? lockoutEnd, CancellationToken cancellationToken);
    Task<int> IncrementAccessFailedCountAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task ResetAccessFailedCountAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<int> GetAccessFailedCountAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<bool> GetLockoutEnabledAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task SetLockoutEnabledAsync(clsUserInfo user, bool enabled, CancellationToken cancellationToken);
    Task SetPhoneNumberAsync(clsUserInfo user, string phoneNumber, CancellationToken cancellationToken);
    Task<string?> GetPhoneNumberAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<bool> GetPhoneNumberConfirmedAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task SetPhoneNumberConfirmedAsync(clsUserInfo user, bool confirmed, CancellationToken cancellationToken);
    Task SetSecurityStampAsync(clsUserInfo user, string stamp, CancellationToken cancellationToken);
    Task<string> GetSecurityStampAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task SetTwoFactorEnabledAsync(clsUserInfo user, bool enabled, CancellationToken cancellationToken);
    Task<bool> GetTwoFactorEnabledAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<IList<clsUserInfo>> GetUsersForClaimAsync(Claim claim, CancellationToken cancellationToken);
    Task SetTokenAsync(clsUserInfo user, string loginProvider, string name, string value, CancellationToken cancellationToken);
    Task RemoveTokenAsync(clsUserInfo user, string loginProvider, string name, CancellationToken cancellationToken);
    Task<string?> GetTokenAsync(clsUserInfo user, string loginProvider, string name, CancellationToken cancellationToken);
    Task SetAuthenticatorKeyAsync(clsUserInfo user, string key, CancellationToken cancellationToken);
    Task<string?> GetAuthenticatorKeyAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<int> CountCodesAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task ReplaceCodesAsync(clsUserInfo user, IEnumerable<string> recoveryCodes, CancellationToken cancellationToken);
    Task<bool> RedeemCodeAsync(clsUserInfo user, string code, CancellationToken cancellationToken);
    IdentityErrorDescriber ErrorDescriber { get; set; }
    IQueryable<clsUserInfo> Users { get; }
    bool AutoSaveChanges { get; set; }
    Task<IList<clsUserInfo>> GetUsersInRoleAsync(string normalizedRoleName, CancellationToken cancellationToken);
    Task AddToRoleAsync(clsUserInfo user, string normalizedRoleName, CancellationToken cancellationToken);
    Task RemoveFromRoleAsync(clsUserInfo user, string normalizedRoleName, CancellationToken cancellationToken);
    Task<IList<string>> GetRolesAsync(clsUserInfo user, CancellationToken cancellationToken);
    Task<bool> IsInRoleAsync(clsUserInfo user, string normalizedRoleName, CancellationToken cancellationToken);

    #endregion
}