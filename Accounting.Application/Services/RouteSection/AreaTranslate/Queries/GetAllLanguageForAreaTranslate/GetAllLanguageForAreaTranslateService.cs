using Accounting.Application.Interface.RouteSection.AreaTranslate.Queries.GetAllLanguageForAreaTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.RouteSection.AreaTranslate.Queries.GetAllLanguageForAreaTranslate;

public class GetAllLanguageForAreaTranslateService: IGetAllLanguageForAreaTranslateService
{
    private IDataBaseContext _context;

    public GetAllLanguageForAreaTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguageForAreaTranslateDto>> GetAllLanguageForAreaTranslate()
    {
        List<ResultGetAllLanguageForAreaTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForAreaTranslateDto()
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForAreaTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}