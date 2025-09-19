using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Commands.DeleteBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Forms.InsertNewBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Forms.UpdateBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoForCombo;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfoWithBaseInfoTypeName;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetBaseInfoForDetails;
using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetBaseInfoWithId;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.BaseInfo.BaseInfo;

[Route("api/[controller]")]
[ApiController]

public class BaseInfoController : ControllerBase
{
    private IBaseInfoFacad _BaseInfoFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public BaseInfoController(IBaseInfoFacad BaseInfoFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _BaseInfoFacad = BaseInfoFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllBaseInfoFieldsForFilterSearch")]
    public ActionResult GetAllBaseInfoFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "BaseInfosList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewBaseInfo")]
    public ActionResult InsertNewBaseInfo(NewBaseInfoFrm reqFrm)
    {
        var result = _BaseInfoFacad.insertNewBaseInfoService.InsertNewBaseInfo(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateBaseInfo")]
    public ActionResult UpdateBaseInfo(UpdateBaseInfoFrm reqFrm)
    {
        var result = _BaseInfoFacad.updateBaseInfoService.UpdateBaseInfo(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteBaseInfo")]
    public ActionResult DeleteBaseInfo(RequestDeleteBaseInfoDto request)
    {
        var result = _BaseInfoFacad.deleteBaseInfoService.DeleteBaseInfo(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllBaseInfo")]
    [Authorize]
    public ActionResult GetAllBaseInfo(RequestGetAllBaseInfoDto requestGetAllBaseInfoDto)
    {
        requestGetAllBaseInfoDto.Page = requestGetAllBaseInfoDto.Page == 0 ? 1 : requestGetAllBaseInfoDto.Page;
        requestGetAllBaseInfoDto.PageSize = requestGetAllBaseInfoDto.PageSize == 0 ? 10 : requestGetAllBaseInfoDto.PageSize;
        ResultDto<List<ResultGetAllBaseInfoDto>> result = _BaseInfoFacad.getAllBaseInfoService.GetAllBaseInfo(requestGetAllBaseInfoDto);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetBaseInfoDetails")]
    [Authorize]
    public ActionResult GetBaseInfoDetails(RequestBaseInfoForDetailsDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultBaseInfoForDetailsDto> Result = _BaseInfoFacad.getBaseInfoForDetailsService.GetBaseInfoForDetails(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetBaseInfoWithId")]
    [Authorize]
    public ActionResult GetBaseInfoWithId(RequestBaseInfoDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultBaseInfoDto> Result =
            _BaseInfoFacad.getBaseInfoWithIdService.GetBaseInfoWithId(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetBaseInfoForCombo")]
    [Authorize]
    public ActionResult GetBaseInfoForCombo(RequestGetAllBaseInfoForComboDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetAllBaseInfoForComboDto>> Result =
            _BaseInfoFacad.getAllBaseInfoForComboService.GetAllBaseInfoForCombo(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetBaseInfoWithBaseInfoTypeName")]
    [Authorize]
    public ActionResult GetBaseInfoWithBaseInfoTypeName()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        RequestGetAllBaseInfoWithBaseInfoTypeNameDto Request = new RequestGetAllBaseInfoWithBaseInfoTypeNameDto
        {
            BaseInfoTypeName = "Nature",
        };
        ResultDto<List<ResultGetAllBaseInfoWithBaseInfoTypeNameDto>> Result =
            _BaseInfoFacad.getAllBaseInfoWithBaseInfoTypeNameService.GetAllBaseInfoWithBaseInfoTypeName(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
}