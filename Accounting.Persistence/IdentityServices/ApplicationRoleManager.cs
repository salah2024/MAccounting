using Accounting.Application.Interface.IdentitySection;
using Accounting.Domain.Entities.Identity;
using Accounting.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Accounting.Persistence.IdentityServices;

public class ApplicationRoleManager
    : RoleManager<clsRole>, IApplicationRoleManager
{
    public ApplicationRoleManager(
        IApplicationRoleStore store,
        IEnumerable<IRoleValidator<clsRole>> roleValidators,
        ILookupNormalizer keyNormalizer,
        IdentityErrorDescriber errors,
        ILogger<ApplicationRoleManager> logger)
        : base((RoleStore<clsRole, DataBaseContext, Guid, clsUserInRole, RoleClaim>)store,
            roleValidators, keyNormalizer, errors, logger)
    {
    }
}
