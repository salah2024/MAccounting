using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.RouteSection.TreeRoute.Commands.DeleteTreeRoute;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.TreeRoute.Commands.DeleteTreeRoute;

public class DeleteTreeRouteService : IDeleteTreeRouteService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public DeleteTreeRouteService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeleteTreeRoute(RequestDeleteTreeRouteDto Request)
    {
        try
        {
            var blnCheckUsedId = _context.ProvinceCities.Any(p => p.ParentId == Request.Id);
            var blnCheckUsedIdInArea = _context.Areas.Any(p => p.ProvinceCityId == Request.Id);
            
            switch (Request.SectionName.ToLower())
            {
                case "country":
                case "province":
                case "city":
                {
                    var CurrentProvinceCity = _context.ProvinceCities.FirstOrDefault(x => x.ID == Request.Id);
                    if (CurrentProvinceCity != null)
                    {
                        if (!blnCheckUsedId)
                        {
                            CurrentProvinceCity.IsDeleted = true;
                            CurrentProvinceCity.RemoveDateTime = DateTime.Now;
                            _context.SaveChanges();

                            string strMessage = "Delete was successful";
                            return new ResultDto
                            {
                                IsSuccess = true,
                                Message = strMessage,
                            };
                        }
                        else
                        {
                            string strMessage = "can not delete, this item used";
                            return new ResultDto
                            {
                                IsSuccess = true,
                                Message = strMessage,
                            };
                        }
                    }
                    else
                    {
                        string strMessage = "The record was not found";
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = strMessage,
                        };
                    }
                }
                case "area":
                {
                    
                    var CurrentArea = _context.Areas.FirstOrDefault(x => x.ID == Request.Id);
                    if (CurrentArea != null)
                    {
                        if (!blnCheckUsedIdInArea)
                        {
                            CurrentArea.IsDeleted = true;
                            CurrentArea.RemoveDateTime = DateTime.Now;
                            _context.SaveChanges();
                            string strMessage = "Delete was successful";
                            return new ResultDto
                            {
                                IsSuccess = true,
                                Message = strMessage,
                            };
                        }
                        else
                        {
                            string strMessage = "can not delete, this item used";
                            return new ResultDto
                            {
                                IsSuccess = true,
                                Message = strMessage,
                            };
                        }
                    }
                    else
                    {
                        string strMessage = "The record was not found";
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = strMessage,
                        };
                    }
                }
                case "route":
                {
                    string strMessage = string.Empty;
                    bool blnCheckUseInSHA = _context.StorehouseAddresses.Any(x => x.RouteId == Request.Id);
                    bool blnCheckUseInCPI = _context.CustomerPlaceInfo.Any(x => x.RouteId == Request.Id);
                    var CurrentRoute = _context.Routes.FirstOrDefault(x => x.ID == Request.Id);
                    if (CurrentRoute != null)
                    {
                        if (blnCheckUseInSHA)
                        {
                            strMessage = "can not delete, this item used In Storehouse Addresses";
                            return new ResultDto
                            {
                                Message = strMessage
                            };
                        }
                        if (blnCheckUseInCPI)
                        {
                            strMessage = "can not delete, this item used In Customer PlaceInfo";
                            return new ResultDto
                            {
                                Message = strMessage
                            };
                        }
                        CurrentRoute.IsDeleted = true;
                        CurrentRoute.RemoveDateTime = DateTime.Now;
                        _context.SaveChanges();

                        strMessage = "Delete was successful";
                        return new ResultDto
                        {
                            IsSuccess = true,
                            Message = strMessage,
                        };
                         
                    }
                    else
                    {
                        strMessage = "The record was not found";
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = strMessage,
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
            string strMessage = "An error occurred while deleting";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}