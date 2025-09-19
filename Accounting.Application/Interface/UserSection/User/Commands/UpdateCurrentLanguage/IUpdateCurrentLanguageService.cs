using Accounting.Application.Services.UserSection.User.Commands.UpdateCurrentLanguage;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.UpdateCurrentLanguage;

public interface IUpdateCurrentLanguageService
{
    ResultDto<ResultUpdateCurrentLanguageDto> UpdateCurrentLanguage(RequestUpdateCurrentLanguageDto request);
}