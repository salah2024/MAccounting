using Accounting.Application.Services.UserSection.UserGroupTranslate.Commands.InsertUserGroupTranslate;
using Accounting.Application.Services.UserSection.UserGroupTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.InsertUserGroupTranslate;

public interface IInsertUserGroupTranslateService
{
    ResultDto<ResultInsertUserGroupTranslateDto> InsertUserGroupTranslate(NewUserGroupTranslateFrm reqFrm);
}