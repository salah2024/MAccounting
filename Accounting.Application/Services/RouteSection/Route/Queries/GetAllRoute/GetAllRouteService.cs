using Accounting.Application.Interface.RouteSection.Route.Queries.GetAllRoute;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Pagination;
using Microsoft.AspNetCore.Http;
using Accounting.Common.IdentityToolkit;

namespace Accounting.Application.Services.RouteSection.Route.GetAllRoute.Queries;

public class GetAllRouteService: IGetAllRouteService
{
    private readonly IDataBaseContext _context;
    private readonly Guid languageId;

    public GetAllRouteService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        languageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
    }

    public ResultDto<List<ResultGetAllRouteDto>> GetAllRoute(RequestGetAllRouteDto Request)
    {
            //var languageId = Guid.Parse(resultGetTokenDto.LanguageId);
            int rowsCount = 0;
            var qryAllRoute = _context.Routes.OrderBy(x=>x.Order).Select(p => new ResultGetAllRouteDto()
            {
                RouteId = p.ID,
                RouteName = p.RouteTranslates.FirstOrDefault(r=>r.LanguageId == languageId)!=null?
                    p.RouteTranslates.FirstOrDefault(r=>r.LanguageId == languageId).Name:p.Name,
                Lang = p.Lang,
                Lat = p.Lat,
                AreaId=p.AreaId,
            }).Where(x=>x.AreaId==Request.AreaId).AsQueryable();
            string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
            string strSearchValue = Request.parameterAndSearchValue.SearchValue;
            List<ResultGetAllRouteDto> lstAllRoutes = new List<ResultGetAllRouteDto>();
            if (qryAllRoute != null)
            {
                //if (strParameter.Length == 0)
                //{
                //    lstAllRoutes = qryAllRoute.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                //}
                //else 
                if (strParameter.Contains("All") || strParameter[0] == "")
                {
                    qryAllRoute = qryAllRoute.Where(x => x.RouteName.Contains(strSearchValue));
                    lstAllRoutes = qryAllRoute.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }
                else
                {
                    foreach (var item in strParameter)
                    {
                        switch (item.ToLower())
                        {
                            case "name":
                            {
                                qryAllRoute = qryAllRoute.Where(x => x.RouteName.Contains(strSearchValue));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    lstAllRoutes = qryAllRoute.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
                }

                string strMessage = "The list was returned correctly";
                return new ResultDto<List<ResultGetAllRouteDto>>()
                {
                    Data = lstAllRoutes,
                    IsSuccess = true,
                    Message = strMessage,
                    ListCount = rowsCount
                };
            }
            else
            {
                string strMessage = "An error occurred while listing";
                return new ResultDto<List<ResultGetAllRouteDto>>()
                {
                    Data = new List<ResultGetAllRouteDto>(),
                    IsSuccess = false,
                    Message = strMessage,
                    ListCount = 0
                };
            }
    }
}