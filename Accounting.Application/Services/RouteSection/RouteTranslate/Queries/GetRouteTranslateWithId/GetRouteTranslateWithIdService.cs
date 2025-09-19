using Accounting.Application.Interface.RouteSection.RouteTranslate.Queries.GetRouteTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.RouteSection.RouteTranslate.Queries.GetRouteTranslateWithId;

public class GetRouteTranslateWithIdService: IGetRouteTranslateWithIdService
{
    private IDataBaseContext _context;

    public GetRouteTranslateWithIdService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetRouteTranslateWithIdDto> GetRouteTranslateWithId(RequestGetRouteTranslateWithIdDto reqFrm)
    {
        ResultGetRouteTranslateWithIdDto getRouteTranslate = _context.RouteTranslates
            .Where(g => g.ID == reqFrm.RouteTranslateId)
            .Select(item => new ResultGetRouteTranslateWithIdDto()
            {
                Description = item.Description,
                Name = item.Name,
                LanguageId = item.LanguageId
            }).FirstOrDefault();
        return new ResultDto<ResultGetRouteTranslateWithIdDto>()
        {
            Data = getRouteTranslate,
            IsSuccess = true,
            Message = "The record found"
        };
    }
}