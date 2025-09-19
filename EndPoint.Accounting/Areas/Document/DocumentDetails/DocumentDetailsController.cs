using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Commands.InsertDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Forms;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllAccountingHeadForDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetDocumentDetailsWithId;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetails;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Queries.SearchInAccountingHeadWithCodeForDocumentDetails;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;
using Accounting.Application.Interface.OtherSection.FacadPattern.Document;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Common.Generate.Token;
using Accounting.Application.Services.DocumentSection.Documents.Commands.DeleteDocument;
using Accounting.Application.Services.OtherSection.FacadPattern.Document;
using Accounting.Application.Services.DocumentSection.DocumentDetails.Commands.DeleteDocumentDetails;

namespace EndPoint.Accounting.Areas.Document.DocumentDetails;

[Route("api/[controller]")]
[ApiController]
    
public class DocumentDetailsController : ControllerBase
{
    private readonly IDocumentDetailsFacad _documentDetailsFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public DocumentDetailsController(IDocumentDetailsFacad documentDetailsFacad,
        IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _documentDetailsFacad = documentDetailsFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllDocumentDetailsFieldsForFilterSearch")]
    public ActionResult GetAllDocumentDetailsFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "DocumentDetailsList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetails")]
    public ActionResult GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetails(RequestSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsDto Request)
    {
        ResultDto<ResultSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsDto> Result =
            _documentDetailsFacad.getSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetailsService.GetSumAllDebtorAndCreditorAmountForDocumentFromDocumentDetails(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("AddNewDocumentDetails")]
    public ActionResult AddNewDocumentDetails(NewDocumentDetailsFrm request)
    {
        ResultDto<ResultAddNewDocumentDetailsDto> Result = _documentDetailsFacad.insertNewDocumentDetailsService.InsertNewDocumentDetails(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateDocumentDetails")]
    public ActionResult UpdateDocumentDetails(UpdateDocumentDetailsFrm reqFrm)
    {
        var result = _documentDetailsFacad.updateDocumentDetailsService.UpdateDocumentDetails(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllDocumentDetails")]
    public ActionResult GetAllDocumentDetails(RequestGetAllDocumentDetailsDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllDocumentDetailsDto>> Result =
            _documentDetailsFacad.getAllDocumentDetailsService.GetAllDocumentDetails(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetDocumentDetailsWithId")]
    public ActionResult GetDocumentDetailsWithId(RequestDocumentDetailsDto Request)
    {
        ResultDto<ResultDocumentDetailsDto> Result =
            _documentDetailsFacad.getDocumentDetailsWithIdService.GetDocumentDetailsWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllAccountingHeadForDocumentDetails")]
    public ActionResult GetAllAccountingHeadForDocumentDetails()
    {
        ResultDto<List<ResultGetAllAccountingHeadForDocumentDetailsDto>> Result =
            _documentDetailsFacad.getAllAccountingHeadForDocumentDetailsService.GetAllAccountingHeadForDocumentDetails();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("SearchInAccountingHeadWithCodeForDocumentDetailsService")]
    public ActionResult SearchInAccountingHeadWithCodeForDocumentDetailsService(RequestSearchInAccountingHeadWithCodeForDocumentDetailsDto Request)
    {
        ResultDto<ResultSearchInAccountingHeadWithCodeForDocumentDetailsDto> Result =
            _documentDetailsFacad.searchInAccountingHeadWithCodeForDocumentDetailsService.SearchInAccountingHeadWithCodeForDocumentDetails(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetails")]
    public ActionResult GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetails(RequestGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto Request)
    {
        ResultDto<List<ResultGetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsDto>> Result =
            _documentDetailsFacad.getAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetailsService.GetAllUserGroupSelectedInAccountingHeadUserGroupForDocumentDetails(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteDocumentDetails")]
    public async Task<ActionResult> DeleteDocumentDetails(RequestDeleteDocumentDetailsDto Request)
    {
        ResultDto Result = await _documentDetailsFacad.deleteDocumentDetailsService.DeleteDocumentDetails(Request);
        return new JsonResult(Result);
    }


    [HttpGet]
    [Route("GetAllCurrencyForDocumentDetails")]
    public ActionResult GetAllCurrencyForDocumentDetails()
    {
        //var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        //var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        var Result = _documentDetailsFacad.getDocumentDetailsCurrencyTypeService.GetDocumentDetailsCurrencyType();
        return new JsonResult(Result);
    }
}