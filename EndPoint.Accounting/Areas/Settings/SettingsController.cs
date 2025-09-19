using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Setting;
using Accounting.Application.Services.Setting.Forms;
using Accounting.Application.Services.Setting.Queries.GetAllAccountingHeadForQuestionSetting;
using Accounting.Application.Services.Setting.Queries.GetAllQuestionSetting;
using Accounting.Application.Services.Setting.Queries.GetAllSettingValues;
using Accounting.Application.Services.Setting.Queries.GetValueTypeForGetAllQuestionSetting;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Settings;

[Route("api/[controller]")]
[ApiController]
    
public class SettingsController : ControllerBase
{
    private ISettingFacad _SettingFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public SettingsController(ISettingFacad SettingFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _SettingFacad = SettingFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpPost]
    [Route("GetAllQuestionSettingForSetting")]
    public ActionResult GetAllQuestionSettingForSetting()
    {
        ResultDto<List<ResultGetAllQuestionSettingForSettingDto>> Result = _SettingFacad.getAllQuestionSettingForSettingService.GetAllQuestionSettingForSetting();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetValueTypeForGetAllQuestionSetting")]
    public ActionResult GetValueTypeForGetAllQuestionSetting()
    {
        ResultDto<List<ResultValueTypeGetAllQuestionSettingForSettingDto>> Result = _SettingFacad.getValueTypeForGetAllQuestionSettingService.GetValueTypeForGetAllQuestionSetting();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllAccountingHeadForQuestionSetting")]
    public ActionResult GetAllAccountingHeadForQuestionSetting()
    {
        ResultDto<List<ResultGetAllAccountingHeadForQuestionSettingDto>> Result = _SettingFacad.getAllAccountingHeadForQuestionSettingService.GetAllAccountingHeadForQuestionSetting();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllSettingValues")]
    public ActionResult GetAllSettingValues()
    {
        ResultDto<ResultGetAllSettingValuesAndAccountingHeadDefaultForRecieptsDto> Result = _SettingFacad.getAllSettingValuesService.GetAllSettingValues();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewSetting")]
    public ActionResult InsertNewSetting(List<NewSettingFrm> lstReqFrm)
    {
        var result = _SettingFacad.insertNewSettingService.InsertNewSetting(lstReqFrm);
        return new JsonResult(result);
    }

}