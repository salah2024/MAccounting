using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Property;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.ProductSection.Property.Commands.DeleteProperty;
using Accounting.Application.Services.ProductSection.Property.Forms.InsertNewProperty;
using Accounting.Application.Services.ProductSection.Property.Forms.UpdateProperty;
using Accounting.Application.Services.ProductSection.Property.Queries.GetAllProperty;
using Accounting.Application.Services.ProductSection.Property.Queries.GetAllPropertyWithSubProperties;
using Accounting.Application.Services.ProductSection.Property.Queries.GetAllSubPropertyForAutoCompleteInProperty;
using Accounting.Application.Services.ProductSection.Property.Queries.GetAllSubPropertyForProperty;
using Accounting.Application.Services.ProductSection.Property.Queries.GetPropertyForDetails;
using Accounting.Application.Services.ProductSection.Property.Queries.GetPropertyWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class PropertyController : ControllerBase
{
    private IPropertyFacad _PropertyFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public PropertyController(IPropertyFacad PropertyFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _PropertyFacad = PropertyFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllPropertyFieldsForFilterSearch")]
    public ActionResult GetAllPropertyFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "PropertyList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewProperty")]
    public ActionResult InsertNewProperty(NewPropertyFrm reqFrm)
    {
        var result = _PropertyFacad.insertNewPropertyService.InsertNewProperty(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("UpdateProperty")]
    public ActionResult UpdateProperty(UpdatePropertyFrm reqFrm)
    {
        var result = _PropertyFacad.updatePropertyService.UpdateProperty(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteProperty")]
    public ActionResult DeleteProperty(RequestDeletePropertyDto reqFrm)
    {
        var result = _PropertyFacad.deletePropertyService.DeleteProperty(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllPropertyWithSubProperties")]
    public ActionResult GetAllPropertyWithSubProperties(RequestGetAllPropertyWithSubPropertiesDto requestGetAllPropertyWithSubPropertiesDto)
    {
        requestGetAllPropertyWithSubPropertiesDto.Page = requestGetAllPropertyWithSubPropertiesDto.Page == 0 ? 1 : requestGetAllPropertyWithSubPropertiesDto.Page;
        requestGetAllPropertyWithSubPropertiesDto.PageSize = requestGetAllPropertyWithSubPropertiesDto.PageSize == 0 ? 10 : requestGetAllPropertyWithSubPropertiesDto.PageSize;
        ResultDto<List<ResultGetAllPropertyWithSubPropertiesDto>> result = _PropertyFacad.getAllPropertyWithSubPropertiesService.GetAllPropertyWithSubProperties(requestGetAllPropertyWithSubPropertiesDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllPropertyForCombo")]
    public ActionResult GetAllPropertyForCombo(RequestGetAllPropertyForComboDto requestGetAllPropertyForComboDto)
    {
        ResultDto<List<ResultGetAllPropertyForComboDto>> result = _PropertyFacad.getAllPropertyForComboService.GetAllPropertyForCombo(requestGetAllPropertyForComboDto);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetPropertyForDetails")]
    public ActionResult GetPropertyForDetails(RequestPropertyForDetailsDto Request)
    {
        ResultDto<ResultPropertyForDetailsDto> Result = _PropertyFacad.getPropertyForDetailsService.GetPropertyForDetails(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetPropertyWithId")]
    public ActionResult GetPropertyWithId(RequestPropertyWithIdDto Request)
    {
        ResultDto<ResultGetPropertyWithIdDto> Result =
            _PropertyFacad.getPropertyWithIdService.GetPropertyWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllSubPropertyForAutoCompleteInProperty")]
    public ActionResult GetAllSubPropertyForAutoCompleteInProperty(RequestGetAllSubPropertyForAutoCompleteInPropertyDto Request)
    {
        ResultDto<List<ResultGetAllSubPropertyForAutoCompleteInPropertyDto>> Result =
            _PropertyFacad.getAllSubPropertyForAutoCompleteInPropertyService.GetAllSubPropertyForAutoCompleteInProperty(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllSubPropertyForProperty")]
    public ActionResult GetAllSubPropertyForProperty()
    {
        ResultDto<List<ResultGetAllSubPropertyForPropertyDto>> Result =
            _PropertyFacad.getAllSubPropertyForPropertyService.GetAllSubPropertyForProperty();
        return new JsonResult(Result);
    }
}