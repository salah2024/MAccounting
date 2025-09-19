using System.Security.Claims;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.Interface.IdentitySection;

public interface IApplicationRoleStore : IDisposable
{
    #region BaseMemebers

    Task<IdentityResult> CreateAsync(clsRole role, CancellationToken cancellationToken);
    Task<IdentityResult> UpdateAsync(clsRole role, CancellationToken cancellationToken);
    Task<IdentityResult> DeleteAsync(clsRole role, CancellationToken cancellationToken);
    Task<string> GetRoleIdAsync(clsRole role, CancellationToken cancellationToken);
    Task<string?> GetRoleNameAsync(clsRole role, CancellationToken cancellationToken);
    Task SetRoleNameAsync(clsRole role, string roleName, CancellationToken cancellationToken);
    Guid ConvertIdFromString(string id);
    string? ConvertIdToString(Guid id);
    Task<clsRole> FindByIdAsync(string id, CancellationToken cancellationToken);
    Task<clsRole> FindByNameAsync(string normalizedName, CancellationToken cancellationToken);
    Task<string?> GetNormalizedRoleNameAsync(clsRole role, CancellationToken cancellationToken);
    Task SetNormalizedRoleNameAsync(clsRole role, string normalizedName, CancellationToken cancellationToken);
    Task<IList<Claim>> GetClaimsAsync(clsRole role, CancellationToken cancellationToken);
    Task AddClaimAsync(clsRole role, Claim claim, CancellationToken cancellationToken);
    Task RemoveClaimAsync(clsRole role, Claim claim, CancellationToken cancellationToken);
    IdentityErrorDescriber ErrorDescriber { get; set; }
    bool AutoSaveChanges { get; set; }
    IQueryable<clsRole> Roles { get; }

    #endregion
}