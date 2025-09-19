using Accounting.Application.Services.UserSection.UserGroupTranslate.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.UpdateUserGroupTranslate;

public interface IUpdateUserGroupTranslateService
{
    ResultDto UpdateUserGroupTranslate(UpdateUserGroupTranslateFrm reqFrm);
}