using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Commands.DeleteDocumentDetailsFiles;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Commands.InsertNewDocumentDetailsFiles;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Forms;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Queries.GetAllDocumentDetailsFiles;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Queries.GetDocumentDetailsFilesWithId;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Document.DocumentDetailsFiles;

[Route("api/[controller]")]
[ApiController]
    
public class DocumentDetailsFilesController : ControllerBase
{
    private readonly IDocumentDetailsFilesFacad _documentDetailsFilesFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public DocumentDetailsFilesController(IDocumentDetailsFilesFacad documentDetailsFilesFacad,
        IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _documentDetailsFilesFacad = documentDetailsFilesFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpPost]
    [Route("AddNewDocumentDetailsFiles")]
    public ActionResult AddNewDocumentDetailsFiles([FromForm]NewDocumentDetailsFilesFrm request)
    {
        //var a = Request.Form.Files;
        ResultDto<ResultAddNewDocumentDetailsFilesDto> Result = _documentDetailsFilesFacad.insertNewDocumentDetailsFilesService.InsertNewDocumentDetailsFiles(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllDocumentDetailsFiles")]
    public ActionResult GetAllDocumentDetailsFiles(RequestGetAllDocumentDetailsFilesDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllDocumentDetailsFilesDto>> Result =
            _documentDetailsFilesFacad.getAllDocumentDetailsFilesService.GetAllDocumentDetailsFiles(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetDocumentDetailsFilesWithId")]
    public ActionResult GetDocumentDetailsFilesWithId(RequestDocumentDetailsFilesWithIdDto Request)
    {
        ResultDto<ResultDocumentDetailsFilesWithIdDto> Result =
            _documentDetailsFilesFacad.getDocumentDetailsFilesWithIdService.GetDocumentDetailsFilesWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteDocumentDetailsFiles")]
    public ActionResult DeleteDocumentDetailsFiles(RequestDeleteDocumentDetailsFilesDto Request)
    {
        ResultDto Result =
            _documentDetailsFilesFacad.deleteDocumentDetailsFilesService.DeleteDocumentDetailsFiles(Request);
        return new JsonResult(Result);
    }

    //[HttpPost]
    //[Route("UpdateDocumentDetailsFiles")]
    //public ActionResult UpdateDocumentDetailsFiles([FromForm]UpdateDocumentDetailsFilesFrm Request)
    //{
    //    ResultDto Result =
    //        _documentDetailsFilesFacad.updateDocumentDetailsFilesService.UpdateDocumentDetailsFiles(Request);
    //    return new JsonResult(Result);
    //}
}