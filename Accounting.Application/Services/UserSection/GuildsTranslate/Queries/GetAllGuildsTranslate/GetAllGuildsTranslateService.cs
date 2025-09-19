using Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetAllGuildsTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetAllGuildsTranslate;

public class GetAllGuildsTranslateService: IGetAllGuildsTranslateService
{
    private IDataBaseContext _context;

    public GetAllGuildsTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllGuildsTranslateDto>> GetAllGuildsTranslate(RequestGetAllGuildsTranslateDto reqFrm)
    {
        List<ResultGetAllGuildsTranslateDto> lstGetAllGuildsTranslate = _context.GuildsTranslates
            .Where(g => g.GuildId == reqFrm.GuildId)
            .Select(item => new ResultGetAllGuildsTranslateDto()
            {
                Id = item.ID,
                Description = item.Description,
                Name = item.Name,
                LanguageName = item.Language.Name
            }).ToList();
        return new ResultDto<List<ResultGetAllGuildsTranslateDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstGetAllGuildsTranslate,
            ListCount = lstGetAllGuildsTranslate.Count
        };
    }
}