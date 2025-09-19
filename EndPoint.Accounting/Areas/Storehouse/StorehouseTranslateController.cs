using Accounting.Application.Interface.OtherSection.FacadPattern.Storehouse;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Commands.DeleteStorehouseTranslate;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Forms;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetAllStoreHouseTranslate;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetStoreHouseTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Storehouse;

[Route("api/[controller]")]
[ApiController]
    
public class StorehouseTranslateController : ControllerBase
{
    private IStoreHouseTranslateFacad _storeHouseTranslateFacad;

    public StorehouseTranslateController(IStoreHouseTranslateFacad storeHouseTranslateFacad)
    {
        _storeHouseTranslateFacad = storeHouseTranslateFacad;
    }
    [HttpPost]
    [Route("InsertNewStorehouseTranslate")]
    public IActionResult InsertNewStorehouseTranslate(NewStorehouseTranslateFrm reqFrm)
    {
        var result =
            _storeHouseTranslateFacad.insertStorehouseTranslateService.InsertStorehouseTranslate(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateStorehouseTranslate")]
    public IActionResult UpdateStorehouseTranslate(UpdateStorehouseTranslateFrm reqFrm)
    {
        var result =
            _storeHouseTranslateFacad.updateStorehouseTranslateService.UpdateStorehouseTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteStorehouseTranslate")]
    public IActionResult DeleteStorehouseTranslate(RequestDeleteStorehouseTranslateDto reqFrm)
    {
        var result =
            _storeHouseTranslateFacad.deleteStorehouseTranslateService.DeleteStorehouseTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllStorehouseTranslate")]
    public IActionResult GetAllStorehouseTranslate(RequestGetAllStoreHouseTranslateDto reqFrm)
    {
        var result =
            _storeHouseTranslateFacad.getAllStoreHouseTranslateService.GetAllStoreHouseTranslate(reqFrm);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetAllLanguageForStorehouseTranslate")]
    public IActionResult GetAllLanguageForStorehouseTranslate()
    {
        var result = _storeHouseTranslateFacad.getAllLanguageFotStorehouseTranslateService
            .GetAllLanguagesForGuildsTranslate();


        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetStorehouseTranslateWithId")]
    public IActionResult GetStorehouseTranslateWithId(RequestGetStoreHouseTranslateWithIdDto reqFrm)
    {
        var result =
            _storeHouseTranslateFacad.getStoreHouseTranslateWithIdService.GetStoreHouseTranslateWithId(reqFrm);
        return new JsonResult(result);
    }
}