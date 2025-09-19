using Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetAllUserGroupTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetAllUserGroupTranslate;

public interface IGetAllUserGroupTranslateService
{
    ResultDto<List<ResultGetAllUserGroupTranslateDto>> GetAllUserGroupTranslate(RequestGetAllUserGroupTranslateDto reqFrm);
}