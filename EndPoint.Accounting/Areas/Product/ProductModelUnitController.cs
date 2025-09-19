using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelUnit;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]/[action]")]
[ApiController]
public class ProductModelUnitController : ControllerBase
{
    private readonly IProductModelUnitFacade _productModelUnitFacade;

    public ProductModelUnitController(IProductModelUnitFacade productModelUnitFacade)
    {
        _productModelUnitFacade = productModelUnitFacade;
    }

    /// <summary>
    /// گرفتن واحد های یک مدل محصول
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet(nameof(GetUnitsForCircularStep))]
    public IActionResult GetUnitsForCircularStep(Guid id)
    {
        //var result = await _
        return Ok(id);
    }
}
