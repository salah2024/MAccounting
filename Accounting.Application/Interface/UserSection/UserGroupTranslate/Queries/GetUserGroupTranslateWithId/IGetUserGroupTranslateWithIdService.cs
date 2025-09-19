using Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetUserGroupTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetUserGroupTranslateWithId;

public interface IGetUserGroupTranslateWithIdService
{
    ResultDto<ResultGetUserGroupTranslateWithIdDto> GetUserGroupTranslateWithId(
        RequestGetUserGroupTranslateWithIdDto reqFrm);
}