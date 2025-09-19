using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.BascketFavorite;
using Accounting.Application.Services.Store.BascketFavorite.Commands.DeleteProductModelFromBasket;
using Accounting.Application.Services.Store.BascketFavorite.Commands.UpdateProductModelCountInBasket;
using Accounting.Application.Services.Store.BascketFavorite.Forms;
using Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Application.Services.Store.StorePortal.Queries.GetBascketCountWithUserId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Store;

[Route("api/[controller]")]
[ApiController]
    
public class BascketFavoriteController : ControllerBase
{
    private IBascketFavoriteFacad _BascketFavoriteFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public BascketFavoriteController(IBascketFavoriteFacad BascketFavoriteFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _BascketFavoriteFacad = BascketFavoriteFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpPost]
    [Route("InsertProductModelInBasket")]
    public ActionResult InsertProductModelInBasket(InsertProductModelInBasketFrm Request)
    {
        ResultDto result =
            _BascketFavoriteFacad.storePortalInsertProductModelInBasketService.InsertProductModelInBasket(Request);
        return new JsonResult(result);
    }
    
    [HttpPost]
    [Route("GetProductModelInBascketWithUserId")]
    public ActionResult GetProductModelInBascketWithUserId()
    {
        ResultDto<UserBasketForStoreWithUserIdDto> result =
            _BascketFavoriteFacad.storePortalGetProductModelInBascketWithUserIdService.StorePortalGetProductModelInBascketWithUserId();
        return new JsonResult(result);
    }
    
    [HttpPost]
    [Route("GetBasketCountWithUserId")]
    public ActionResult GetBasketCountWithUserId()
    {
        ResultDto<ResultStorePortalBascketCountWithUserDto> result =
            _BascketFavoriteFacad.getBascketCountWithUserIdService.GetBascketCountWithUserId();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteProductModelFromBasket")]
    public ActionResult DeleteProductModelFromBasket(DeleteProductModelFromBasketDto request)
    {
        ResultDto result =
            _BascketFavoriteFacad.deleteProductModelFromBasketService.DeleteProductModelFromBasket(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteBasketFavorite")]
    public ActionResult DeleteBasketFavorite()
    {
        ResultDto result =
            _BascketFavoriteFacad.deleteBasketFavoriteService.DeleteBasketFavorite();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateProductModelCountInBasket")]
    public ActionResult UpdateProductModelCountInBasket(UpdateProductModelCountInBasketDto Request)
    {
        ResultDto result =
            _BascketFavoriteFacad.updateProductModelCountInBasketService.UpdateProductModelCountInBasket(Request);
        return new JsonResult(result);
    }
}