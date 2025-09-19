using Accounting.Common.Dto;
using Accounting.Application.Services.UserSection.RoleTranslate.Commands.DeleteRoleTranslate;

namespace Accounting.Application.Interface.UserSection.RoleTranslate.Commands.DeleteRoleTranslate;

public interface IDeleteRoleTranslateService
{
    ResultDto DeleteRoleTranslate(RequestDeleteRoleTranslateDto reqFrm);
}