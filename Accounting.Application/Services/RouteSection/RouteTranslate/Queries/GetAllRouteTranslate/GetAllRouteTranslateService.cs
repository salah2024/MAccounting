using Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetAllRouteTranslate;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetAllRouteTranslate;

public class GetAllRouteTranslateService: IGetAllRouteTranslateService
{
    private IDataBaseContext _context;

    public GetAllRouteTranslateService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllRouteTranslateDto>> GetAllRouteTranslates(RequestGetAllRouteTranslateDto reqFrm)
    {
        List<ResultGetAllRouteTranslateDto> lstGetAllRouteTranslate = _context.RouteTranslates
            .Where(g => g.RouteId == reqFrm.RouteId)
            .Select(item => new ResultGetAllRouteTranslateDto()
            {
                Id = item.ID,
                Description = item.Description,
                Name = item.Name,
                LanguageName = item.Language.Name
            }).ToList();
        return new ResultDto<List<ResultGetAllRouteTranslateDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstGetAllRouteTranslate,
            ListCount = lstGetAllRouteTranslate.Count
        };
    }
}