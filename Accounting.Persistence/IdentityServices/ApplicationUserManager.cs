using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Identity;
using Accounting.Persistence.Context;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Accounting.Persistence.IdentityServices;

public class ApplicationUserManager
    : UserManager<clsUserInfo>, IApplicationUserManager
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly DbSet<clsUserInfo> _users;

    public ApplicationUserManager(
        IApplicationUserStore store,
        IOptions<IdentityOptions> optionsAccessor,
        IPasswordHasher<clsUserInfo> passwordHasher,
        IEnumerable<IUserValidator<clsUserInfo>> userValidators,
        IEnumerable<IPasswordValidator<clsUserInfo>> passwordValidators,
        ILookupNormalizer keyNormalizer,
        IdentityErrorDescriber errors,
        IServiceProvider services,
        ILogger<ApplicationUserManager> logger,
        IDataBaseContext databaseContext,
        IHttpContextAccessor httpContextAccessor)
        : base(
            (UserStore<clsUserInfo, clsRole, DataBaseContext, Guid, UserClaim, clsUserInRole, UserLogin, UserToken,
                RoleClaim>)store,
            optionsAccessor, passwordHasher, userValidators, passwordValidators,
            keyNormalizer, errors, services, logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _users = databaseContext.Set<clsUserInfo>();
    }

    #region CustomMembers

    public Guid GetLoggedInUserId() => _httpContextAccessor.HttpContext.GetLoggedInUserId();
   

    #endregion
}
