using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Store;

[Route("api/[controller]")]
[ApiController]
    
public class StoreProductModelController : ControllerBase
{
    private IStoreProductModelFacad _StoreProductModelFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public StoreProductModelController(IStoreProductModelFacad StoreProductModelFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _StoreProductModelFacad = StoreProductModelFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpPost]
    [Route("StoreGetAllProductModel")]
    public ActionResult StoreGetAllProductModel(RequestStoreGetAllProductModelDto Request)
    {
        ResultDto<List<ProductModelForStoreDto>> result =
            _StoreProductModelFacad.storeGetAllProductModelService.StoreGetAllProductModel(Request);
        return new JsonResult(result);
    }

}