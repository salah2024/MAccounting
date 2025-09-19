using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductGuild;
using Accounting.Application.Services.ProductSection.ProductGuild.Commands.InsertProductGuild;
using Accounting.Application.Services.ProductSection.ProductGuild.Forms;
using Accounting.Application.Services.ProductSection.ProductGuild.Queries.GetAllGuildsForInsertProductGuild;
using Accounting.Application.Services.ProductSection.ProductGuild.Queries.GetAllProductGuildForProduct;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Product;

[Route("api/[controller]")]
[ApiController]
    
public class ProductGuildController : ControllerBase
{
    private IProductGuildFacad _ProductGuildFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public ProductGuildController(IProductGuildFacad ProductGuildFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _ProductGuildFacad = ProductGuildFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllGuildsForInsertProductGuild")]
    public ActionResult GetAllGuildsForInsertProductGuild()
    {
        ResultDto<List<ResultAllGuildsForInsertProductGuildDto>> Result =
            _ProductGuildFacad.getAllGuildsForInsertProductGuildService.GetAllGuildsForInsertProductGuild();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("InsertProductGuild")]
    public ActionResult InsertProductGuild(NewProductGuildFrm request)
    {
        ResultDto<ResultInsertNewProductGuildDto> Result =
            _ProductGuildFacad.insertProductGuildService.InsertProductGuild(request);
        return new JsonResult(Result);
    }
    //[HttpPost]
    //[Route("UpdateProductGuild")]
    //public ActionResult UpdateProductGuild(UpdateProductGuildFrm request)
    //{
    //    var Result =
    //        _ProductGuildFacad.updateProductGuildService.UpdateProductGuild(request);
    //    return new JsonResult(Result);
    //}
    [HttpPost]
    [Route("GetAllProductGuildForProduct")]
    public ActionResult GetAllProductGuildForProduct(RequestGetAllProductGuildForProductDto request)
    {
        var Result =
            _ProductGuildFacad.getAllProductGuildForProductService.GetAllProductGuildForProduct(request);
        return new JsonResult(Result);
    }
}