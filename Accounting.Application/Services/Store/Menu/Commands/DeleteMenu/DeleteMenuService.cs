using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.Menu.Commands.DeleteMenu;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.Store.Menu.Commands.DeleteMenu;

public class DeleteMenuService: IDeleteMenuService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public DeleteMenuService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto DeleteMenu(RequestDeleteMenuDto request)
    {
        var Menu = _context.Menus.FirstOrDefault(c => c.ID == request.Id);
        if (Menu != null)
        {
            var checkHasChild = _context.Menus.Any(c => c.ParentId == Menu.ID);
            if (!checkHasChild)
            {
                Menu.IsDeleted = true;
                Menu.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "Delete was successful"
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "menu has child deletion is not possible"
                };
            }
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = "No record found"
            };
        }
    }
}