using Accounting.Application.Interface.RouteSection.Area.Commands.DeleteArea;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.RouteSection.Area.Commands.DeleteArea;

public class DeleteAreaService : IDeleteAreaService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public DeleteAreaService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeleteArea(RequestDeleteAreaForDetailsDto Request)
    {
        try
        {
            bool blnCheck = _context.Routes.Any(x => x.AreaId == Request.AreaId);
            if (blnCheck)
            {
                string strMessage = "can not delete, this area use in route";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessage,
                };
            }
            var CurrentArea = _context.Areas.FirstOrDefault(x => x.ID == Request.AreaId);
            if (CurrentArea != null)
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