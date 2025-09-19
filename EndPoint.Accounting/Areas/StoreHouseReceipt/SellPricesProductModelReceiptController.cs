using Accounting.Application.Interface.OtherSection.FacadPattern.ProductModelStoreHouseReceipt.SellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.DeleteSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.InsertNewSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetAllSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetCurrencyTypeForSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetRangesSellPriceForSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetRangesSellPriceForSPPMRWithParentRange;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Queries.GetSellPricesProductModelReceiptWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.StoreHouseReceipt;

[Route("api/[controller]")]
[ApiController]
    
public class SellPricesProductModelReceiptController : ControllerBase
{
    private ISellPricesProductModelReceiptFacad _SellPricesProductModelReceiptFacad;

    public SellPricesProductModelReceiptController(ISellPricesProductModelReceiptFacad SellPricesProductModelReceiptFacad)
    {
        _SellPricesProductModelReceiptFacad = SellPricesProductModelReceiptFacad;
    }

    [HttpPost]
    [Route("InsertNewSellPricesProductModelReceipt")]
    public ActionResult InsertNewSellPricesProductModelReceipt(InsertNewSellPricesProductModelReceiptFrm Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<ResultInsertNewSellPricesProductModelReceiptDto> Result = _SellPricesProductModelReceiptFacad.insertNewSellPricesProductModelReceiptService
            .InsertNewSellPricesProductModelReceipt(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteSellPricesProductModelReceipt")]
    public ActionResult DeleteSellPricesProductModelReceipt(RequestDeleteSellPricesProductModelReceiptDto Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto Result = _SellPricesProductModelReceiptFacad.deleteSellPricesProductModelReceiptService
            .DeleteSellPricesProductModelReceipt(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateSellPricesProductModelReceipt")]
    public ActionResult UpdateSellPricesProductModelReceipt(SellPricesProductModelReceiptFrm Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto Result = _SellPricesProductModelReceiptFacad.updateSellPricesProductModelReceiptService
            .UpdateSellPricesProductModelReceipt(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetRangesSellPriceForSellPricesProductModelReceipt")]
    public ActionResult GetRangesSellPriceForSellPricesProductModelReceipt()
    {
        ResultDto<List<ResultGetRangesSellPriceForSellPricesProductModelReceiptDto>> Result = _SellPricesProductModelReceiptFacad.getRangesSellPriceForSellPricesProductModelReceiptService
            .GetRangesSellPriceForSellPricesProductModelReceipt();
        return new JsonResult(Result);
    }
    [HttpGet]
    [Route("GetCurrencyTypeForSellPricesProductModelReceipt")]
    public ActionResult GetCurrencyTypeForSellPricesProductModelReceipt()
    {
        ResultDto<List<ResultGetCurrencyTypeForSellPricesProductModelReceiptDto>> Result = _SellPricesProductModelReceiptFacad.getCurrencyTypeForSellPricesProductModelReceiptService
            .GetCurrencyTypeForSellPricesProductModelReceipt();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllSellPricesProductModelReceipt")]
    public ActionResult GetAllSellPricesProductModelReceipt(RequestGetAllSellPricesProductModelReceiptDto req)
    {
        ResultDto<List<ResultGetAllSellPricesProductModelReceiptDto>> Result = _SellPricesProductModelReceiptFacad.getAllSellPricesProductModelReceiptService
            .GetAllSellPricesProductModelReceipt(req);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetSellPricesProductModelReceiptWithId")]
    public ActionResult GetSellPricesProductModelReceiptWithId(RequestSellPricesProductModelReceiptWithIdDto req)
    {
        ResultDto<ResultSellPricesProductModelReceiptWithIdDto> Result = _SellPricesProductModelReceiptFacad.getSellPricesProductModelReceiptWithIdService
            .GetSellPricesProductModelReceiptWithId(req);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetRangesSellPriceForSPPMRWithParentRange")]
    public ActionResult GetRangesSellPriceForSPPMRWithParentRange(RangesSellPriceForSPPMRWithParentRangeDto req)
    {
        ResultDto<ResultSellPriceForSPPMRWithParentRangeDto> Result = _SellPricesProductModelReceiptFacad.getRangesSellPriceForSPPMRWithParentRangeService
            .GetRangesSellPriceForSPPMRWithParentRange(req);
        return new JsonResult(Result);
    }

}