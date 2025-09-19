using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Commands.DeleteBaseInfoType;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Forms.InsertNewBaseInfoType;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Forms.UpdateBaseInfoType;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoType;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetAllBaseInfoTypeForCombo;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeForDetails;
using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeWithId;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.BaseInfo.BaseInfoType;

[Route("api/[controller]")]
[ApiController]
    
public class BaseInfoTypeController : ControllerBase
{
    private IBaseInfoTypeFacad _baseInfoTypeFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public BaseInfoTypeController(IBaseInfoTypeFacad baseInfoTypeFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _baseInfoTypeFacad = baseInfoTypeFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllBaseInfoTypeFieldsForFilterSearch")]
    public ActionResult GetAllBaseInfoTypeFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "BaseInfoTypesList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewBaseInfoType")]
    public ActionResult InsertNewBaseInfoType(NewBaseInfoTypeFrm reqFrm)
    {
        var result = _baseInfoTypeFacad.insertNewBaseInfoTypeService.InsertNewBaseInfoType(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateBaseInfoType")]
    public ActionResult UpdateBaseInfoType(UpdateBaseInfoTypeFrm reqFrm)
    {
        var result = _baseInfoTypeFacad.updateBaseInfoTypeService.UpdateBaseInfoType(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteBaseInfoType")]
    public ActionResult DeleteBaseInfoType(RequestDeleteBaseInfoTypeDto request)
    {
        var result = _baseInfoTypeFacad.deleteBaseInfoTypeService.DeleteBaseInfoType(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllBaseInfoType")]
    [Authorize]
    public ActionResult GetAllBaseInfoType(RequestGetAllBaseInfoTypeDto requestGetAllBaseInfoTypeDto)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        requestGetAllBaseInfoTypeDto.Page = requestGetAllBaseInfoTypeDto.Page == 0 ? 1 : requestGetAllBaseInfoTypeDto.Page;
        requestGetAllBaseInfoTypeDto.PageSize = requestGetAllBaseInfoTypeDto.PageSize == 0 ? 10 : requestGetAllBaseInfoTypeDto.PageSize;
        ResultDto<List<ResultGetAllBaseInfoTypeDto>> result = _baseInfoTypeFacad.getAllBaseInfoTypeService.GetAllBaseInfoType(requestGetAllBaseInfoTypeDto, resultGetTokenDto.LanguageId);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetBaseInfoTypeDetails")]
    [Authorize]
    public ActionResult GetBaseInfoTypeDetails(RequestBaseInfoTypeForDetailsDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultBaseInfoTypeForDetailsDto> Result = 
            _baseInfoTypeFacad.getBaseInfoTypeForDetailsService.GetBaseInfoTypeForDetails(Request,resultGetTokenDto.LanguageId);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetBaseInfoTypeWithId")]
    [Authorize]
    public ActionResult GetBaseInfoTypeWithId(RequestBaseInfoTypeDto Request)
    {
        ResultDto<ResultBaseInfoTypeDto> Result =
            _baseInfoTypeFacad.getBaseInfoTypeWithIdService.GetBaseInfoTypeWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetBaseInfoTypeForCombo")]
    [Authorize]
    public ActionResult GetBaseInfoTypeForCombo()
    {
        ResultDto<List<ResultGetAllBaseInfoTypeForComboDto>> Result =
            _baseInfoTypeFacad.getAllBaseInfoTypeForComboService.GetAllBaseInfoTypeForCombo();
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("InsertConstDataSalaryToBaseInfoType")]
    [Authorize]
    public ActionResult InsertConstDataSalaryToBaseInfoType()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto Result =
            _baseInfoTypeFacad.insertDataToBaseInfoTypeService.InsertDataToBaseInfoType();
        return new JsonResult(Result);
    }
}