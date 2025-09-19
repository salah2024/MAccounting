using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.Identity;
using Accounting.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Accounting.Persistence.IdentityServices;

public class ApplicationRoleStore
    : RoleStore<clsRole, DataBaseContext, Guid, clsUserInRole, RoleClaim>,
        IApplicationRoleStore
{
    public ApplicationRoleStore(
        IDataBaseContext databaseContext,
        IdentityErrorDescriber? describer = null)
        : base((DataBaseContext)databaseContext, describer)
    {
        AutoSaveChanges = false;
    }
}
