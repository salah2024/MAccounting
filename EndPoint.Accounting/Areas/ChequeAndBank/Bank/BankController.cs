using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;
using Accounting.Application.Services.BankAndChequeSection.Bank.Commands.DeleteBank;
using Accounting.Application.Services.BankAndChequeSection.Bank.Forms;
using Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetAllBank;
using Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetBankBranchesWithId;
using Accounting.Application.Services.BankAndChequeSection.Bank.Queries.GetBankWithId;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.ChequeAndBank.Bank;

[Route("api/[controller]")]
[ApiController]
    
public class BankController : ControllerBase
{
    private IBankFacad _bankFacad;
    private IFieldsForFilterFacad _fieldsForFilterFacad;

    public BankController(IBankFacad bankFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _bankFacad = bankFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpPost]
    [Route("AddNewBank")]
    public IActionResult AddNewBank(NewBankFrm request)
    {

        var result = _bankFacad.insertNewBankService.InsertNewBank(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllBank")]
    public IActionResult GetAllBank(RequestGetAllBankDto request)
    {
        request.Page = request.Page == 0 ? 1 : request.Page;
        request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;
        var result = _bankFacad.getAllBanksService.GetAllBanks(request);
        return new JsonResult(result);
            
    }

    [HttpPost]
    [Route("UpdateBank")]
    public IActionResult UpdateBank(UpdateBankFrm request)
    {

        var result = _bankFacad.updateBankService.UpdateBank(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteBank")]
    public IActionResult DeleteBank(RequestDeleteBankDto request)
    {

        var result = _bankFacad.deleteBankService.DeleteBank(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetBankWithId")]
    public IActionResult GetBankWithId(RequestGetBankWithIdDto request)
    {

        var result = _bankFacad.getBankWithIdService.GetBankWithId(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetBankBranchesWithId")]
    public IActionResult GetBankBranchesWithId(RequestGetBankBranchesWithIdDto request)
    {
        var result = _bankFacad.getBankBranchesWithIdService.GetBankBranchesWithId(request);
        return new JsonResult(result);
    }

    [HttpGet]
    [Route("GetAllBankFieldsForFilterSearch")]
    public ActionResult GetAllBankFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "BankList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }
}