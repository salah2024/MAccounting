using Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Commands.DeleteBranchBank;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Forms;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetAllBranchBankWithBankId;
using Accounting.Application.Services.BankAndChequeSection.BranchBank.Queries.GetBranchBankWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.ChequeAndBank.BranchBank;

[Route("api/[controller]")]
[ApiController]
    
public class BranchBankController : ControllerBase
{
    private IBranchBankFacad _branchBankFacad;

    public BranchBankController(IBranchBankFacad branchBankFacad)
    {
        _branchBankFacad = branchBankFacad;
    }

    [HttpGet]
    [Route("GetAllBankForInsertBranchBank")]
    public IActionResult GetAllBankForInsertBranchBank()
    {

        var result = _branchBankFacad.getAllBankForInsertBranchBankService.GetAllBankForInsertBranchBank();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("InsertNewBranchBank")]
    public IActionResult InsertNewBranchBank(NewBranchBankFrm request)
    {

        var result = _branchBankFacad.insertNewBranchBankService.InsertNewBranchBank(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateBranchBank")]
    public IActionResult UpdateBranchBank(UpdateBranchBankFrm request)
    {

        var result = _branchBankFacad.updateBranchBankService.UpdateBranchBank(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteBranchBank")]
    public IActionResult DeleteBranchBank(RequestDeleteBranchBankDto request)
    {

        var result = _branchBankFacad.deleteBranchBankService.DeleteBranchBank(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetBranchBankWithId")]
    public IActionResult GetBranchBankWithId(RequestGetBranchBankWithIdDto request)
    {

        var result = _branchBankFacad.getBranchBankWithIdService.GetBranchBankWithId(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllBranchBankWithBankId")]
    public IActionResult GetAllBranchBankWithBankId(RequestGetAllBranchBankWithBankIdDto request)
    {

        var result = _branchBankFacad.getAllBranchBankWithBankIdService.GetAllBranchBankWithBankId(request);
        return new JsonResult(result);
    }
}