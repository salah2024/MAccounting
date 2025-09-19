using Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetAllGuildsTranslate;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetAllGuildsTranslate;

public interface IGetAllGuildsTranslateService
{
    ResultDto<List<ResultGetAllGuildsTranslateDto>> GetAllGuildsTranslate(RequestGetAllGuildsTranslateDto reqFrm);
}