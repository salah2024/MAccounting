using Accounting.Application.Services.UserSection.RoleTranslate.Queries.GetAllLanguageForRoleTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.RoleTranslate.Queries.GetAllLanguageForRoleTranslate;

public interface IGetAllLanguageForRoleTranslateService
{
    ResultDto<List<ResultGetAllLanguageForRoleTranslateDto>> GetAllLanguageForRoleTranslate();
}