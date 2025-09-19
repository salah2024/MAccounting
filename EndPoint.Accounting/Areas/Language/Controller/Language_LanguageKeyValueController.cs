using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Commands.NewLanguage_LanguageKeyValue;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Commands.UpdateLanguage_LanguageKeyValue;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualAll;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithId;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithLanguageId;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithLanguageName;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Interface.OtherSection.FacadPattern.Language;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Microsoft.AspNetCore.Authorization;

namespace EndPoint.Accounting.Areas.Language;

[Route("api/[controller]")]
[ApiController]
    
public class Language_LanguageKeyValueController : ControllerBase 
{
    private ILanguage_LanguageKeyValueFacad _language_LanguageKeyValueFacad;
    private IFieldsForFilterFacad _fieldsForFilterFacad;
    public Language_LanguageKeyValueController(ILanguage_LanguageKeyValueFacad language_LanguageKeyValueFacad,
        IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _language_LanguageKeyValueFacad = language_LanguageKeyValueFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllLanguageLanguageKeyValueFieldsForFilterSearch")]
    [AllowAnonymous]
    public ActionResult GetAllLanguageLanguageKeyValueFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "LanguageAndLanguageKeyValueEqualList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewLanguage_LanguageKeyValue")]
    public ActionResult InsertNewLanguage_LanguageKeyValue(RequestNewLanguage_LanguageKeyValueDto request)
    {
        ResultDto<ResultNewLanguage_LanguageKeyValueDto> result =
            _language_LanguageKeyValueFacad.insertNewLanguage_LanguageKeyValueService.InsertNewLanguage_LanguageKeyValue(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetLanguageAndLanguageKeyValueEqualAll")]
    [AllowAnonymous]
    public ActionResult GetLanguageAndLanguageKeyValueEqualAll(RequestGetAllLanguageAndLanguageKeyValueEqualDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllLanguageAndLanguageKeyValueEqualDto>> result = 
            _language_LanguageKeyValueFacad.getLanguageAndLanguageKeyValueEqualAllService.GetLanguageAndLanguageKeyValueEqualAll(Request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetLanguageAndLanguageKeyValueEqualWithLanguageId")]
    public ActionResult GetLanguageAndLanguageKeyValueEqualWithLanguageId(RequestLanguageAndLanguageKeyValueWithLanguageIdDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultLanguageAndLanguageKeyValueEqualWithLanguageIdDto>> result = _language_LanguageKeyValueFacad.getLanguageAndLanguageKeyValueEqualWithLanguageIdService.GetLanguageAndLanguageKeyValueEqualWithLanguageId(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetLanguageAndLanguageKeyValueEqualWithLanguageName")]
    public ActionResult GetLanguageAndLanguageKeyValueEqualWithLanguageName(RequestLanguageAndLanguageKeyValueLanguageNameDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultLanguageAndLanguageKeyValueEqualWithLanguageNameDto>> result = _language_LanguageKeyValueFacad.getLanguageAndLanguageKeyValueEqualWithLanguageNameService.GetLanguageAndLanguageKeyValueEqualWithLanguageName(Request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateLanguage_LanguageKeyValue")]
    public ActionResult UpdateLanguage_LanguageKeyValue(RequestUpdateLanguage_LanguageKeyValueServiceDto request)
    {
        var result = _language_LanguageKeyValueFacad
            .updateLanguage_languageKeyValueService.UpdateLanguage_LanguageKeyValue(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetLanguage_LanguageKeyValueWithId")]
    public ActionResult GetLanguage_LanguageKeyValueWithId(RequestGetLanguageAndLanguageKeyValueEqualWithIdDto request)
    {
        var result = _language_LanguageKeyValueFacad
            .getLanguageAndLanguageKeyValueEqualWithIdService.GetLanguageAndLanguageKeyValueEqualWithId(request);
        return new JsonResult(result);
    }
}