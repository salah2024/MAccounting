using Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Services.DocumentSection.AccountingHead.Commands.DeleteAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Commands.InsertNewAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Forms;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadForDetails;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadWithId;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterGroupSelectedForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllCostCenterSelectedForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsForAHSelected;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllSumDocumentDetailsWithDateForAHSelected;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllUserGroupSelectedForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllUserGroupWithSelectedForAccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetGenerateCodeForAccountingHeadInsert;
using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetInfoFromParentForDefaultDataForAccountingHeadInsert;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Document.AccountingHead;

[Route("api/[controller]")]
[ApiController]
    
public class AccountingHeadController : ControllerBase
{
    private readonly IAccountingHeadFacad _accountingHeadFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;

    public AccountingHeadController(IAccountingHeadFacad accountingHeadFacad,
        IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _accountingHeadFacad = accountingHeadFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllAccountingHeadFieldsForFilterSearch")]
    public ActionResult GetAllAccountingHeadFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "AccountingHeadList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllAccountingHead")]
    public ActionResult GetAllAccountingHead(RequestGetAllAccountingHeadDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllAccountingHeadDto>> Result =
            _accountingHeadFacad.getAllAccountingHeadService.GetAllAccountingHead(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAccountingHeadWithId")]
    public ActionResult GetAccountingHeadWithId(RequestAccountingHeadDto Request)
    {
        ResultDto<ResultAccountingHeadDto> Result =
            _accountingHeadFacad.getAccountingHeadWithIdService.GetAccountingHeadWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("AddNewAccountingHead")]
    public ActionResult AddNewAccountingHead(NewAccountingHeadFrm Request)
    {
        ResultDto<ResultAddNewAccountingHeadDto> Result = _accountingHeadFacad.insertNewAccountingHeadService.InsertNewAccountingHead(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateAccountingHead")]
    public ActionResult UpdateAccountingHead(UpdateAccountingHeadFrm Request)
    {
        ResultDto<List<ResultAccountingHeadInDocumentDto>> Result = _accountingHeadFacad.updateAccountingHeadService.UpdateAccountingHead(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateAccountingHeadParent")]
    public ActionResult UpdateAccountingHeadParent(UpdateAccountingHeadParentFrm request)
    {
        ResultDto Result =
            _accountingHeadFacad.updateAccountingHeadParentService.UpdateAccountingHeadParent(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteAccountingHead")]
    public ActionResult DeleteAccountingHead(RequestDeleteAccountingHeadDto Request)
    {
        ResultDto Result = _accountingHeadFacad.deleteAccountingHeadService.DeleteAccountingHead(Request);
        return new JsonResult(Result);
    }

    [HttpGet]
    [Route("GetAllNatureForAccountingHead")]
    public IActionResult GetAllNatureForAccountingHead()
    {
        var result = _accountingHeadFacad.getAllNatureForAccountingHeadService.GetAllNatureForAccountingHead();
        return new JsonResult(result);
    }
    
    [HttpPost]
    [Route("GetAccountingHeadDetails")]
    public ActionResult GetAccountingHeadDetails(RequestAccountingHeadForDetailsDto Request)
    {
        ResultDto<ResultAccountingHeadForDetailsDto> Result = _accountingHeadFacad.getAccountingHeadForDetailsService.GetAccountingHeadForDetails(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetGenerateCodeForAccountingHeadInsert")]
    public ActionResult GetGenerateCodeForAccountingHeadInsert(RequestGetGenericCodeForAccountingHeadInsertDto Request)
    {
        ResultDto<ResultGetGenerateCodeForAccountingHeadDto> Result = _accountingHeadFacad.getGenerateCodeForInsertService.GetGenerateCodeForAccountingHeadInsert(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllCostCenterForAccountingHead")]
    public ActionResult GetAllCostCenterForAccountingHead()
    {
        ResultDto<List<ResultGetAllCostCenterForAccountingHeadDto>> Result =
            _accountingHeadFacad.getAllCostCenterForAccountingHeadService.GetAllCostCenterForAccountingHead();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllCostCenterGroupForAccountingHead")]
    public ActionResult GetAllCostCenterGroupForAccountingHead(RequestGetAllCostCenterGroupForAccountingHeadDto request)
    {
        ResultDto<List<ResultGetAllCostCenterGroupForAccountingHeadDto>> Result =
            _accountingHeadFacad.getAllCostCenterGroupForAccountingHeadService.GetAllCostCenterGroupForAccountingHead(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllUserGroupSelectedForAccountingHead")]
    public ActionResult GetAllUserGroupSelectedForAccountingHead(RequestGetAllUserGroupSelectedForAccountingHeadDto request)
    {
        ResultDto<List<ResultGetAllUserGroupSelectedForAccountingHeadDto>> Result =
            _accountingHeadFacad.getAllUserGroupSelectedForAccountingHeadService.GetAllUserGroupSelectedForAccountingHead(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllUserGroupForAccountingHead")]
    public ActionResult GetAllUserGroupForAccountingHead()
    {
        ResultDto<List<ResultGetAllUserGroupForAccountingHeadDto>> Result =
            _accountingHeadFacad.getAllUserGroupForAccountingHeadService.GetAllUserGroupForAccountingHead();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllCostCenterSelectedForAccountingHead")]
    public ActionResult GetAllCostCenterSelectedForAccountingHead(RequestGetAllCostCenterSelectedForAccountingHeadDto Request)
    {
        ResultDto<List<ResultGetAllCostCenterSelectedForAccountingHeadDto>> Result =
            _accountingHeadFacad.getAllCostCenterSelectedForAccountingHeadService.GetAllCostCenterSelectedForAccountingHead(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllCostCenterGroupSelectedForAccountingHead")]
    public ActionResult GetAllCostCenterGroupSelectedForAccountingHead(RequestGetAllCostCenterGroupSelectedForAccountingHeadDto Request)
    {
        ResultDto<List<ResultGetAllCostCenterGroupSelectedForAccountingHeadDto>> Result =
            _accountingHeadFacad.getAllCostCenterGroupSelectedForAccountingHeadService.GetAllCostCenterGroupSelectedForAccountingHead(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetInfoFromParentForDefaultDataForAccountingHeadInsert")]
    public ActionResult GetInfoFromParentForDefaultDataForAccountingHeadInsert(RequestGetInfoFromParentForDefaultDataForAccountingHeadInsertDto Request)
    {
        ResultDto<ResultGetInfoFromParentForDefaultDataForAccountingHeadInsertDto> Result =
            _accountingHeadFacad.GetInfoFromParentForDefaultDataForAccountingHeadInsertService
                .GetInfoFromParentForDefaultDataForAccountingHeadInsert(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllSumDocumentDetailsForAccountingHeadSelected")]
    public ActionResult GetAllSumDocumentDetailsForAccountingHeadSelected(RequestGetAllSumDocumentDetailsForAHSelectedDto request)
    {
        ResultDto<ResultGetAllSumDocumentDetailsForAHSelectedDto> result = _accountingHeadFacad
            .GetAllSumDocumentDetailsForAHSelectedService.GetAllSumDocumentDetailsForAHSelected(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAllSumDocumentDetailsWithDateForAccountingHeadSelected")]
    public ActionResult GetAllSumDocumentDetailsWithDateForAccountingHeadSelected(RequestGetAllSumDocumentDetailsWithDateForAHSelectedDto request)
    {
        ResultDto<ResultGetAllSumDocumentDetailsWithDateForAHSelectedDto> result =
            _accountingHeadFacad.GetSumDocumentDetailsWithDateForAHSelectedService
                .GetAllSumDocumentDetailsWithDateForAHSelected(request);
        return new JsonResult(result);
    }


    [HttpPost]
    [Route("GetAccountingHeadRequiredDetailedFieldsFromBI")]
    public ActionResult GetAccountingHeadRequiredDetailedFieldsFromBI()
    {
        var result = _accountingHeadFacad
            .GetAccountingHeadRequiredDetailedFieldsFromBIService.GetAccountingHeadRequiredDetailedFieldsFromBI();
        return new JsonResult(result);
    }
}