using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Interface.OtherSection.FacadPattern.StoreHouseReceipt.StoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAccountingHeadDefaultForStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetStorehouseReceiptPayingType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetGenerateCodeForStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllUsersWithUserGroupForStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCurrencyType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptCarryPriceType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptValueType;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllAccountingHeadForStoreHouseReceipt;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptConfirm.Commands.ConfirmStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetDocTypeForStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetActiveChequePaperWithChequeBookIdForPayingTypeMixed;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllChequeBookForPayingTypeMixed;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseRecieptDocsMedia;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseRecieptDocsMedia;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseRecieptDocsMediaWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptPayingTypeMixedDocsMediaWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Common.Generate.Token;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;
using Accounting.Common.Helpers;

namespace EndPoint.Accounting.Areas.StoreHouseReceipt;

[Route("api/[controller]")]
[ApiController]

public class StoreHouseReceiptController : ControllerBase
{
    private IStoreHouseReceiptFacad _StoreHouseReceiptFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public StoreHouseReceiptController(IStoreHouseReceiptFacad StoreHouseReceiptFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _StoreHouseReceiptFacad = StoreHouseReceiptFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    //[HttpPost]
    //[Route("InsertNewStoreHouseReceipt")]
    //public ActionResult InsertNewStoreHouseReceipt([FromForm] InsertNewStoreHouseReceiptFrm Request)
    //{
    //    ResultDto<ResultInsertNewStoreHouseReceiptDto> Result = _StoreHouseReceiptFacad.insertNewStoreHouseReceiptService
    //        .InsertNewStoreHouseReceipt(Request);
    //    return new JsonResult(Result);
    //}

    [HttpPost]
    [Route("UpdateStoreHouseReceipt")]
    public ActionResult UpdateStoreHouseReceipt(UpdateStoreHouseReceiptFrm Request)
    {
        ResultDto Result = _StoreHouseReceiptFacad.updateStoreHouseReceiptService
            .UpdateStoreHouseReceipt(Request, false);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateStoreHouseReceiptTemp")]
    public ActionResult UpdateStoreHouseReceiptTemp(UpdateStoreHouseReceiptFrm Request)
    {
        ResultDto Result = _StoreHouseReceiptFacad.updateStoreHouseReceiptService
            .UpdateStoreHouseReceipt(Request, true);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteStoreHouseReceipt")]
    public async Task<ActionResult> DeleteStoreHouseReceipt(RequestDeleteStoreHouseReceiptsDto Request)
    {
        ResultDto Result = await _StoreHouseReceiptFacad.deleteStoreHouseReceiptService
            .DeleteStoreHouseReceipt(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAccountingHeadDefaultForStoreHouseReceipt")]
    public ActionResult GetAccountingHeadDefaultForStoreHouseReceipt()
    {
        ResultDto<List<ResultGetAccountingHeadDefaultForStoreHouseReceiptDto>> Result = _StoreHouseReceiptFacad.getAccountingHeadDefaultForStoreHouseReceiptService
            .GetAccountingHeadDefaultForStoreHouseReceipt();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertStoreHouseRecieptDocsMedia")]
    public ActionResult InsertStoreHouseRecieptDocsMedia([FromForm] NewStoreHouseRecieptMediaFrm Request)
    {
        var Result = _StoreHouseReceiptFacad.insertStoreHouseRecieptDocsMediaService
            .InsertStoreHouseRecieptDocsMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteStoreHouseRecieptDocsMedia")]
    public ActionResult DeleteStoreHouseRecieptDocsMedia(RequestDeleteStoreHouseReceiptDocsMediaDto Request)
    {
        var Result = _StoreHouseReceiptFacad.deleteStoreHouseRecieptDocsMediaService
            .DeleteStoreHouseRecieptDocsMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllStoreHouseRecieptDocsMedia")]
    public ActionResult GetAllStoreHouseRecieptDocsMedia(RequestGetAllStoreHouseReceiptDocsMediaDto Request)
    {
        ResultDto<List<ResultGetAllStoreHouseRecieptDocsMediaDto>> Result = _StoreHouseReceiptFacad.getAllStoreHouseRecieptDocsMediaService
            .GetAllStoreHouseRecieptDocsMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllStoreHouseRecieptDocsMediaWithId")]
    public ActionResult GetAllStoreHouseRecieptDocsMediaWithId(RequestStoreHouseReceiptDocsMediaWithIdDto Request)
    {
        ResultDto<ResultStoreHouseReceiptDocsMediaWithIdDto> Result = _StoreHouseReceiptFacad.getStoreHouseRecieptDocsMediaWithIdService
            .GetStoreHouseRecieptDocsMediaWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertStoreHouseRecieptPayingTypeMixedDocsMedia")]
    public ActionResult InsertStoreHouseRecieptPayingTypeMixedDocsMedia([FromForm] NewStoreHouseRecieptPayingTypeMixedDocsMediaFrm Request)
    {
        var Result = _StoreHouseReceiptFacad.insertStoreHouseReceiptPayingTypeMixedDocsMediaService
            .InsertStoreHouseRecieptPayingTypeMixedDocsMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteStoreHouseReceiptPayingTypeMixedDocsMedia")]
    public ActionResult DeleteStoreHouseReceiptPayingTypeMixedDocsMedia(RequestDeleteStoreHouseReceiptPayingTypeMixedDocsMediaDto Request)
    {
        var Result = _StoreHouseReceiptFacad.deleteStoreHouseReceiptPayingTypeMixedDocsMediaService
            .DeleteStoreHouseReceiptPayingTypeMixedDocsMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllStoreHouseReceiptPayingTypeMixedDocsMedia")]
    public ActionResult GetAllStoreHouseReceiptPayingTypeMixedDocsMedia(RequestGetAllStoreHouseReceiptPayingTypeMixedDocsMediaDto Request)
    {
        ResultDto<List<ResultGetAllStoreHouseReceiptPayingTypeMixedDocsMediaDto>> Result = _StoreHouseReceiptFacad.getAllStoreHouseReceiptPayingTypeMixedDocsMediaService
            .GetAllStoreHouseReceiptPayingTypeMixedDocsMedia(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllStoreHouseReceiptPayingTypeMixedDocsMediaWithId")]
    public ActionResult GetAllStoreHouseReceiptPayingTypeMixedDocsMediaWithId(RequestStoreHouseReceiptPayingTypeMixedDocsMediaWithIdDto Request)
    {
        ResultDto<ResultStoreHouseReceiptPayingTypeMixedDocsMediaWithIdDto> Result = _StoreHouseReceiptFacad.getStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService
            .GetStoreHouseReceiptPayingTypeMixedDocsMediaWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetStorehouseReceiptPayingType")]
    public ActionResult GetStorehouseReceiptPayingType()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetStorehouseReceiptPayingTypeDto>> Result = _StoreHouseReceiptFacad.getStorehouseReceiptPayingTypeService
            .GetStorehouseReceiptPayingType(resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetStoreHouseReceiptType")]
    public ActionResult GetStoreHouseReceiptType()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetStorehouseReceiptTypeDto>> Result = _StoreHouseReceiptFacad.getStoreHouseReceiptTypeService
            .GetStoreHouseReceiptType(resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetStoreHouseReceiptCurrencyType")]
    public ActionResult GetStoreHouseReceiptCurrencyType()
    {
        ResultDto<List<ResultGetStorehouseReceiptCurrencyTypeDto>> Result = _StoreHouseReceiptFacad.getStoreHouseReceiptCurrencyTypeService
            .GetStoreHouseReceiptCurrencyType();
        return new JsonResult(Result);
    }


    [HttpPost]
    [Route("GetAllStoreHouseReceipt")]
    public async Task<ActionResult> GetAllStoreHouseReceipt(RequestGetAllStoreHouseReceiptDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllStoreHouseReceiptDto>> Result = await _StoreHouseReceiptFacad.getAllStoreHouseReceiptService
            .GetAllStoreHouseReceipt(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetStoreHouseReceiptCarryPriceType")]
    public ActionResult GetStoreHouseReceiptCarryPriceType()
    {
        ResultDto<List<ResultGetStoreHouseReceiptCarryPriceTypeDto>> Result = _StoreHouseReceiptFacad.getStoreHouseReceiptCarryPriceTypeService
            .GetStoreHouseReceiptCarryPriceType();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetStoreHouseReceiptValueType")]
    public ActionResult GetStoreHouseReceiptValueType()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultDto<List<ResultGetStoreHouseReceiptValueTypeDto>> Result = _StoreHouseReceiptFacad.getStoreHouseReceiptValueTypeService
            .GetStoreHouseReceiptValueType(resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetStoreHouseReceiptWithId")]
    public ActionResult GetStoreHouseReceiptWithId(RequestStoreHouseReceiptWithIdDto Request)
    {
        ResultDto<ResultStoreHouseReceiptWithIdDto> Result = _StoreHouseReceiptFacad.getStoreHouseReceiptWithIdService
            .GetStoreHouseReceiptWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllUsersWithUserGroupForStoreHouseReceipt")]
    public ActionResult GetAllUsersWithUserGroupForStoreHouseReceipt()
    {
        ResultDto<List<ResultGetAllUsersWithUserGroupForStoreHouseReceiptDto>> Result = _StoreHouseReceiptFacad.getAllUsersWithUserGroupForStoreHouseReceiptService
            .GetAllUsersWithUserGroupForStoreHouseReceipt();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllAccountingHeadForStoreHouseReceipt")]
    public ActionResult GetAllAccountingHeadForStoreHouseReceipt()
    {
        ResultDto<List<ResultGetAllAccountingHeadForStoreHouseReceiptDto>> Result = _StoreHouseReceiptFacad.getAllAccountingHeadForStoreHouseReceiptService
            .GetAllAccountingHeadForStoreHouseReceipt();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetGenerateCodeForStoreHouseReceiptInsert")]
    public ActionResult GetGenerateCodeForStoreHouseReceiptInsert()
    {
        ResultDto<ResultGetGenerateCodeForStoreHouseReceiptInsertDto> Result = _StoreHouseReceiptFacad.getGenerateCodeForStoreHouseReceiptInsertService
            .GetGenerateCodeForStoreHouseReceiptInsert();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("ConfirmStoreHouseReceipt")]
    public ActionResult ConfirmStoreHouseReceipt(RequestConfirmStoreHouseReceiptDto Request)
    {
        ResultDto Result = _StoreHouseReceiptFacad.confirmStoreHouseReceiptService
            .ConfirmStoreHouseReceipt(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetDocTypeForStoreHouseReceipt")]
    public ActionResult GetDocTypeForStoreHouseReceipt()
    {
        ResultDto<List<ResultDocTypeForStoreHouseReceiptDto>> Result = _StoreHouseReceiptFacad.getDocTypeForStoreHouseReceiptService
            .GetDocTypeForStoreHouseReceipt();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetActiveChequePaperWithChequeBookIdForPayingTypeMixed")]
    public ActionResult GetActiveChequePaperWithChequeBookIdForPayingTypeMixed(RequesGetActiveChequePaperWithChequeBookIdForPayingTypeMixedDto Request)
    {
        ResultDto<ResultGetActiveChequePaperWithChequeBookIdForPayingTypeMixedDto> Result = _StoreHouseReceiptFacad.getActiveChequePaperWithChequeBookIdForPayingTypeMixedService
            .GetActiveChequePaperWithChequeBookIdForPayingTypeMixed(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllChequeBookForPayingTypeMixed")]
    public ActionResult GetAllChequeBookForPayingTypeMixed()
    {
        ResultDto<List<ResultGetAllChequeBookForPayingTypeMixedDto>> Result = _StoreHouseReceiptFacad.getAllChequeBookForPayingTypeMixedService
            .GetAllChequeBookForPayingTypeMixed();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("InsertNewStoreHouseReceiptTemp")]
    [SemaphoreLock]
    public async Task<ActionResult> InsertNewStoreHouseReceiptTemp()
    {
        ResultDto<ResultInsertNewStoreHouseReceiptTempDto> Result = await _StoreHouseReceiptFacad.insertNewStoreHouseReceiptTempService
            .InsertNewStoreHouseReceiptTemp();
        return new JsonResult(Result);
    }
}