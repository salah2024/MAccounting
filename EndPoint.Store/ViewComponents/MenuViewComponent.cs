using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Menu;
using Accounting.Application.Services.Store.Menu.Queries.GetAllMenu;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.ViewComponents;

public class MenuViewComponent : ViewComponent
{
    private readonly IMenuFacad _menuFacad;
    public MenuViewComponent(IMenuFacad menuFacad)
    {
        _menuFacad = menuFacad;
    }

    public IViewComponentResult Invoke(GetAllMenuForStoreInVCDto Request)
    {
        string LangId = Request.LangId;
        ResultDto<List<ResultGetAllMenuDto>> Result = _menuFacad.getAllMenuService.GetAllMenu(LangId);
        if (Result.IsSuccess)
        {
            return View("", Result.Data);
        }
        else
            return View();
    }
}
public class GetAllMenuForStoreInVCDto
{
    public string LangId { get; set; }
}