using Accounting.Application.Interface.OtherSection.FacadPattern.SellFactor;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankAccountWithId;
using Accounting.Application.Services.SellFactorSection.SellFactor.Commands.DeleteSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Forms;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllAccountingHeadForSellFactorWithFilter;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllCustomerPlaceInfoWithUserInfoId;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllSellFactor;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorCarryPriceType;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithDetails;
using Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetSellFactorWithId;
using Accounting.Application.Services.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactorTemp;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptWithDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.SellFactor;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SellFactorController : Controller
{
    private ISellFactorFacad _sellFactorFacad;

    public SellFactorController(ISellFactorFacad sellFactorFacad)
    {
        _sellFactorFacad = sellFactorFacad;
    }
    [HttpGet]
    [Route("GetGenerateCodeForSellFactorInsert")]
    public ActionResult GetGenerateCodeForSellFactorInsert()
    {
        var Result = _sellFactorFacad.getGenerateCodeForSellFactorInsertService
            .GetGenerateCodeForSellFactorInsert();
        return new JsonResult(Result);
    }
    [HttpGet]
    [Route("GetAllCurrencyForSellFactorInsert")]

    public ActionResult GetAllCurrencyForSellFactorInsert()
    {
        var Result = _sellFactorFacad.GetAllCurrencyForInsertNewSellFactor.GetAllCurrencyForInsertNewSellFactor();
        return new JsonResult(Result);
    }


    [HttpGet]
    [Route("GetAllPayingTypeMixedForInsertSellFactor")]

    public ActionResult GetAllPayingTypeMixedForInsertSellFactor()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var Result = _sellFactorFacad.GetAllPayingTypeMixedForInsertSellFactor
            .GetAllPayingTypeMixedForInsertSellFactor(resultGetTokenDto.LanguageId);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllVisitorForSellFactorInsert")]
    public ActionResult GetAllVisitorForSellFactorInsert()
    {
        var Result = _sellFactorFacad.GetAllVisitorForSellFactorInsertService.GetAllVisitorForSellFactorInsert();
        return new JsonResult(Result);
    }
    [HttpGet]
    [Route("GetAlluserForRequesterAndReciverForInsertNewSellFactor")]
    public ActionResult GetAlluserForRequesterAndReciverForInsertNewSellFactor()
    {
        var Result = _sellFactorFacad.GetGetAlluserForRequesterAndReciverForInsertNewSellFactor
            .GetAlluserForRequesterAndReciverForInsertNewSellFactor();
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllCustomerForSellFactorInsert")]
    public ActionResult GetAllCustomerForSellFactorInsert()
    {
        var Result =
            _sellFactorFacad.GetGetAllCustomerForSellFactorInsertService.GetAllCustomerForSellFactorInsert();
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllOffTypeForSellFactorInsert")]

    public ActionResult GetAllOffTypeForSellFactorInsert()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var Result =
            _sellFactorFacad.AllOffTypeForSellFactorInsertService.GetAllOffTypeForSellFactorInsert(resultGetTokenDto);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllPayingTypeForSellFactorInsert")]

    public ActionResult GetAllPayingTypeForSellFactorInsert()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var Result = _sellFactorFacad.GetAllPayingTypeForSellFactorInsertService.GetAllPayingTypeForSellFactorInsert(resultGetTokenDto);
        return new JsonResult(Result);
    }
    //[HttpPost]
    //[Route("GetAllProductModelForSelFactor")]
    //public ActionResult GetAllProductModelForSelFactor(RequestGetAllProductModelForSelFactorDto request)
    //{
    // var Result = _sellFactorFacad.GetAllProductModelForSelFactorService.GetAllProductModelForSelFactor(request);
    // return new JsonResult(Result);
    //}

    [HttpPost]
    [Route("GetSellFactorCarryPriceType")]
    public ActionResult GetSellFactorCarryPriceType()
    {
        ResultDto<List<ResultGetSellFactorCarryPriceTypeDto>> Result = _sellFactorFacad.getSellFactorCarryPriceTypeService
            .GetSellFactorCarryPriceType();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllSellFactor")]
    public ActionResult GetAllSellFactor(RequestGetAllSellFactorDto request)
    {
        var Result = _sellFactorFacad.getAllSellFactorService.GetAllSellFactor(request);
        return new JsonResult(Result);
    }
    //[HttpPost]
    //[Route("InsertNewSellFactor")]
    //public ActionResult InsertNewSellFactor(InsertNewSellFactorFrm request)
    //{
    //    var Result = _sellFactorFacad.insertNewSellFactorService.InsertNewSellFactor(request);
    //    return new JsonResult(Result);
    //}
    [HttpPost]
    [Route("GetAllUsersWithUserGroupForSellFactor")]
    public ActionResult GetAllUsersWithUserGroupForSellFactor()
    {
        var Result = _sellFactorFacad.getAllUsersWithUserGroupForSellFactorService.GetAllUsersWithUserGroupForSellFactor();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllUserRequesterWithUserGroupForSellFactor")]
    public ActionResult GetAllUserRequesterWithUserGroupForSellFactor()
    {
        var Result = _sellFactorFacad.getAllUserRequesterWithUserGroupForSellFactorService.GetAllUserRequesterWithUserGroupForSellFactor();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetSellFactorType")]

    public ActionResult GetSellFactorType()
    {
        var Result = _sellFactorFacad.getSellFactorTypeService.GetSellFactorType();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllAccountingHeadForSellFactor")]
    public ActionResult GetAllAccountingHeadForSellFactor()
    {
        var Result = _sellFactorFacad.getAllAccountingHeadForSellFactorService
            .GetAllAccountingHeadForSellFactor();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllAccountingHeadForSellFactorWithFilter")]
    public ActionResult GetAllAccountingHeadForSellFactorWithFilter(RequestGetAllAccountingHeadForSellFactorWithFilterDto request)
    {
        var Result = _sellFactorFacad.getAllAccountingHeadForSellFactorWithFilterService
            .GetAllAccountingHeadForSellFactorWithFilter(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAccountingHeadDefaultForSellFactor")]
    public ActionResult GetAccountingHeadDefaultForSellFactor()
    {
        var Result = _sellFactorFacad.getAccountingHeadDefaultForSellFactorService
            .GetAccountingHeadDefaultForSellFactor();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetBanksForSellFactorCheques")]
    public async Task<ActionResult> GetBanksForSellFactorCheques()
    {
        var Result = await _sellFactorFacad.getBanksForSellFactorChequesService.GetBanksForSellFactorCheques();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteSellFactor")]
    public async Task<ActionResult> DeleteSellFactor(RequestDeleteSellFactorDto request)
    {
        var Result = await _sellFactorFacad.deleteSellFactorService.DeleteSellFactor(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateSellFactor")]
    [SemaphoreLock]
    public async Task<ActionResult> UpdateSellFactor(UpdateSellFactorFrm request)
    {
        var result = await _sellFactorFacad.updateSellFactorService.ExecuteAsync(request, false);
        return Ok(result);
    }

    [HttpPost]
    [Route("UpdateSellFactorTemp")]
    [SemaphoreLock]
    public async Task<ActionResult> UpdateSellFactorTemp(UpdateSellFactorFrm request)
    {
        var result = await _sellFactorFacad.updateSellFactorService.ExecuteAsync(request, true);
        return Ok(result);
    }

    [HttpPost]
    [Route("GetSellFactorWithId")]
    public ActionResult GetSellFactorWithId(RequestGetSellFactorWithIdDto request)
    {
        var Result = _sellFactorFacad.getSellFactorWithIdService.GetSellFactorWithId(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("InsertNewSellFactorTemp")]
    public async Task<ActionResult> InsertNewSellFactorTemp()
    {
        var Result = await _sellFactorFacad.insertNewSellFactorTempService.InsertNewSellFactorTemp();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetSellFactorWithDetails")]
    public ActionResult GetSellFactorWithDetails(RequestGetSellFactorWithDetailsDto Request)
    {
        var Result = _sellFactorFacad.getSellFactorWithDetailsService.GetSellFactorWithDetails(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllCustomerPlaceInfoWithUserInfoId")]
    public ActionResult GetAllCustomerPlaceInfoWithUserInfoId(RequestGetAllCustomerPlaceInfoWithUserInfoIdDto Request)
    {
        var Result = _sellFactorFacad.getAllCustomerPlaceInfoWithUserInfoIdService.GetAllCustomerPlaceInfoWithUserInfoId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("ConfirmSellFactorTemp")]
    public async Task<ActionResult> ConfirmSellFactorTemp(RequestConfirmSellFactorTempDto Request)
    {
        var Result = await _sellFactorFacad.confirmSellFactorTempService.ConfirmSellFactorTemp(Request);
        return new JsonResult(Result);
    }
}