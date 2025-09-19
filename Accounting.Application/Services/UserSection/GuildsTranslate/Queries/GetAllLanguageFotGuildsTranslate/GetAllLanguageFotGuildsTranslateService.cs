using Accounting.Application.Interface.UserSection.GuildsTranslate.Queries.GetAllLanguageForGuildsTranslate;
using Accounting.Common.Dto;
using Accounting.Application.Interface.OtherSection.Context;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetAllLanguageFotGuildsTranslate;

public class GetAllLanguageFotGuildsTranslateService: IGetAllLanguageForGuildsTranslateService
{
    private readonly IDataBaseContext _context;

    public GetAllLanguageFotGuildsTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguageForGuildsTranslateDto>> GetAllLanguagesForGuildsTranslate()
    {
        List<ResultGetAllLanguageForGuildsTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForGuildsTranslateDto()
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForGuildsTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}