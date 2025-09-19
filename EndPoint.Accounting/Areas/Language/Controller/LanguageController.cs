using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.LanguageSection.Language.Commands.DeleteLanguage;
using Accounting.Application.Services.LanguageSection.Language.Commands.InsertNewLanguage;
using Accounting.Application.Services.LanguageSection.Language.Forms;
using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguage;
using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageForCombo;
using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageForDetails;
using Accounting.Application.Services.LanguageSection.Language.Queries.GetLanguageWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Interface.OtherSection.FacadPattern.Language;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Microsoft.AspNetCore.Authorization;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
    
public class LanguageController : ControllerBase
{
    private ILanguageFacad _languageFacad;
    private IFieldsForFilterFacad _fieldsForFilterFacad;
    public LanguageController(ILanguageFacad languageFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _languageFacad = languageFacad;
        _fieldsForFilterFacad= fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllLanguageFieldsForFilterSearch")]
    [AllowAnonymous]
    public ActionResult GetAllLanguageFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "LanguagesList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("AddNewLanguage")]
    public ActionResult AddNewLanguage(RequestLanguageDto request)
    {
        ResultDto<ResultLanguageDto> result = _languageFacad.insertNewLanguageService.InsertNewLanguage(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllLanguage")]
        
    public ActionResult GetAllLanguage(RequestGetAllLanguageDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllLanguageDto>> result = _languageFacad.getAllLanguageService.GetAllLanguage(Request);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetAllLanguageForCombo")]
    [AllowAnonymous]
    public ActionResult GetAllLanguageForCombo()
    {
        ResultDto<List<ResultGetAllLanguageForComboDto>> result = _languageFacad.getAllLanguageForComboService.GetAllLanguageForCombo();
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetLanguageWithLanguageId")]
    public ActionResult GetLanguageWithLanguageId(RequestGetLanguageWithIdDto request)
    {
        ResultDto<ResultGetLanguageWithIdDto> result = _languageFacad.getLanguageWithLanguageIdService.GetLanguageWithLanguageId(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllLanguageForDetails")]
    public ActionResult GetAllLanguageForDetails(RequestGetAllLanguageForDetailsDto request)
    {
        ResultDto<List<ResultGetAllLanguageForDetailsDto>> result = _languageFacad.getAllLanguageForDetailsService.GetAllLanguageForDetails(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteLanguage")]
    public ActionResult DeleteLanguage(RequestDeleteLanguageDto request)
    {
        ResultDto result = _languageFacad.deleteLanguageService.DeleteLanguage(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateLanguage")]
    public ActionResult UpdateLanguage(UpdateLanguageFrm request)
    {
        ResultDto result = _languageFacad.updateLanguageService.UpdateLanguage(request);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("getAllLanguageWithKeyValue")]
    [AllowAnonymous]
    public ActionResult getAllLanguageWithKeyValue()
    {
        ResultDto<Dictionary<string, object>> result = _languageFacad.getAllLanguageWithTranslateService.GetAllLanguageWithTranslate();
        return new JsonResult(result);
    }
}