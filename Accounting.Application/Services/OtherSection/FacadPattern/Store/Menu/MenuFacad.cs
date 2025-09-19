using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Menu;
using Accounting.Application.Interface.Store.Menu.Commands.DeleteMenu;
using Accounting.Application.Interface.Store.Menu.Commands.InsertNewMenu;
using Accounting.Application.Interface.Store.Menu.Commands.UpdateMenu;
using Accounting.Application.Interface.Store.Menu.Commands.UpdateMenuParent;
using Accounting.Application.Interface.Store.Menu.Queries.GetAllMenu;
using Accounting.Application.Interface.Store.Menu.Queries.GetAllMenuForTree;
using Accounting.Application.Interface.Store.Menu.Queries.GetAllMenuPanel;
using Accounting.Application.Interface.Store.Menu.Queries.GetAllPropertyForComboInMenu;
using Accounting.Application.Interface.Store.Menu.Queries.GetAllSubPropertyForComboInMenu;
using Accounting.Application.Interface.Store.Menu.Queries.GetMenuTypeForInsertMenu;
using Accounting.Application.Interface.Store.Menu.Queries.GetMenuWithId;
using Accounting.Application.Interface.Store.Menu.Queries.GetPMWithCategoryIdForInsertMenu;
using Accounting.Application.Interface.Store.Menu.Queries.GetTreeCategoryForInsertMenu;
using Accounting.Application.Services.Store.Menu.Commands.DeleteMenu;
using Accounting.Application.Services.Store.Menu.Commands.InsertNewMenu;
using Accounting.Application.Services.Store.Menu.Commands.UpdateMenu;
using Accounting.Application.Services.Store.Menu.Commands.UpdateMenuParent;
using Accounting.Application.Services.Store.Menu.Queries.GetAllMenu;
using Accounting.Application.Services.Store.Menu.Queries.GetAllMenuForTree;
using Accounting.Application.Services.Store.Menu.Queries.GetAllMenuPanel;
using Accounting.Application.Services.Store.Menu.Queries.GetAllPropertyForComboInMenu;
using Accounting.Application.Services.Store.Menu.Queries.GetAllSubPropertyForComboInMenu;
using Accounting.Application.Services.Store.Menu.Queries.GetMenuTypeForInsertMenu;
using Accounting.Application.Services.Store.Menu.Queries.GetMenuWithId;
using Accounting.Application.Services.Store.Menu.Queries.GetPMWithCategoryIdForInsertMenu;
using Accounting.Application.Services.Store.Menu.Queries.GetTreeCategoryForInsertMenu;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.Menu;

public class MenuFacad:IMenuFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public MenuFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService; 
    }

    private IInsertNewMenuService _insertNewMenuService;
    public IInsertNewMenuService insertNewMenuService
    {
        get
        {
            return _insertNewMenuService = _insertNewMenuService ?? new InsertNewMenuService(_context, _appLogService);
        }
    }
    private IGetAllMenuService _getAllMenuService;
    public IGetAllMenuService getAllMenuService
    {
        get
        {
            return _getAllMenuService = _getAllMenuService ?? new GetAllMenuService(_context, _appLogService);
        }
    }

    private IGetAllMenuPanelService _getAllMenuPanelService;
    public IGetAllMenuPanelService getAllMenuPanelService
    {
        get
        {
            return _getAllMenuPanelService = _getAllMenuPanelService ?? new GetAllMenuPanelService(_context);
        }
    }

    private IGetAllPropertyForComboInMenuService _getAllPropertyForComboInMenuService;
    public IGetAllPropertyForComboInMenuService getAllPropertyForComboInMenuService
    {
        get
        {
            return _getAllPropertyForComboInMenuService = _getAllPropertyForComboInMenuService ?? new GetAllPropertyForComboInMenuService(_context, _appLogService);
        }
    }
    private IGetAllSubPropertyForComboInMenuService _getAllSubPropertyForComboInMenuService;
    public IGetAllSubPropertyForComboInMenuService getAllSubPropertyForComboInMenuService
    {
        get
        {
            return _getAllSubPropertyForComboInMenuService = _getAllSubPropertyForComboInMenuService ?? new GetAllSubPropertyForComboInMenuService(_context, _appLogService);
        }
    }
    private IGetMenuWithIdService _getMenuWithIdService;
    public IGetMenuWithIdService getMenuWithIdService
    {
        get
        {
            return _getMenuWithIdService = _getMenuWithIdService ?? new GetMenuWithIdService(_context, _appLogService);
        }
    }
    private IUpdateMenuService _updateMenuService;
    public IUpdateMenuService updateMenuService
    {
        get
        {
            return _updateMenuService = _updateMenuService ?? new UpdateMenuService(_context, _appLogService);
        }
    } 
        
    private IUpdateMenuParentService _updateMenuParentService;
    public IUpdateMenuParentService updateMenuParentService
    {
        get
        {
            return _updateMenuParentService = _updateMenuParentService ?? new UpdateMenuParentService(_context, _appLogService);
        }
    }
    private IDeleteMenuService _deleteMenuService;
    public IDeleteMenuService deleteMenuService
    {
        get
        {
            return _deleteMenuService = _deleteMenuService ?? new DeleteMenuService(_context, _appLogService);
        }
    }
        
    private IGetMenuTypeForInsertMenuService _getMenuTypeForInsertMenuService;
    public IGetMenuTypeForInsertMenuService getMenuTypeForInsertMenuService
    {
        get
        {
            return _getMenuTypeForInsertMenuService = _getMenuTypeForInsertMenuService ?? new GetMenuTypeForInsertMenuService(_context);
        }
    }
    private IGetAllMenuForTreeService _getAllMenuForTreeService;
    public IGetAllMenuForTreeService getAllMenuForTreeService
    {
        get
        {
            return _getAllMenuForTreeService = _getAllMenuForTreeService ?? new GetAllMenuForTreeService(_context);
        }
    }
    private IGetTreeCategoryForInsertMenuService _getTreeCategoryForInsertMenuService;
    public IGetTreeCategoryForInsertMenuService getTreeCategoryForInsertMenuService
    {
        get
        {
            return _getTreeCategoryForInsertMenuService = _getTreeCategoryForInsertMenuService ?? new GetTreeCategoryForInsertMenuService(_context);
        }
    }
    private IGetPMWithCategoryIdForInsertMenuService _getPMWithCategoryIdForInsertMenuService;
    public IGetPMWithCategoryIdForInsertMenuService getPMWithCategoryIdForInsertMenuService
    {
        get
        {
            return _getPMWithCategoryIdForInsertMenuService = _getPMWithCategoryIdForInsertMenuService ?? new GetPMWithCategoryIdForInsertMenuService(_context);
        }
    }
}