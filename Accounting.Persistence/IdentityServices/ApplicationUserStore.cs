using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.Identity;
using Accounting.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Accounting.Persistence.IdentityServices;

public class ApplicationUserStore
    : UserStore<clsUserInfo, clsRole, DataBaseContext, Guid, UserClaim, clsUserInRole, UserLogin, UserToken, RoleClaim>,
        IApplicationUserStore
{
    public ApplicationUserStore(
        IDataBaseContext databaseContext,
        IdentityErrorDescriber? describer = null)
        : base((DataBaseContext)databaseContext, describer)
    {
        AutoSaveChanges = false;
    }
}
