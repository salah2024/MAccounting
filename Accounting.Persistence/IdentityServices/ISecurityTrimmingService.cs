using System.Security.Claims;

namespace Accounting.Persistence.IdentityServices;

/// <summary>
/// https://www.dntips.ir/post/2581
/// Dynamic permission
/// </summary>
public interface ISecurityTrimmingService
{
    bool CanCurrentUserAccess(string area, string controller, string action);
    bool CanUserAccess(ClaimsPrincipal user, string area, string controller, string action);
}