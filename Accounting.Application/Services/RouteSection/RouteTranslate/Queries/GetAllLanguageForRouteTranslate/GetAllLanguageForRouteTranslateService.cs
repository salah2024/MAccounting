using Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetAllLanguageForRouteTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetAllLanguageForRouteTranslate;

public class GetAllLanguageForRouteTranslateService: IGetAllLanguageForRouteTranslateService
{
    private IDataBaseContext _context;

    public GetAllLanguageForRouteTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllLanguageForRouteTranslateDto>> GetAllLanguageForRouteTranslate()
    {
        List<ResultGetAllLanguageForRouteTranslateDto> lstResultGetAllLanguageForComboDto =
            _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "language").Select(p => new ResultGetAllLanguageForRouteTranslateDto()
                {
                    LanguageName = p.Name,
                    LanguageId = p.ID,
                }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllLanguageForRouteTranslateDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = lstResultGetAllLanguageForComboDto,
        };
    }
}