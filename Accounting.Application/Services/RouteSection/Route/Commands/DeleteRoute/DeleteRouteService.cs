using Accounting.Application.Interface.RouteSection.Route.Commands.DeleteRoute;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using System.Reflection;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.RouteSection.Route.Commands.DeleteRoute;

public class DeleteRouteService : IDeleteRouteService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public DeleteRouteService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeleteRoute(RequestDeleteRouteDto Request)
    {
        try
        {
            bool blnCheckUseInSHA = _context.StorehouseAddresses.Any(x => x.RouteId == Request.RouteId);
            bool blnCheckUseInCPI = _context.CustomerPlaceInfo.Any(x => x.RouteId == Request.RouteId);
            if (blnCheckUseInSHA)
            {
                string strMessage = "can not delete, this route use in StorehouseAddress";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessage,
                };
            }

            var CurrentRoute = _context.Routes.FirstOrDefault(x => x.ID == Request.RouteId);
            if (CurrentRoute != null)
            {
                CurrentRoute.IsDeleted = true;
                CurrentRoute.RemoveDateTime = DateTime.Now;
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
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}