using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.StoreHouseReceipt.PropertySubPropertyForPMSHR;
using Accounting.Application.Services.ProductSection.ProductModel.Queries.GetAllPropertySubPropertyForProductModel;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetPropertySubPropertyForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.DeletePropertySubPropertyForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.UpdatePropertySubPropertyForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetAllPMSHRPropertySubProperty;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetPropertySubPropertyForPMSHRWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.StoreHouseReceipt;

[Route("api/[controller]")]
[ApiController]
    
public class PropertySubPropertyForPMSHRController : ControllerBase
{
    private IPropertySubPropertyForPMSHRFacad _PropertySubPropertyForPMSHRFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public PropertySubPropertyForPMSHRController(IPropertySubPropertyForPMSHRFacad PropertySubPropertyForPMSHRFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _PropertySubPropertyForPMSHRFacad = PropertySubPropertyForPMSHRFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpPost]
    [Route("GetPropertySubPropertyForPMSHR")]
    public ActionResult GetPropertySubPropertyForPMSHR(RequestGetAllPropertySubPropertyForPMSHRDto Request)
    {
        ResultDto<List<ResultGetAllPropertySubPropertyForPMSHRDto>> Result = _PropertySubPropertyForPMSHRFacad.getPropertySubPropertyForPMSHRService
            .GetPropertySubPropertyForPMSHR(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllPMSHRPropertySubProperty")]
    public ActionResult GetAllPMSHRPropertySubProperty(RequestGetAllPMSHRPropertySubPropertyDto Request)
    {
        ResultDto<List<ResultGetAllPropertySubPropertyForProductModelDto>> Result = _PropertySubPropertyForPMSHRFacad.getAllPMSHRPropertySubPropertyService
            .GetAllPMSHRPropertySubProperty(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetPropertySubPropertyForPMSHRWithId")]
    public ActionResult GetPropertySubPropertyForPMSHRWithId(RequestPropertySubPropertyForPMSHRWithIdDto Request)
    {
        ResultDto<ResultPropertySubPropertyForPMSHRWithIdDto> Result = _PropertySubPropertyForPMSHRFacad.getPropertySubPropertyForPMSHRWithIdService
            .GetPropertySubPropertyForPMSHRWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("InsertNewPropertySubPropertyForPMSHR")]
    public ActionResult InsertNewPropertySubPropertyForPMSHR(InsertNewPropertySubPropertyForPMSHRFrm Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto Result = _PropertySubPropertyForPMSHRFacad.insertNewPropertySubPropertyForPMSHRService
            .InsertNewPropertySubPropertyForPMSHR(Request,resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdatePropertySubPropertyForPMSHR")]
    public ActionResult UpdatePropertySubPropertyForPMSHR(UpdatePropertySubPropertyForPMSHRFrm Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto Result = _PropertySubPropertyForPMSHRFacad.updatePropertySubPropertyForPMSHRService
            .UpdatePropertySubPropertyForPMSHR(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeletePropertySubPropertyForPMSHR")]
    public ActionResult DeletePropertySubPropertyForPMSHR(RequestDeletePropertySubPropertyForPMSHRDto Request)
    {
        ResultDto Result = _PropertySubPropertyForPMSHRFacad.deletePropertySubPropertyForPMSHRService
            .DeletePropertySubPropertyForPMSHR(Request);
        return new JsonResult(Result);
    }
}