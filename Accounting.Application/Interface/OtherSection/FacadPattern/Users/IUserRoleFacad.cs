using Accounting.Application.Interface.UserSection.UserRole.Queries.CheckUserInRole;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IUserRoleFacad
{
    ICheckUserInRoleService CheckUserInRoleService { get; }
}