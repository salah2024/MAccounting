using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModel;
using Accounting.Application.Services.Application.ProductSection.ProductModel.Queries.GetProductModels;
using Accounting.Application.Services.IraqSection.ProductSection.ProductModel.Queries.GetIraqProductModels;
using Accounting.Application.Services.IraqSection.ProductSection.ProductModel.Queries.GetProductModelDetails;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Application.Services.OtherSection.FacadPattern.Product.ProductModel;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Iraq.Product.ProductModel;

[Route("api/[controller]/[action]")]
[ApiController]
public class ProductModelIraqController(IProductModelFacad productModelFacad) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultGetProductModelDetailsDto>>> GetProductModelDetails(RequestGetProductModelDetailsDto request)
    {
        var result = await productModelFacad.GetProductModelDetailsService.ExecuteAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// گرفتن محصولات عراق
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<ResultDto<ResultGetIraqProductModelsAndOtherDataForPageDto>>> GetProductModels(RequestGetIraqProductModelsDto request)
    {
        var result = await productModelFacad.GetIraqProductModelsService.ExecuteAsync(request);
        return Ok(result);
    }
}
