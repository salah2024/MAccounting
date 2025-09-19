using Accounting.Application.Services.UserSection.User.Queries.GetCurrentLanguage;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.GetCurrentLanguage;

public interface IGetCurrentLanguageService
{
    ResultDto<ResultGetCurrentLanguageForUserDto> GetCurrentLanguage(RequestGetCurrentLanguageForUserDto Request);
}