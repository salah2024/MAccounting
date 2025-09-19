using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Menu;
using Accounting.Application.Services.Store.Menu.Queries.GetAllMenu;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class MenuController : ControllerBase
{
    public readonly IMenuFacad _MenuFacad;
    public MenuController(IMenuFacad MenuFacad)
    {
        _MenuFacad = MenuFacad;
    }

    [HttpGet]
    public IActionResult GetAllMenu()
    {
        
        ResultDto<List<ResultGetAllMenuDto>> AllMenu = _MenuFacad.getAllMenuService.GetAllMenu("");
        return new JsonResult(AllMenu);
    }
}