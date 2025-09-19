using Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Forms;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBankAccountForComboInChequeBook;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllBranchBankForComboInChequeBook;
using Accounting.Application.Services.BankAndChequeSection.ChequeBook.Queries.GetAllChequeBookWithBankAccountId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.ChequeAndBank.ChequeBook;

[Route("api/[controller]")]
[ApiController]
    
public class ChequeBookController : ControllerBase
{
    private IChequeBookFacad _chequeBookFacad;

    public ChequeBookController(IChequeBookFacad chequeBookFacad)
    {
        _chequeBookFacad = chequeBookFacad;
    }

    [HttpGet]
    [Route("GetChequeTypeForInsertChequeBook")]
    public IActionResult GetChequeTypeForInsertChequeBook()
    {

        var result = _chequeBookFacad.GetChequeTypeForInsertChequeBookService.GetChequeTypeForInsertChequeBook();
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("InsertNewChequeBook")]
    public IActionResult InsertNewChequeBook(NewChequeBookFrm request)
    {

        var result = _chequeBookFacad.InsertNewChequeBookService.InsertNewChequeBook(request);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetAllBankForComboInChequeBook")]
    public IActionResult GetAllBankForComboInChequeBook()
    {

        var result = _chequeBookFacad.getAllBankForComboInChequeBookService.GetAllBankForComboInChequeBook();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllBranchBankForComboInChequeBook")]
    public IActionResult GetAllBranchBankForComboInChequeBook(RequestGetAllBranchBankForComboInChequeBookDto request)
    {

        var result = _chequeBookFacad.getAllBranchBankForComboInChequeBookService
            .GetAllBranchBankForComboInChequeBook(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllBankAccountForComboInChequeBook")]
    public IActionResult GetAllBankAccountForComboInChequeBook(RequestGetAllBankAccountForComboInChequeBookDto request)
    {

        var result =
            _chequeBookFacad.getAllAccountForComboInChequeBookService
                .GetAllBankAccountForComboInChequeBook(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllChequeBookWithBankAccountId")]
    public IActionResult GetAllChequeBookWithBankAccountId(RequestGetAllChequeBookWithBankAccountIdDto request)
    {
        request.Page = request.Page == 0 ? 1 : request.Page;
        request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;
        var result =
            _chequeBookFacad.getAllChequeBookWithBankAccountIdService.GetAllChequeBookWithBankAccountId(request);
        return new JsonResult(result);
    }
}