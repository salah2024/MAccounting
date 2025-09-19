using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Store.Controllers;

public class ProductModelsController : ControllerBase
{
    private readonly IStoreProductModelFacad _storeProductModelFacad;
    public ProductModelsController(IStoreProductModelFacad storeProductModelFacad)
    {
        _storeProductModelFacad = storeProductModelFacad;
    }

    [HttpPost]
    public IActionResult GetAllProductModel([FromBody] RequestStoreGetAllProductModelDto Request)
    {
        ResultDto<List<ProductModelForStoreDto>> Result 
            = _storeProductModelFacad.storeGetAllProductModelService.StoreGetAllProductModel(Request);
        return new JsonResult(Result);
    }

}