using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Property;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.ProductSection.SubProperty.Commands.DeleteSubProperty;
using Accounting.Application.Services.ProductSection.SubProperty.Forms.InsertNewSubProperty;
using Accounting.Application.Services.ProductSection.SubProperty.Forms.UpdateSubProperty;
using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetAllSubProperty;
using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetAllSubPropertyForCombo;
using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetSubPropertyForDetails;
using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetSubPropertyWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
   
public class SubPropertyController : ControllerBase
{
    private ISubPropertyFacad _SubPropertyFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public SubPropertyController(ISubPropertyFacad SubPropertyFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _SubPropertyFacad = SubPropertyFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpGet]
    [Route("GetAllSubPropertyFieldsForFilterSearch")]
    public ActionResult GetAllSubPropertyFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "SubPropertyList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllSubProperties")]
    public ActionResult GetAllSubProperties(RequestGetAllSubPropertiesDto requestGetAllPropertyWithSubPropertiesDto)
    {
        requestGetAllPropertyWithSubPropertiesDto.Page = requestGetAllPropertyWithSubPropertiesDto.Page == 0 ? 1 : requestGetAllPropertyWithSubPropertiesDto.Page;
        requestGetAllPropertyWithSubPropertiesDto.PageSize = requestGetAllPropertyWithSubPropertiesDto.PageSize == 0 ? 10 : requestGetAllPropertyWithSubPropertiesDto.PageSize;
        ResultDto<List<ResultGetAllSubPropertiesDto>> result = _SubPropertyFacad.getAllSubPropertyService.GetAllSubProperty(requestGetAllPropertyWithSubPropertiesDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("InsertNewSubProperty")]
    public ActionResult InsertNewSubProperty(NewSubPropertyFrm reqFrm)
    {
        var result = _SubPropertyFacad.insertNewSubPropertyService.InsertNewSubProperty(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateSubProperty")]
    public ActionResult UpdateSubProperty(UpdateSubPropertyFrm reqFrm)
    {
        var result = _SubPropertyFacad.updateSubPropertyService.UpdateSubProperty(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteSubProperty")]
    public ActionResult DeleteSubProperty(RequestDeleteSubPropertyDto reqFrm)
    {
        var result = _SubPropertyFacad.deleteSubPropertyService.DeleteSubProperty(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllSubPropertyForCombo")]
    public ActionResult GetAllSubPropertyForCombo(RequestGetAllSubPropertyForComboDto requestGetAllSubPropertyForComboDto)
    {
        ResultDto<List<ResultGetAllSubPropertyForComboDto>> result = _SubPropertyFacad.getAllSubPropertyForComboService.GetAllSubPropertyForCombo(requestGetAllSubPropertyForComboDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetSubPropertyForDetails")]
    public ActionResult GetSubPropertyForDetails(RequestSubPropertyForDetailsDto Request)
    {
        ResultDto<ResultSubPropertyForDetailsDto> Result = _SubPropertyFacad.getSubPropertyForDetailsService.GetSubPropertyForDetails(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetSubPropertyWithId")]
    public ActionResult GetSubPropertyWithId(RequestSubPropertyWithIdDto Request)
    {
        ResultDto<ResultGetSubPropertyWithIdDto> Result =
            _SubPropertyFacad.getSubPropertyWithIdService.GetSubPropertyWithId(Request);
        return new JsonResult(Result);
    }
}