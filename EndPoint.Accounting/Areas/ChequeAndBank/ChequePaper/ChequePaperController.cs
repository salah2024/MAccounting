using Accounting.Application.Interface.OtherSection.FacadPattern.ChequeAndBank;
using Accounting.Application.Services.BankAndChequeSection.ChequePaper.Forms;
using Accounting.Application.Services.BankAndChequeSection.ChequePaper.Queries.GetAllChequePaperWithChequeBookId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.ChequeAndBank.ChequePaper;

[Route("api/[controller]")]
[ApiController]
  
public class ChequePaperController : ControllerBase
{
    private readonly IChequePaperFacad _chequePaperFacad;

    public ChequePaperController(IChequePaperFacad chequePaperFacad)
    {
        _chequePaperFacad = chequePaperFacad;
    }
    [HttpPost]
    [Route("GetAllChequePaperWithChequeBookId")]
    public ActionResult GetAllChequePaperWithChequeBookId(RequestGetAllChequePaperWithChequeBookIdDtto request)
    {
        request.Page = request.Page == 0 ? 1 : request.Page;
        request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;
        var result = _chequePaperFacad.getAllChequePaperWithChequeBookIdService.GetAllChequePaperWithChequeBookId(request);
        return new JsonResult(result);

    }


    [HttpPost]
    [Route("UpdateChequePaper")]
    public ActionResult UpdateChequePaper(UpdateChequePaperFrm request)
    {

        var result = _chequePaperFacad.updateChequePaperService.UpdateChequePaper(request);
        return new JsonResult(result);

    }
    [HttpGet]
    [Route("GetAllStatusChequeForUpdateChequePaper")]
    public ActionResult GetAllStatusChequeForUpdateChequePaper()
    {

        var result = _chequePaperFacad.getAllStatusChequeForUpdateChequePaperService
            .GetAllStatusChequeForUpdateChequePaper();
        return new JsonResult(result);

    }
}