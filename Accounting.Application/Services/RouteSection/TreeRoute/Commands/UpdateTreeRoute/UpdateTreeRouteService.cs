using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.TreeRoute.Commands.UpdateTreeRoute;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.TreeRoute.Commands.UpdateTreeRoute;

public class UpdateTreeRouteService: IUpdateTreeRouteService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public UpdateTreeRouteService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto UpdateTreeRoute(UpdateTreeRouteDto Request)
    {
        try
        {
            switch (Request.SectionName.ToLower())
            {
                case "country":
                case "province":
                case "city":
                {
                    var CurrentProvinceCity = _context.ProvinceCities.FirstOrDefault(x => x.ID == Request.Id);
                    if (CurrentProvinceCity != null)
                    {
                        CurrentProvinceCity.Name = Request.Name;
                        CurrentProvinceCity.UpdateDateTime = DateTime.Now;
                        _context.SaveChanges();

                        return new ResultDto
                        {
                            IsSuccess = true,
                            Message = "Update was successful",
                        };
                    }
                    else
                    {
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = "The record was not found",
                        };
                    }
                }
                case "area":
                {
                    var CurrentArea = _context.Areas.FirstOrDefault(x => x.ID == Request.Id);
                    if (CurrentArea != null)
                    {
                        CurrentArea.Name = Request.Name;
                        CurrentArea.Lat = Request.Lat;
                        CurrentArea.Lang = Request.Lang;
                        CurrentArea.UpdateDateTime = DateTime.Now;
                        _context.SaveChanges();

                        return new ResultDto
                        {
                            IsSuccess = true,
                            Message = "Update was successful",
                        };
                    }
                    else
                    {
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = "The record was not found",
                        };
                    }
                }
                case "route":
                {
                    var CurrentRoute = _context.Routes.FirstOrDefault(x => x.ID == Request.Id);
                    if (CurrentRoute != null)
                    {
                        CurrentRoute.Name = Request.Name;
                        CurrentRoute.Lat = Request.Lat;
                        CurrentRoute.Lang = Request.Lang;
                        CurrentRoute.UpdateDateTime = DateTime.Now;
                        _context.SaveChanges();

                        return new ResultDto
                        {
                            IsSuccess = true,
                            Message = "Update was successful",
                        };
                    }
                    else
                    {
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = "The record was not found",
                        };
                    }
                }
                default:
                    break;
            }
            return new ResultDto
            {
                IsSuccess = false,
                Message = "section name was not founded",
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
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