using Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHeadCostCenter.Queries.AccountingHeadCostCenter;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Document.AccountinHeadCostCenter;

[Route("api/[controller]")]
[ApiController]
    
public class AccountinHeadCostCenterController : ControllerBase
{
    private readonly IAccountingHeadCostCenterFacad _accountingHeadCostCenterFacad;

    public AccountinHeadCostCenterController(IAccountingHeadCostCenterFacad accountingHeadCostCenterFacad)
    {
        _accountingHeadCostCenterFacad = accountingHeadCostCenterFacad;
    }

    //[HttpPost]
    //[Route("AddNewAccountingHeadCostCenter")]
    //public ActionResult AddNewAccountingHeadCostCenter(NewAccountingHeadCostCenterFrm Request)
    //{
    //    ResultDto<ResultInsertNewAccountingHeadCostCenterService> Result =
    //        _accountingHeadFacad.insertNewAccountingHeadCostCenterService
    //            .InsertNewAccountingHeadCostCenter(Request);
    //    return new JsonResult(Result);
    //}

    //[HttpPost]
    //[Route("GetAllAccountingHeadCostCenter")]
    //public ActionResult GetAllAccountingHeadCostCenter(RequestGetAllAccountingHeadCostCenterDto Request)
    //{
    //    Request.Page = Request.Page == 0 ? 1 : Request.Page;
    //    Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
    //    ResultDto<List<ResultGetAllAccountingHeadCostCenterDto>> Result =
    //        _accountingHeadFacad.getAllAccountingHeadCostCenterService.GetAllAccountingHeadCostCenter(Request);
    //    return new JsonResult(Result);
    //}
    //[HttpPost]
    //[Route("GetAccountingHeadCostCenterWithId")]
    //public ActionResult GetAccountingHeadCostCenterWithId(RequestGetAccountingHeadCostCenterWithIdDto Request)
    //{
    //    ResultDto<ResultGetAccountingHeadCostCenterWithIdDto> Result =
    //        _accountingHeadFacad.getAccountingHeadCostCenterWithIdService.GetAccountingHeadCostCenterWithId(Request);
    //    return new JsonResult(Result);
    //}
    //[HttpPost]
    //[Route("GetAccountingHeadCostCenterUpdate")]
    //public ActionResult GetAccountingHeadCostCenterUpdate(RequestGetAccountingHeadCostCenterForUpdateDto Request)
    //{
    //    ResultDto<ResultGetAccountingHeadCostCenterForUpdateDto> Result =
    //        _accountingHeadFacad.getAccountingHeadCostCenterForUpdateService.GetAccountingHeadCostCenterForUpdate(Request);
    //    return new JsonResult(Result);
    //}
    //[HttpPost]
    //[Route("GetAccountingHeadCostCenterDetails")]
    //public ActionResult GetAccountingHeadCostCenterDetails(RequestGetAccountingHeadCostCenterForDetailsDto Request)
    //{
    //    ResultDto<ResultGetAccountingHeadCostCenterForGroupDetailsDto> Result =
    //        _accountingHeadFacad.getAccountingHeadCostCenterForDetailsService.GetAccountingHeadCostCenterForDetails(Request);
    //    return new JsonResult(Result);
    //}

    [HttpPost]
    [Route("GetAllCostCenterWithAccountingHeadIdForDocumentDetails")]
    public ActionResult GetAllCostCenterWithAccountingHeadIdForDocumentDetails(RequestGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto Request)
    {
        ResultDto<List<ResultGetAllCostCenterWithAccountingHeadIdForDocumentDetailsDto>> Result =
            _accountingHeadCostCenterFacad.getAllCostCenterWithAccountingHeadIdForDocumentDetailsService.GetAllCostCenterWithAccountingHeadIdForDocumentDetails(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllCostCenterGroupSelectedForAccountingHead")]
    public ActionResult GetAllCostCenterGroupSelectedForAccountingHead(RequestGetAllCostCenterGroupSelectedForAccountingHeadDto Request)
    {
        ResultDto<List<ResultGetAllCostCenterGroupSelectedForAccountingHeadDto>> Result =
            _accountingHeadCostCenterFacad.getAllCostCenterGroupSelectedForAccountingHeadService.GetAllCostCenterGroupSelectedForAccountingHead(Request);
        return new JsonResult(Result);
    }

    //[HttpPost]
    //[Route("UpdateAccountingHeadCostCenter")]
    //public ActionResult UpdateAccountingHeadCostCenter(UpdateAccountingHeadCostCenterFrm Request)
    //{
    //    ResultDto Result =
    //        _accountingHeadFacad.updateAccountingHeadCostCenterService.UpdateAccountingHeadCostCenter(Request);
    //    return new JsonResult(Result);
    //}
    //[HttpPost]
    //[Route("DeleteAccountingHeadCostCenter")]
    //public ActionResult DeleteAccountingHeadCostCenter(RequestDeleteAccountingHeadCostCenterDto Request)
    //{
    //    ResultDto Result =
    //        _accountingHeadFacad.deleteAccountingHeadCostCenterService.DeleteAccountingHeadCostCenter(Request);
    //    return new JsonResult(Result);
    //}
}