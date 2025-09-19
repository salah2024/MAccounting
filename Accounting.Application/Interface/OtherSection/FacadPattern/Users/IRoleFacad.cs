using Accounting.Application.Interface.UserSection.Role.Commands.DeleteRole;
using Accounting.Application.Interface.UserSection.Role.Commands.InsertRole;
using Accounting.Application.Interface.UserSection.Role.Commands.UpdateRole;
using Accounting.Application.Interface.UserSection.Role.Queries.GetAllRoles;
using Accounting.Application.Interface.UserSection.Role.Queries.GetAllRolesForCheckBox;
using Accounting.Application.Interface.UserSection.Role.Queries.GetRoleWithId;
using Accounting.Application.Interface.UserSection.Role.Queries.ViewRoleDetails;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IRoleFacad
{
    IGetAllRolesService getAllRolesService { get; }
    IInsertNewRoleService insertNewRoleService { get; }
    IUpdateRoleService updateRoleService { get; }
    IDeleteRoleService deleteRoleService { get; }
    IGetRoleWithIdService getRoleWithIdService { get; }
    IViewRoleDetailsService viewRoleDetailsService { get; }
    IGetAllRolesForCheckBoxService getAllRolesForCheckBoxService { get; }
}