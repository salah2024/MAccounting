using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Property;
using Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.DeleteAllPropertySubPropertyWithPropertyId;
using Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.DeletePropertySubPropertyWithPropertyIdSubPropertyId;
using Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.InsertNewPropertySubProperty;
using Accounting.Application.Services.ProductSection.PropertySubProperty.Queries.GetAllPropertySubProperty;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class PropertySubPropertyController : ControllerBase
{

    private IPropertySubPropertyFacad _PropertySubPropertyFacad;
    public PropertySubPropertyController(IPropertySubPropertyFacad PropertySubPropertyFacad)
    {
        _PropertySubPropertyFacad = PropertySubPropertyFacad;
    }

    [HttpPost]
    [Route("InsertNewProperty")]
    public ActionResult InsertNewPropertySubProperty(NewPropertySubPropertyFrm reqFrm)
    {
        var result = _PropertySubPropertyFacad.insertNewPropertySubPropertyService.InsertNewPropertySubProperty(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeletePropertySubPropertyWithPropertyIdSubPropertyIdService")]
    public ActionResult DeletePropertySubPropertyWithPropertyIdSubPropertyIdService(RequestDeletePropertySubPropertyWithPropertyIdSubPropertyIdDto reqFrm)
    {
        var result = _PropertySubPropertyFacad.deletePropertySubPropertyWithPropertyIdSubPropertyIdService.DeletePropertySubPropertyWithPropertyIdSubPropertyId(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteAllPropertySubPropertyWithPropertyIdService")]
    public ActionResult DeleteAllPropertySubPropertyWithPropertyIdService(RequestDeleteAllPropertySubPropertyWithPropertyIdDto reqFrm)
    {
        var result = _PropertySubPropertyFacad.deleteAllPropertySubPropertyWithPropertyIdService.DeleteAllPropertySubPropertyWithPropertyId(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllPropertySubPropertyService")]
    public ActionResult GetAllPropertySubPropertyService()
    {
        ResultDto<List<ResultGetAllPropertySubPropertyDto>> result = _PropertySubPropertyFacad.getAllPropertySubPropertyService.GetAllPropertySubProperty();
        return new JsonResult(result);
    }
}