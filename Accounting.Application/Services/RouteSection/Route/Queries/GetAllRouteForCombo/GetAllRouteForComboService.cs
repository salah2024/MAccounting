using Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRouteForCombo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Services.RouteSection.Route.Queries.GetAllRouteForCombo;

public class GetAllRouteForComboService : IGetAllRouteForComboService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllRouteForComboService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllRouteForComboDto>> GetAllRouteForCombo(RequestGetAllRouteForComboDto Request, ResultGetTokenDto resultGetTokenDto)
    {
        var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
        var qryAllRouteForCombo = _context.Routes.OrderBy(x => x.Order).Select(p => new ResultGetAllRouteForComboDto()
        {
            RouteId = p.ID,
            RouteName = p.RouteTranslates.FirstOrDefault(r => r.LanguageId == languageId) != null ?
                p.RouteTranslates.FirstOrDefault(r => r.LanguageId == languageId).Name : p.Name,
            AreaId = p.AreaId,
        }).Where(x => x.AreaId == Request.AreaId).AsQueryable();
        if (qryAllRouteForCombo != null)
        {
            string strMessage = "The list was returned correctly";
            List<ResultGetAllRouteForComboDto> lstAllRoutesForCombo = qryAllRouteForCombo.ToList();
            return new ResultDto<List<ResultGetAllRouteForComboDto>>()
            {
                Data = lstAllRoutesForCombo,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = "An error occurred while listing";
            return new ResultDto<List<ResultGetAllRouteForComboDto>>()
            {
                Data = new List<ResultGetAllRouteForComboDto>(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}