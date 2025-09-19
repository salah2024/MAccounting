using Accounting.Application.Services.UserSection.GuildsTranslate.Commands.DeleteGuildsTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.GuildsTranslate.Commands.DeleteGuildsTranslate;

public interface IDeleteGuildsTranslateService
{
    ResultDto DeleteGuildsTranslate(RequestDeleteGuildsTranslateDto reqFrm);
}