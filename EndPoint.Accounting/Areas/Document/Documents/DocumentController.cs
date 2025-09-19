using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Services.DocumentSection.Documents.Commands.DeleteDocument;
using Accounting.Application.Services.DocumentSection.Documents.Commands.InsertNewDocument;
using Accounting.Application.Services.DocumentSection.Documents.Forms;
using Accounting.Application.Services.DocumentSection.Documents.Queries.GetAllDocument;
using Accounting.Application.Services.DocumentSection.Documents.Queries.GetDocumentWithDocumentId;
using Accounting.Application.Services.DocumentSection.Documents.Queries.GetDocumentWithId;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Document.Documents;

[Route("api/[controller]")]
[ApiController]

public class DocumentController : ControllerBase
{
    private readonly IDocumentFacad _documentFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public DocumentController(IDocumentFacad documentFacad,
        IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _documentFacad = documentFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllDocumentFieldsForFilterSearch")]
    public ActionResult GetAllDocumentFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "DocumentList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("AddNewDocument")]
    public async Task<ActionResult> AddNewDocument()
    {
        ResultDto<ResultAddNewDocumentDto> Result = await _documentFacad.insertNewDocumentService.InsertNewDocument();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateDocument")]
    public ActionResult UpdateDocument(UpdateDocumentFrm reqFrm)
    {
        ResultDto Result = _documentFacad.updateDocumentService.UpdateDocument(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteDocument")]
    public async Task<ActionResult> DeleteDocument(RequestDeleteDocumentDto Request)
    {
        ResultDto Result = await _documentFacad.deleteDocumentService.DeleteDocument(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetDocumentWithId")]
    public ActionResult GetDocumentWithId(RequestDocumentDto Request)
    {
        ResultDto<ResultDocumentDto> Result =
            _documentFacad.getDocumentWithIdService.GetDocumentWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetDocumentWithDocumentId")]
    public ActionResult GetDocumentWithDocumentId(RequestGetDocumentWithDocumentIdDto Request)
    {
        ResultDto<ResultGetDocumentWithDocumentIdDto> Result =
            _documentFacad.getDocumentWithDocumentIdService.GetDocumentWithDocumentId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllDocument")]
    public ActionResult GetAllDocument(RequestGetAllDocumentDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllDocumentDto>> Result =
            _documentFacad.getAllDocumentService.GetAllDocument(Request);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllCurrencyForDocument")]
    public ActionResult GetAllCurrencyForDocument()
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var Result = _documentFacad.getDocumentCurrencyTypeService.GetDocumentCurrencyType(resultGetTokenDto);
        return new JsonResult(Result);
    }
}