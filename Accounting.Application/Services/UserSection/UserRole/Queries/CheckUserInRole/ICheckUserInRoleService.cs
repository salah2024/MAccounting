using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.UserRole.Queries.CheckUserInRole;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.UserRole.Queries.CheckUserInRole;

public class CheckUserInRoleService(IDataBaseContext context) : ICheckUserInRoleService
{
    public Task<bool> ExecuteAsync(Guid userId, Guid roleId)
    {
        return context.UserInRoles.Where(x => x.UserId == userId)
            .AnyAsync(x => x.RoleId == roleId);
    }
}