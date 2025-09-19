using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;
using Accounting.Application.Services.UserSection.Visitor.Forms;
using Accounting.Application.Interface.UserSection.Visitor.Commands.ActiveDeActiveVisitor;
using Accounting.Domain.Entities.Identity;

namespace Accounting.Application.Services.VisitorSection.Visitor.Commands.UpdateVisitor;

public class ActiveDeActiveVisitorService: IActiveDeActiveVisitorService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public ActiveDeActiveVisitorService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto ActiveDeActiveVisitor(ActiveDeActiveVisitorFrm request)
    {
        try
        {
            clsUserInfo VisitorInfo = _context.Users.Where(x => x.Id == request.VisitorId).FirstOrDefault();
            if (VisitorInfo != null)
            {
                VisitorInfo.IsActive = !VisitorInfo.IsActive;
                _context.SaveChanges();
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "update was done correctly",
                };
            }
            else
            {
                return new ResultDto
                {
                    IsSuccess = true,
                    Message = "can not find Visitor",
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
            Guid VisitorId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = VisitorId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}