using Accounting.Application.Services.UserSection.UserGroupTranslate.Queries.GetAllLanguageFotUserGroupTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.UserGroupTranslate.Queries.GetAllLanguageFotUserGroupTranslate;

public interface IGetAllLanguageFotUserGroupTranslateService
{
    ResultDto<List<ResultGetAllLanguageForUserGroupTranslateDto>> GetAllLanguageFotUserGroupTranslate();
}