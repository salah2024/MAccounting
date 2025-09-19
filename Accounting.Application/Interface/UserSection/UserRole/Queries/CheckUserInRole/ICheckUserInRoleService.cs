namespace Accounting.Application.Interface.UserSection.UserRole.Queries.CheckUserInRole;

public interface ICheckUserInRoleService
{
    /// <summary>
    /// آیا کاربر این نقش را دارد
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="roleId"></param>
    /// <returns></returns>
    Task<bool> ExecuteAsync(Guid userId, Guid roleId);
}