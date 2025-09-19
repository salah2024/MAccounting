using Accounting.Application.Services.UserSection.UserGroupTranslate.Commands.DeleteUserGroupTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroupTranslate.Commands.DeleteUserGroupTranslate;

public interface IDeleteUserGroupTranslateService
{
    ResultDto DeleteUserGroupTranslate(RequestDeleteUserGroupTranslateDto reqFrm);
}