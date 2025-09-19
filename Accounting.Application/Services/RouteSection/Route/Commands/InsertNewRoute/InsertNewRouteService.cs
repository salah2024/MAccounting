using Accounting.Application.Interface.RouteSection.Route.Commands.InsertNewRoute;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.RouteSection.Route.Forms;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Common.LoggedSave;
using System.Reflection;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.RouteSection.Route.Commands.InsertNewRoute;

public class InsertNewRouteService: IInsertNewRouteService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewRouteService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context=context;
        _appLogService=appLogService;
    }
    public ResultDto<ResultInsertNewRouteDto> InsertNewRoute(NewRouteFrm request)
    {
        try
        {
            clsRoute Route = new clsRoute
            {
                AreaId = request.AreaId,
                Name = request.Name,
                Lang=request.Lang,
                Lat=request.Lat,
            };
            _context.Routes.Add(Route);
            _context.SaveChanges();
            ResultInsertNewRouteDto ResultInsertNewRoute = new ResultInsertNewRouteDto
            {
                RouteId = Route.ID,
            };

            string strMessage = "insert was done correctly";
            return new ResultDto<ResultInsertNewRouteDto>
            {
                Data = ResultInsertNewRoute,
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

            return new ResultDto<ResultInsertNewRouteDto>
            {
                Data = new ResultInsertNewRouteDto(),
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}