using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetGuildsTranslateWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetGuildsTranslateWithId;

public class GetGuildsTranslateWithIdService: IGetGuildsTranslateWithIdService
{
    private IDataBaseContext _context;

    public GetGuildsTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetGuildsTranslateWithIdDto> GetGuildsTranslateWithId(RequestGetGuildsTranslateWithIdDto reqFrm)
    {
        ResultGetGuildsTranslateWithIdDto getGuildsTranslate = _context.GuildsTranslates
            .Where(g => g.ID == reqFrm.GuildsTranslateId)
            .Select(item => new ResultGetGuildsTranslateWithIdDto()
            {
                Description = item.Description,
                Name = item.Name,
                LanguageId = item.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetGuildsTranslateWithIdDto>()
        {
            Data = getGuildsTranslate,
            IsSuccess = true,
            Message = "The record found"
        };
    }
}