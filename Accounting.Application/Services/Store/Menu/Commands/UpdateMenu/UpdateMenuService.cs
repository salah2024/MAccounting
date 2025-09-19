using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Commands.UpdateMenu;
using Accounting.Application.Services.Store.Menu.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.Store.Menu.Commands.UpdateMenu;

public class UpdateMenuService: IUpdateMenuService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UpdateMenuService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateMenu(UpdateMenuFrm reqFrm)
    {
        try
        {
            var result = _context.Menus.FirstOrDefault(c => c.ID == reqFrm.MenuId);
            if (result != null)
            {
                result.MenuName = reqFrm.MenuName;
                result.RelatedTo = reqFrm.RelatedTo;
                result.TypeId=reqFrm.TypeId;
                result.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();

                string strMessage = "Update was successful";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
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

            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}