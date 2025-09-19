using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Forms;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetAllBaseInfoTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetBaseInfoTranslateWithId;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Commands.DeleteBaseInfoTranslate;

namespace EndPoint.Accounting.Areas.BaseInfo.BaseInfo;

[Route("api/[controller]")]
[ApiController]
    
public class BaseInfoTranslateController : ControllerBase
{
    private IBaseInfoTranslateFacad _BaseInfoTranslateFacad;

    public BaseInfoTranslateController(IBaseInfoTranslateFacad BaseInfoTranslateFacad)
    {
        _BaseInfoTranslateFacad = BaseInfoTranslateFacad;
    }
    [HttpPost]
    [Route("GetAllBaseInfoTranslate")]
    public ActionResult GetAllBaseInfoTranslate(RequestGetAllBaseInfoTranslateDto request)
    {
        var Result = _BaseInfoTranslateFacad.getAllBaseInfoTranslateService.GetAllBaseInfoTranslate(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertBaseInfoTranslate")]
    public ActionResult InsertBaseInfoTranslate(NewBaseInfoTranslateFrm reqFrm)
    {
        var Result = _BaseInfoTranslateFacad.insertBaseInfoTranslateService.InsertBaseInfoTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateBaseInfoTranslate")]
    public ActionResult UpdateBaseInfoTranslate(UpdateBaseInfoTranslateFrm reqFrm)
    {
        var Result = _BaseInfoTranslateFacad.updateBaseInfoTranslateService.UpdateBaseInfoTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteBaseInfoTranslate")]
    public ActionResult DeleteBaseInfoTranslate(RequestDeleteBaseInfoTranslateDto reqFrm)
    {
        var Result = _BaseInfoTranslateFacad.deleteBaseInfoTranslateService.DeleteBaseInfoTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetBaseInfoTranslateWithId")]
    public ActionResult GetBaseInfoTranslateWithId(RequestGetBaseInfoTranslateWithIdDto request)
    {
        var Result = _BaseInfoTranslateFacad.getBaseInfoTranslateWithIdService.GetBaseInfoTranslateWithId(request);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllLanguageForBaseInfoTranslate")]
    public ActionResult GetAllLanguageForBaseInfoTranslate()
    {
        var Result = _BaseInfoTranslateFacad.getAllLanguageForBaseInfoTranslateService.GetAllLanguageForBaseInfoTranslate();
        return new JsonResult(Result);
    }
}