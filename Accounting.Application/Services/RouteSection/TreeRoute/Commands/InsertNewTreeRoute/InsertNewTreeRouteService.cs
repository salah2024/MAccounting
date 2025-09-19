using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.TreeRoute.Commands.InsertNewTreeRoute;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.RouteManagement;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.TreeRoute.Commands.InsertNewTreeRoute;

public class InsertNewTreeRouteService : IInsertNewTreeRouteService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public InsertNewTreeRouteService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto InsertNewTreeRoute(InsertNewTreeRouteDto request)
    {
        try
        {
            switch (request.SectionName.ToLower())
            {
                case "country":
                case "province":
                case "city":
                {
                    clsProvinceCity ProvinceCity = _context.ProvinceCities.Where(x => x.ParentId == request.ParentId)
                        .OrderByDescending(x => x.Priority).FirstOrDefault();
                    int Priority = 1;
                    if (ProvinceCity != null)
                        Priority = ProvinceCity.Priority + 1;
                    clsProvinceCity provinceCity = new clsProvinceCity
                    {
                        Name = request.Name,
                        ParentId = request.ParentId,
                        Priority = Priority,
                        Des=""
                    };
                    _context.ProvinceCities.Add(provinceCity);
                    break;
                }
                case "area":
                {
                    long Order = 1;
                    clsArea Area = 
                        _context.Areas.Where(x => x.ProvinceCityId == request.ParentId)
                            .OrderByDescending(x => x.Order).FirstOrDefault();

                    if (Area!=null)
                    {
                        Order = Area.Order + 1;
                    }
                    clsArea area = new clsArea
                    {
                        ProvinceCityId = request.ParentId,
                        Name = request.Name,
                        Lang = request.Lang,
                        Lat = request.Lat,
                        Order = Order,
                    };
                    _context.Areas.Add(area);
                    break;
                }
                case "route":
                {
                    long Order = 1;
                    clsRoute Route =
                        _context.Routes.Where(x => x.AreaId == request.ParentId)
                            .OrderByDescending(x => x.Order).FirstOrDefault();

                    if (Route != null)
                    {
                        Order = Route.Order + 1;
                    }

                    clsRoute route = new clsRoute
                    {
                        AreaId = request.ParentId,
                        Name = request.Name,
                        Lang = request.Lang,
                        Lat = request.Lat,
                        Order = Order
                    };
                    _context.Routes.Add(route);
                    break;
                }
                default:
                    break;
            }
            _context.SaveChanges();

            string strMessage = "insert was done correctly";
            return new ResultDto
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}