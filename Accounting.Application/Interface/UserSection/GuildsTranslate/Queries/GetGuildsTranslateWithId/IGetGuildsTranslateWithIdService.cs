using Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetGuildsTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetGuildsTranslateWithId;

public interface IGetGuildsTranslateWithIdService
{
    ResultDto<ResultGetGuildsTranslateWithIdDto>
        GetGuildsTranslateWithId(RequestGetGuildsTranslateWithIdDto reqFrm);
}