using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Forms;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBankAccount;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetAllBranchBankWithBankIdForComboInBankAccount;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankAccountWithId;
using Accounting.Application.Services.BankAndChequeSection.BankAccount.Queries.GetBankBranchesWithBankId;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.ChequeAndBank.BankAccount;

[Route("api/[controller]")]
[ApiController]
    
public class BankAccountController : ControllerBase
{
    private IBankAccountFacad _bankAccountFacad;
    private IFieldsForFilterFacad _fieldsForFilterFacad;
    public BankAccountController(IBankAccountFacad bankAccountFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _bankAccountFacad = bankAccountFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAccountTypeForInsertBankAccount")]
    public IActionResult GetAccountTypeForInsertBankAccount()
    {

        var result = _bankAccountFacad.getAccountTypeForInsertBankAccountService.GetAccountTypeForInsertBankAccount();
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetBankBranchesWithBankId")]
    public IActionResult GetBankBranchesWithBankId(RequestGetBankBranchesWithBankIdDto request)
    {

        var result = _bankAccountFacad.getBankBranchesWithBankIdService.GetBankBranchesWithBankId(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("InsertNewBankAccount")]
    public IActionResult InsertNewBankAccount(NewBankAccountFrm request)
    {

        var result = _bankAccountFacad.insertNewBankAccountService.InsertNewBankAccount(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateBankAccount")]
    public IActionResult UpdateBankAccount(UpdateBankAccountFrm request)
    {

        var result = _bankAccountFacad.updateBankAccountService.UpdateBankAccount(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllBankAccount")]
    public IActionResult GetAllBankAccount(RequestGetAllBankAccountDto request)
    {
        request.Page = request.Page == 0 ? 1 : request.Page;
        request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;
        var result = _bankAccountFacad.getAllBankAccountService.GetAllBankAccount(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetBankAccountWithId")]
    public IActionResult GetBankAccountWithId(RequestGetBankAccountWithIdDto request)
    {

        var result = _bankAccountFacad.getBankAccountWithIdService.GetBankAccountWithId(request);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetAllBankForComboInBankAccount")]
    public IActionResult GetAllBankForComboInBankAccount()
    {

        var result = _bankAccountFacad.getAllBankForComboInBankAccountService.GetAllBankForComboInBankAccount();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllBranchBankWithBankIdForComboInBankAccount")]
    public IActionResult GetAllBranchBankWithBankIdForComboInBankAccount(RequestGetAllBranchBankWithBankIdForComboInBankAccountDto request)
    {

        var result = _bankAccountFacad.getAllBranchBankWithBankIdForComboInBankAccountService
            .GetAllBranchBankWithBankIdForComboInBankAccount(request);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetAllAccountNumberFieldsForFilterSearch")]
    public ActionResult GetAllAccountNumberFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "AccountNumberList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }


}