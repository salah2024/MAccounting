using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Forms;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetAllBaseInfoTypeTranslate;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Commands.DeleteBaseInfoTypeTranslate;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfoType;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetBaseInfoTypeTranslateWithId;

namespace EndPoint.Accounting.Areas.BaseInfo.BaseInfo;

[Route("api/[controller]")]
[ApiController]
    
public class BaseInfoTypeTranslateController : ControllerBase
{
    private IBaseInfoTypeTranslateFacad _BaseInfoTypeTranslateFacad;

    public BaseInfoTypeTranslateController(IBaseInfoTypeTranslateFacad BaseInfoTypeTranslateFacad)
    {
        _BaseInfoTypeTranslateFacad = BaseInfoTypeTranslateFacad;
    }
    [HttpPost]
    [Route("GetAllBaseInfoTypeTranslate")]
    public ActionResult GetAllBaseInfoTypeTranslate(RequestGetAllBaseInfoTypeTranslateDto request)
    {
        var Result = _BaseInfoTypeTranslateFacad.getAllBaseInfoTypeTranslateService.GetAllBaseInfoTypeTranslate(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertBaseInfoTypeTranslate")]
    public ActionResult InsertBaseInfoTypeTranslate(NewBaseInfoTypeTranslateFrm reqFrm)
    {
        var Result = _BaseInfoTypeTranslateFacad.insertBaseInfoTypeTranslateService.InsertBaseInfoTypeTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateBaseInfoTypeTranslate")]
    public ActionResult UpdateBaseInfoTypeTranslate(UpdateBaseInfoTypeTranslateFrm reqFrm)
    {
        var Result = _BaseInfoTypeTranslateFacad.updateBaseInfoTypeTranslateService.UpdateBaseInfoTypeTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteBaseInfoTypeTranslate")]
    public ActionResult DeleteBaseInfoTypeTranslate(RequestDeleteBaseInfoTypeTranslateDto reqFrm)
    {
        var Result = _BaseInfoTypeTranslateFacad.deleteBaseInfoTypeTranslateService.DeleteBaseInfoTypeTranslate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetBaseInfoTypeTranslateWithId")]
    public ActionResult GetBaseInfoTypeTranslateWithId(RequestGetBaseInfoTypeTranslateWithIdDto request)
    {
        var Result = _BaseInfoTypeTranslateFacad.getBaseInfoTypeTranslateWithIdService.GetBaseInfoTypeTranslateWithId(request);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllLanguageForBaseInfoTypeTranslate")]
    public ActionResult GetAllLanguageForBaseInfoTypeTranslate()
    {
        var Result = _BaseInfoTypeTranslateFacad.getAllLanguageForBaseInfoTypeTranslateService.GetAllLanguageForBaseInfoTypeTranslate();
        return new JsonResult(Result);
    }
}