using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.StoreHouseReceipt.ChequeBookAndPaper;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.DeleteStorehouseReceiptChequePaper;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Commands.InsertStorehouseReceiptChequePaper;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetActiveChequePaperWithChequeBookId;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequeBook;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllChequePaperWithChequeBookId;
using Accounting.Application.Services.StoreHouseReceiptSection.ChequeBookAndPaper.Queries.GetAllStorehouseReceiptChequePaper;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.StoreHouseReceipt;

[Route("api/[controller]")]
[ApiController]

public class ChequeBookAndPaperController : ControllerBase
{
    private IChequeBookAndPaperFacad _chequeBookAndPaperFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public ChequeBookAndPaperController(IChequeBookAndPaperFacad chequeBookAndPaperFacad, IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _chequeBookAndPaperFacad = chequeBookAndPaperFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }

    [HttpPost]
    [Route("GetAllChequeBook")]
    public ActionResult GetAllChequeBook()
    {
        ResultDto<List<ResultGetAllChequeBookDto>> Result = _chequeBookAndPaperFacad.getAllChequeBookService
            .GetAllChequeBook();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllChequePaperWithChequeBookId")]
    public async Task<ActionResult> GetAllChequePaperWithChequeBookId(RequestGetAllChequePaperWithChequeBookIdDto Request)
    {
        ResultDto<List<ResultGetAllChequePaperWithChequeBookIdDto>> Result = await _chequeBookAndPaperFacad.getAllChequePaperWithChequeBookIdService
            .GetAllChequePaperWithChequeBookId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetActiveChequePaperWithChequeBookId")]
    public ActionResult GetActiveChequePaperWithChequeBookId(RequesGetActiveChequePaperWithChequeBookIdDto Request)
    {
        ResultDto<ResultGetActiveChequePaperWithChequeBookIdDto> Result = _chequeBookAndPaperFacad.getActiveChequePaperWithChequeBookIdService
            .GetActiveChequePaperWithChequeBookId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetStorehouseReceiptChequePaperWithId")]
    public ActionResult GetStorehouseReceiptChequePaperWithId(RequesGetActiveChequePaperWithChequeBookIdDto Request)
    {
        ResultDto<ResultGetActiveChequePaperWithChequeBookIdDto> Result = _chequeBookAndPaperFacad.getActiveChequePaperWithChequeBookIdService
            .GetActiveChequePaperWithChequeBookId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("InsertStorehouseReceiptChequePaper")]
    public ActionResult InsertStorehouseReceiptChequePaper(InsertStorehouseReceiptChequePaperFrm Request)
    {
        ResultDto<ResultInsertStorehouseReceiptChequePaperDto> Result = _chequeBookAndPaperFacad.insertStorehouseReceiptChequePaperService
            .InsertStorehouseReceiptChequePaper(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllStorehouseReceiptChequePaper")]
    public ActionResult GetAllStorehouseReceiptChequePaper(RequestGetAllStorehouseReceiptChequePaperDto Request)
    {
        ResultDto<List<ResultGetAllStorehouseReceiptChequePaperDto>> Result = _chequeBookAndPaperFacad.getAllStorehouseReceiptChequePaperService
            .GetAllStorehouseReceiptChequePaper(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateStorehouseReceiptChequePaper")]
    public ActionResult UpdateStorehouseReceiptChequePaper(UpdateStorehouseReceiptChequePaperFrm Request)
    {
        ResultDto Result = _chequeBookAndPaperFacad.updateStorehouseReceiptChequePaperService
            .UpdateStorehouseReceiptChequePaper(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteStorehouseReceiptChequePaper")]
    public async Task<ActionResult> DeleteStorehouseReceiptChequePaper(RequestDeleteStorehouseReceiptChequePaperDto Request)
    {
        ResultDto Result = await _chequeBookAndPaperFacad.deleteStorehouseReceiptChequePaperService
            .DeleteStorehouseReceiptChequePaper(Request);
        return new JsonResult(Result);
    }
}