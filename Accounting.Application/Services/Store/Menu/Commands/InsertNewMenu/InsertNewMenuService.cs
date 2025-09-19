using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Commands.InsertNewMenu;
using Accounting.Application.Services.Store.Menu.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Store.Menu;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.Store.Menu.Commands.InsertNewMenu;

public class InsertNewMenuService: IInsertNewMenuService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public InsertNewMenuService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto InsertNewMenu(InsertNewMenuFrm request)
    {
        try
        {
            int Order = 0;
            clsMenu MenuList = _context.Menus.Where(x => x.ParentId == request.ParentId).OrderByDescending(x => x.Order).FirstOrDefault();
            if (MenuList == null)
                Order = 1;
            else
                Order = MenuList.Order + 1;

            clsMenu Menu = new clsMenu
            {
                MenuName = request.MenuName,
                ParentId = request.ParentId,
                RelatedTo = request.RelatedTo,
                TypeId = request.TypeId,
                Order=Order,
            };
            _context.Menus.Add(Menu);

            if (request.lstPSPForInsertMenu!=null)
            {
                foreach (var item in request.lstPSPForInsertMenu)
                {
                    clsMenuPropertySubProperty menuPropertySubProperty = new clsMenuPropertySubProperty
                    {
                        MenuId = Menu.ID,
                        PropertySubPropertyId = item.PropertySubPropertyId,
                    };
                    _context.MenuPropertySubPropertys.Add(menuPropertySubProperty);
                }
            }
            _context.SaveChanges();

            return new ResultDto
            {
                IsSuccess = true,
                Message = "insert was done correctly"
            };
        }
        catch (Exception ex)
        {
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
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);

            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}