using Accounting.Application.Interface.RouteSection.Route.Commands.UpdateRoute;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.RouteSection.Route.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using System.Reflection;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.RouteSection.Route.Commands.UpdateRoute;

public class UpdateRouteService: IUpdateRouteService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UpdateRouteService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto UpdateRoute(UpdateRouteFrm Request)
    {
        try
        {
            var CurrentRoute = _context.Routes.FirstOrDefault(x => x.ID == Request.RouteId);
            if (CurrentRoute != null)
            {
                CurrentRoute.Name = Request.Name;
                CurrentRoute.Lat = Request.Lat;
                CurrentRoute.Lang = Request.Lang;
                CurrentRoute.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();

                string strMessage = "Update was successful";
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = strMessage,
                };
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

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}