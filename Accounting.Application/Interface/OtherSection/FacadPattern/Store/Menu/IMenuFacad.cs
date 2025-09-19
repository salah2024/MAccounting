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

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.Menu;

public interface IMenuFacad
{
    IInsertNewMenuService insertNewMenuService { get; }
    IGetAllMenuService getAllMenuService { get; }
    IGetAllMenuPanelService getAllMenuPanelService { get; }
    IGetAllPropertyForComboInMenuService getAllPropertyForComboInMenuService { get; }
    IGetAllSubPropertyForComboInMenuService getAllSubPropertyForComboInMenuService { get; }
    IGetMenuWithIdService getMenuWithIdService { get; }
    IUpdateMenuService updateMenuService { get; }
    IUpdateMenuParentService updateMenuParentService { get; }
    IDeleteMenuService deleteMenuService { get; }
    IGetMenuTypeForInsertMenuService getMenuTypeForInsertMenuService { get; }
    IGetAllMenuForTreeService getAllMenuForTreeService { get; }
    IGetTreeCategoryForInsertMenuService getTreeCategoryForInsertMenuService { get; }
    IGetPMWithCategoryIdForInsertMenuService getPMWithCategoryIdForInsertMenuService { get; }
}