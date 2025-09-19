using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Forms;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Forms;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactorReturn.Queries.GetAllPMInsertedInSellFactorReturn;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.SellFactor;

[Route("api/[controller]")]
[ApiController]
public class ProductModelSellFactorReturnController(IProductModelSellFactorReturnFacad productModelSellFactorReturn) : Controller
{
    private IProductModelSellFactorReturnFacad _productModelSellFactorReturn= productModelSellFactorReturn;

    [HttpPost]
    [Route("GetAllPMInsertedInSFForSellFactorReturn")]
    public async Task<ActionResult> GetAllPMInsertedInSFForSellFactorReturnAsync(GetAllPMInsertedInSFForSellFactorReturnFrm request)
    {
        var Result = await _productModelSellFactorReturn.getAllPMInsertedInSFForSellFactorReturnService
            .GetAllPMInsertedInSFForSellFactorReturn(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllPMInsertedInSellFactorReturn")]
    public async Task<ActionResult> GetAllPMInsertedInSellFactorReturn(RequestGetAllPMInsertedInSellFactorReturnDto request)
    {
        var Result = await _productModelSellFactorReturn.getAllPMInsertedInSellFactorReturnService
            .GetAllPMInsertedInSellFactorReturn(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewProductModelSellFactorReturn")]
    public async Task<ActionResult> InsertNewProductModelSellFactorReturn(InsertNewProductModelSellFactorReturnFrm request)
    {
        var Result = await _productModelSellFactorReturn.insertProductModelSellFactorReturnService.InsertNewProductModelSellFactorReturn(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateProductModelSellFactorReturn")]
    public async Task<ActionResult> UpdateProductModelSellFactorReturn(UpdateProductModelSellFactorReturnFrm request)
    {
        var Result = await _productModelSellFactorReturn.updateProductModelSellFactorService.UpdateProductModelSellFactorReturn(request);
        return new JsonResult(Result);
    }
}
