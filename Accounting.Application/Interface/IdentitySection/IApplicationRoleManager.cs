using System.Security.Claims;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Interface.IdentitySection;

public interface IApplicationRoleManager : IDisposable
{
    #region BaseMembers

    Task<IdentityResult> CreateAsync(clsRole role);
    Task UpdateNormalizedRoleNameAsync(clsRole role);
    Task<IdentityResult> UpdateAsync(clsRole role);
    Task<IdentityResult> DeleteAsync(clsRole role);
    Task<bool> RoleExistsAsync(string roleName);
    string NormalizeKey(string key);
    Task<clsRole> FindByIdAsync(string roleId);
    Task<string?> GetRoleNameAsync(clsRole role);
    Task<IdentityResult> SetRoleNameAsync(clsRole role, string name);
    Task<string> GetRoleIdAsync(clsRole role);
    Task<clsRole> FindByNameAsync(string roleName);
    Task<IdentityResult> AddClaimAsync(clsRole role, Claim claim);
    Task<IdentityResult> RemoveClaimAsync(clsRole role, Claim claim);
    Task<IList<Claim>> GetClaimsAsync(clsRole role);
    ILogger Logger { get; set; }
    IList<IRoleValidator<clsRole>> RoleValidators { get; }
    IdentityErrorDescriber ErrorDescriber { get; set; }
    ILookupNormalizer KeyNormalizer { get; set; }
    IQueryable<clsRole> Roles { get; }
    bool SupportsQueryableRoles { get; }
    bool SupportsRoleClaims { get; }


    #endregion


}