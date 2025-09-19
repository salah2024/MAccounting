using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Menu;
using Accounting.Application.Services.Store.Menu.Commands.DeleteMenu;
using Accounting.Application.Services.Store.Menu.Forms;
using Accounting.Application.Services.Store.Menu.Queries.GetAllMenu;
using Accounting.Application.Services.Store.Menu.Queries.GetAllMenuForTree;
using Accounting.Application.Services.Store.Menu.Queries.GetAllMenuPanel;
using Accounting.Application.Services.Store.Menu.Queries.GetAllPropertyForComboInMenu;
using Accounting.Application.Services.Store.Menu.Queries.GetAllSubPropertyForComboInMenu;
using Accounting.Application.Services.Store.Menu.Queries.GetMenuTypeForInsertMenu;
using Accounting.Application.Services.Store.Menu.Queries.GetMenuWithId;
using Accounting.Application.Services.Store.Menu.Queries.GetPMWithCategoryIdForInsertMenu;
using Accounting.Application.Services.Store.Menu.Queries.GetTreeCategoryForInsertMenu;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Store;

[Route("api/[controller]")]
[ApiController]
    
public class MenuController : ControllerBase
{
    private IMenuFacad _MenuFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public MenuController(IMenuFacad MenuFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _MenuFacad = MenuFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpPost]
    [Route("InsertNewMenu")]
    public ActionResult InsertNewMenu(InsertNewMenuFrm Request)
    {
        ResultDto result =
            _MenuFacad.insertNewMenuService.InsertNewMenu(Request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetTreeCategoryForInsertMenu")]
    [Authorize]
    public ActionResult GetTreeCategoryForInsertMenu()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetTreeCategoryForInsertMenuDto>> result =
            _MenuFacad.getTreeCategoryForInsertMenuService.GetTreeCategoryForInsertMenu(resultGetTokenDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllMenuForTree")]
    [Authorize]
    public ActionResult GetAllMenuForTree()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetAllMenuForTreeDto>> result =
            _MenuFacad.getAllMenuForTreeService.GetAllMenuForTree(resultGetTokenDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetPMWithCategoryIdForInsertMenu")]
    [Authorize]
    public ActionResult GetPMWithCategoryIdForInsertMenu(RequestGetAllPMWithCategoryIdForInsertMenuDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultPMWithCategoryIdForInsertMenuDto>> result =
            _MenuFacad.getPMWithCategoryIdForInsertMenuService.GetPMWithCategoryIdForInsertMenu(Request,resultGetTokenDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllMenu")]
    public ActionResult GetAllMenu()
    {
        ResultDto<List<ResultGetAllMenuDto>> result =
            _MenuFacad.getAllMenuService.GetAllMenu("");
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllMenuPanel")]
    [Authorize]
    public ActionResult GetAllMenuPanel(RequestGetAllMenuPanelDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetAllMenuPanelDto>> result =
            _MenuFacad.getAllMenuPanelService.GetAllMenu(Request,resultGetTokenDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetMenuTypeForInsertMenu")]
    [Authorize]
    public ActionResult GetMenuTypeForInsertMenu()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultMenuTypeForMenuDto>> result =
            _MenuFacad.getMenuTypeForInsertMenuService.GetMenuTypeForInsertMenu(resultGetTokenDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllPropertyForComboInMenu")]
    public ActionResult GetAllPropertyForComboInMenu()
    {
        ResultDto<List<ResultGetAllPropertyForComboInMenuDto>> result =
            _MenuFacad.getAllPropertyForComboInMenuService.GetAllPropertyForComboInMenu();
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllSubPropertyForComboInMenu")]
    public ActionResult GetAllSubPropertyForComboInMenu(RequestGetAllSubPropertyForComboInMenuDto Request)
    {
        ResultDto<List<ResultGetAllSubPropertyForComboInMenuDto>> result =
            _MenuFacad.getAllSubPropertyForComboInMenuService.GetAllSubPropertyForComboInMenu(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetMenuWithId")]
    public ActionResult GetMenuWithId(RequestMenuDto Request)
    {
        ResultDto<ResultMenuDto> result =
            _MenuFacad.getMenuWithIdService.GetMenuWithId(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateMenu")]
    public ActionResult UpdateMenu(UpdateMenuFrm Request)
    {
        ResultDto result =
            _MenuFacad.updateMenuService.UpdateMenu(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateMenuParent")]
    public ActionResult UpdateMenuParent(UpdateMenuParentFrm Request)
    {
        ResultDto result =
            _MenuFacad.updateMenuParentService.UpdateMenuParent(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteMenu")]
    public ActionResult DeleteMenu(RequestDeleteMenuDto Request)
    {
        ResultDto result =
            _MenuFacad.deleteMenuService.DeleteMenu(Request);
        return new JsonResult(result);
    }
}