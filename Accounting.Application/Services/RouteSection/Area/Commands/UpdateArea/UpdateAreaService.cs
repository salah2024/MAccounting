using Accounting.Application.Interface.RouteSection.Area.Commands.UpdateArea;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.RouteSection.Area.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.Area.Commands.UpdateArea;

public class UpdateAreaService : IUpdateAreaService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public UpdateAreaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto UpdateArea(UpdateAreaFrm Request)
    {
        try
        {
            var CurrentArea = _context.Areas.FirstOrDefault(x => x.ID == Request.AreaId);
            if (CurrentArea != null)
            {
                CurrentArea.Name = Request.Name;
                CurrentArea.Lat = Request.Lat;
                CurrentArea.Lang = Request.Lang;
                CurrentArea.UpdateDateTime = DateTime.Now;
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
            string strMessage = "An error occurred while updating";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel=LogLevel.Error,
                ApplicationName= "Error"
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