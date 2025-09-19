using Accounting.Common.Dto;
using Accounting.Application.Services.UserSection.RoleTranslate.Commands.InsertRoleTranslate;
using Accounting.Application.Services.UserSection.RoleTranslate.Forms;

namespace Accounting.Application.Interface.UserSection.RoleTranslate.Commands.InsertRoleTranslate;

public interface IInsertRoleTranslateService
{
    ResultDto<ResultInsertRoleTranslateDto> InsertRoleTranslate(NewRoleTranslateFrm reqFrm);
}