using Accounting.Application.Interface.OtherSection.FacadPattern.Store.MenuTranslate;
using Accounting.Application.Services.ProductSection.MenuTranslate.Commands.DeleteMenuTranslate;
using Accounting.Application.Services.ProductSection.MenuTranslate.Forms;
using Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetAllMenuTranslate;
using Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetMenuTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class MenuTranslateController : ControllerBase
{
    private IMenuTranslateFacad _MenuTranslateFacad;
    public MenuTranslateController(IMenuTranslateFacad MenuTranslateFacad)
    {
        _MenuTranslateFacad = MenuTranslateFacad;
    }
    [HttpPost]
    [Route("GetAllMenuTranslate")]
    public ActionResult GetAllMenuTranslate(RequestGetAllMenuTranslateDto request)
    {
        var Result = _MenuTranslateFacad.getAllMenuTranslateService.GetAllMenuTranslate(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertMenuTranslate")]
    public ActionResult InsertMenuTranslate(NewMenuTranslateFrm reqFrm)
    {
        var Result = _MenuTranslateFacad.insertMenuTranslateService.InsertMenuTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateMenuTranslate")]
    public ActionResult UpdateMenuTranslate(UpdateMenuTranslateFrm reqFrm)
    {
        var Result = _MenuTranslateFacad.updateMenuTranslateService.UpdateMenuTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteMenuTranslate")]
    public ActionResult DeleteMenuTranslate(RequestDeleteMenuTranslateDto reqFrm)
    {
        var Result = _MenuTranslateFacad.deleteMenuTranslateService.DeleteMenuTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetMenuTranslateWithId")]
    public ActionResult GetMenuTranslateWithId(RequestGetMenuTranslateWithIdDto request)
    {
        var Result = _MenuTranslateFacad.getMenuTranslateWithIdService.GetMenuTranslateWithId(request);
        return new JsonResult(Result);
    }
    [HttpGet]
    [Route("GetAllLanguageForMenuTranslate")]
    public ActionResult GetAllLanguageForMenuTranslate()
    {
        var Result = _MenuTranslateFacad.getAllLanguageForMenuTranslateService.GetAllLanguageForMenuTranslate();
        return new JsonResult(Result);
    }
}