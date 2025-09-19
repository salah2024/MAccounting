using Accounting.Application.Interface.UserSection.RoleTranslate.Commands.DeleteRoleTranslate;
using Accounting.Application.Interface.UserSection.RoleTranslate.Commands.InsertRoleTranslate;
using Accounting.Application.Interface.UserSection.RoleTranslate.Commands.UpdateRoleTranslate;
using Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetAllLanguageForRoleTranslate;
using Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetAllRoleTranslate;
using Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetRoleTranslateWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Users;

public interface IRoleTranslateFacad
{
    IInsertRoleTranslateService insertRoleTranslateService { get; }

    IUpdateRoleTranslateService updateRoleTranslateService { get; }

    IDeleteRoleTranslateService deleteRoleTranslateService { get; }

    IGetAllLanguageForRoleTranslateService getAllLanguageForRoleTranslateService { get; }

    IGetAllRoleTranslateService getAllRoleTranslateService { get; }

    IGetRoleTranslateWithIdService getRoleTranslateWithIdService { get; }
}