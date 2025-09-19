using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Services.DocumentSection.Reports.AllBooks.Queries.GetAllBooksWithAccountingheadId;
using Accounting.Application.Services.DocumentSection.Reports.DailyBooks.Queries.GetDailyBooks;
using Accounting.Application.Services.DocumentSection.Reports.Persons.Queries.GetAllPersonsAccount;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Document.DocumentReports;

[Route("api/[controller]")]
[ApiController]
public class DocumentReportsController : ControllerBase
{
    private readonly IReportsFacad _reportsFacad;
    public DocumentReportsController(IReportsFacad reportsFacad)
    {
        _reportsFacad = reportsFacad;
    }

    [HttpPost]
    [Route("GetAllBooksWithAccountingheadId")]
    public ActionResult GetAllBooksWithAccountingheadId(RequestGetAllBooksWithAccountingheadIdDto Request)
    {
        var Result = _reportsFacad.getAllBooksWithAccountingheadIdService.GetAllBooksWithAccountingheadId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAccountingHeadForComboInReportsAllBook")]
    public ActionResult GetAccountingHeadForComboInReportsAllBook()
    {
        var Result = _reportsFacad.getAccountingHeadForComboInReportsAllBookService.GetAccountingHeadForComboInReportsAllBook();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetDailyBooks")]
    public ActionResult GetDailyBooks(RequestGetDailyBooksDto Request)
    {
        var Result = _reportsFacad.dailyBooksService.GetDailyBooks(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllPersonsAccount")]
    public ActionResult GetAllPersonsAccount(RequestGetAllPersonsAccountDto Request)
    {
        var Result = _reportsFacad.getAllPersonsAccountService.GetAllPersonsAccount(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllUsersWithUserGroupForAllPersonsAccount")]
    public ActionResult GetAllUsersWithUserGroupForAllPersonsAccount()
    {
        var Result = _reportsFacad.getAllUsersWithUserGroupForAllPersonsAccountService.GetAllUsersWithUserGroupForAllPersonsAccount();
        return new JsonResult(Result);
    }
}


