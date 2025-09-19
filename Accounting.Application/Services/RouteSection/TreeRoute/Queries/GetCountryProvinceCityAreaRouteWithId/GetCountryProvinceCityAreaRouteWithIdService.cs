using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.TreeRoute.Queries.GetCountryProvinceCityAreaRouteWithId;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.TreeRoute.Queries.GetCountryProvinceCityAreaRouteWithId;

public class GetCountryProvinceCityAreaRouteWithIdService: IGetCountryProvinceCityAreaRouteWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetCountryProvinceCityAreaRouteWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<ResultCountryProvinceCityAreaRouteWithIdDto> GetCountryProvinceCityAreaRouteWithId(RequestGetCountryProvinceCityAreaRouteWithIdDto request)
    {
        try
        {
            switch (request.SectionName.ToLower())
            {
                case "country":
                case "province":
                case "city":
                {
                    ResultCountryProvinceCityAreaRouteWithIdDto ProvinceCity = _context.ProvinceCities.Where(x => x.ID == request.Id)
                        .Select(item => new ResultCountryProvinceCityAreaRouteWithIdDto
                        {
                            Id = item.ID,
                            Name=item.Name,
                            ParentId=item.ParentId,
                            Lang=0,
                            Lat=0
                        }).FirstOrDefault();
                    return new ResultDto<ResultCountryProvinceCityAreaRouteWithIdDto>()
                    {
                        Data = ProvinceCity,
                        IsSuccess = true,
                        ListCount = 0,
                        Message = "The record found",
                    };
                }
                case "area":
                {
                    ResultCountryProvinceCityAreaRouteWithIdDto Area =
                        _context.Areas.Where(x => x.ID == request.Id).Select(item => new ResultCountryProvinceCityAreaRouteWithIdDto
                        {
                            Id = item.ID,
                            Name = item.Name,
                            ParentId = item.ProvinceCityId,
                            Lang = item.Lang,
                            Lat = item.Lat
                        }).FirstOrDefault();
                    return new ResultDto<ResultCountryProvinceCityAreaRouteWithIdDto>()
                    {
                        Data = Area,
                        IsSuccess = true,
                        ListCount = 0,
                        Message = "The record found",
                    };
                }
                case "route":
                {
                    ResultCountryProvinceCityAreaRouteWithIdDto Route =
                        _context.Routes.Where(x => x.ID == request.Id).Select(item => new ResultCountryProvinceCityAreaRouteWithIdDto
                        {
                            Id = item.ID,
                            Name = item.Name,
                            ParentId = item.AreaId,
                            Lang = item.Lang,
                            Lat = item.Lat
                        }).FirstOrDefault();
                    return new ResultDto<ResultCountryProvinceCityAreaRouteWithIdDto>()
                    {
                        Data = Route,
                        IsSuccess = true,
                        ListCount = 0,
                        Message = "The record found",
                    };
                }
                default:
                    break;
            }
            return new ResultDto<ResultCountryProvinceCityAreaRouteWithIdDto>
            {
                IsSuccess = false,
                Message = "section name was not founded"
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

            return new ResultDto<ResultCountryProvinceCityAreaRouteWithIdDto> ()
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}