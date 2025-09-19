using Accounting.Common.Dto;
using Accounting.Application.Services.UserSection.RoleTranslate.Forms;

namespace Accounting.Application.Interface.UserSection.RoleTranslate.Commands.UpdateRoleTranslate;

public interface IUpdateRoleTranslateService
{
    ResultDto UpdateRoleTranslate(UpdateRoleTranslateFrm reqFrm);
}