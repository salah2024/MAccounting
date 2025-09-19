using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Commands.DeleteLanguageKeyValue;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Commands.InsertNewLanguageKeyValue;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Forms;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValue;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueForDetails;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Interface.OtherSection.FacadPattern.Language;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Microsoft.AspNetCore.Authorization;

namespace EndPoint.Accounting.Areas.Language;

[Route("api/[controller]")]
[ApiController]
   
public class LanguageKeyValueController : ControllerBase
{
    private ILanguageKeyValueFacad _languageKeyValueFacad;
    private IFieldsForFilterFacad _fieldsForFilterFacad;
    public LanguageKeyValueController(ILanguageKeyValueFacad languageKeyValueFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _languageKeyValueFacad = languageKeyValueFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllLanguageKeyValueFieldsForFilterSearch")]
    [AllowAnonymous]
    public ActionResult GetAllLanguageKeyValueFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "LanguageKeyValuesList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("AddNewLanguageKeyValue")]
    public ActionResult AddNewLanguageKeyValue(RequestLanguageKeyValueDto request)
    {
        ResultDto<ResultLanguageKeyValueDto> result = _languageKeyValueFacad.insertNewLanguageKeyValueService.InsertNewLanguageKeyValue(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllLanguageKeyValue")]
    public ActionResult GetAllLanguageKeyValue(RequestGetAllLanguageKeyValueDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultAllLanguageKeyValueDto>> result = _languageKeyValueFacad.getAllLanguageKeyValueService.GetAllLanguageKeyValue(Request);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetLanguageKeyValueForDetails")]
    public ActionResult GetLanguageKeyValueForDetails(RequestLanguageKeyValueForDetailsDto request)
    {
        ResultDto<ResultLanguageKeyValueForDetailsDto> result = _languageKeyValueFacad.getLanguageKeyValueForDetailsService.GetLanguageKeyValueForDetails(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetLanguageKeyValueWithId")]
    public ActionResult GetLanguageKeyValueWithId(RequestLanguageKeyValueWithIdDto request)
    {
        ResultDto<ResultLanguageKeyValueWithIdDto> result = _languageKeyValueFacad.getLanguageKeyValueWithIdService.GetLanguageKeyValueWithId(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteLanguageKeyValue")]
    public ActionResult DeleteLanguageKeyValue(RequestDeleteLanguageKeyValueDto request)
    {
        ResultDto result = _languageKeyValueFacad.deleteLanguageKeyValueService.DeleteLanguageKeyValue(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateLanguageKeyValue")]
    public ActionResult UpdateLanguageKeyValue(UpdateLanguageKeyValueFrm Request)
    {
        ResultDto result = _languageKeyValueFacad.updateLanguageKeyValueService.UpdateLanguageKeyValue(Request);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetAllLanguageKeyValueForCombo")]
    public ActionResult GetAllLanguageKeyValueForCombo()
    {
        var result = _languageKeyValueFacad.getAllLanguageKeyValueForComboService.GetAllLanguageKeyValueForCombo();
        return new JsonResult(result);
    }
}