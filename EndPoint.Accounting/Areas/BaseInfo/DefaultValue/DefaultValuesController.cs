using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Commands.DeleteDefaultValue;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Forms;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetAllDefaultValues;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetDefaultValueForDetails;
using Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetDefaultValueWithId;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.BaseInfo.DefaultValue;

[Route("api/[controller]")]
[ApiController]
    
public class DefaultValuesController : ControllerBase
{
    private IDefaultValueFacad _defaultValueFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public DefaultValuesController(IDefaultValueFacad defaultValueFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _defaultValueFacad = defaultValueFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllDefaultValueFieldsForFilterSearch")]
    public ActionResult GetAllDefaultValueFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "DefaultValuesList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewDefaultValue")]
    public ActionResult InsertNewDefaultValue(NewDefaultValueFrm reqFrm)
    {
        var result = _defaultValueFacad.insertNewDefaultValueService.InsertNewDefaultValue(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateDefaultValue")]
    public ActionResult UpdateDefaultValue(UpdateDefaultValueFrm reqFrm)
    {
        var result = _defaultValueFacad.updateDefaultValueService.UpdateDefaultValue(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteDefaultValue")]
    public ActionResult DeleteDefaultValue(RequestDeleteDefaultValueDto request)
    {
        var result = _defaultValueFacad.deleteDefaultValueService.DeleteDefaultValue(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllDefaultValue")]
    public ActionResult GetAllDefaultValue(RequestGetAllDefaultValueDto requestGetAllDefaultValueDto)
    {
        requestGetAllDefaultValueDto.Page = requestGetAllDefaultValueDto.Page == 0 ? 1 : requestGetAllDefaultValueDto.Page;
        requestGetAllDefaultValueDto.PageSize = requestGetAllDefaultValueDto.PageSize == 0 ? 10 : requestGetAllDefaultValueDto.PageSize;
        ResultDto<List<ResultGetAllDefaultValueDto>> result = _defaultValueFacad.getAllDefaultValuesService.GetAllDefaultValue(requestGetAllDefaultValueDto);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetDefaultValueDetails")]
    public ActionResult GetDefaultValueDetails(RequestDefaultValueForDetailsDto Request)
    {
        ResultDto<ResultDefaultValueForDetailsDto> Result = _defaultValueFacad.getDefaultValueForDetailsService.GetDefaultValueForDetails(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetDefaultValueWithId")]
    public ActionResult GetDefaultValueWithId(RequestDefaultValueDto Request)
    {
        ResultDto<ResultDefaultValueDto> Result =
            _defaultValueFacad.getDefaultValueWithIdService.GetDefaultValueWithId(Request);
        return new JsonResult(Result);
    }

}