using Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Commands.DeleteAccountingHeadRole;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Commands.InsertNewAccountingHeadRole;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Forms;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleForDetails;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleForUpdate;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAccountingHeadRoleWithId;
using Accounting.Application.Services.DocumentSection.AccountingHeadRole.Queries.GetAllAccountingHeadRole;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Document.AcountingRole;

[Route("api/[controller]")]
[ApiController]
    
public class AcountingHeadRoleController : ControllerBase
{
    private readonly IAccountingHeadRole _accountingHeadRole;

    public AcountingHeadRoleController(IAccountingHeadRole accountingHeadRole)
    {
        _accountingHeadRole = accountingHeadRole;
    }

    [HttpPost]
    [Route("AddNewAccountingHeadRole")]
    public IActionResult AddNewAccountingHeadRole(NewAccountingHeadRoleFrm reqFrm)
    {
        ResultDto<ResultInsertNewAccountingHeadRoleDto> Result =
            _accountingHeadRole
                .InsertNewAccountingHeadRoleService
                .InsertNewAccountingHeadRole(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateAccountingHeadRole")]
    public IActionResult UpdateAccountingHeadRole(UpdateAccountingHeadRoleFrm reqFrm)
    {
        ResultDto  Result =
            _accountingHeadRole
                .UpdateAccountingHeadRoleService
                .UpdateAccountingHeadRole(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteAccountingHeadRole")]
    public IActionResult DeleteAccountingHeadRole(RequestDeleteAccountingHeadRoleDto request)
    {
        ResultDto Result =
            _accountingHeadRole
                .DeleteAccountingHeadRoleService
                .DeleteAccountingHeadRole(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllAccountingHeadRole")]
    public ActionResult GetAllAccountingHeadRole(RequestGetAllAccountingHeadRoleDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllAccountingHeadRoleDto>> Result =
            _accountingHeadRole.GetAllAccountingHeadRoleService.GetAllAccountingHeadRole(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAccountingHeadRoleWithId")]
    public ActionResult GetAccountingHeadRoleWithId(RequestGetAccountingHeadRoleWithIdDto Request)
    {
        ResultDto<ResultGetAccountingHeadRoleWithIdDto> Result =
            _accountingHeadRole.GetAccountingHeadRoleWithIdService.GetAccountingHeadRoleWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAccountingHeadRoleUpdate")]
    public ActionResult GetAccountingHeadRoleUpdate(RequestGetAccountingHeadRoleForUpdateDto Request)
    {
        ResultDto<ResultGetAccountingHeadRoleForUpdateDto> Result =
            _accountingHeadRole.GetAccountingHeadRoleForUpdateService.GetAccountingHeadRoleForUpdate(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAccountingHeadRoleDetails")]
    public ActionResult GetAccountingHeadRoleDetails(RequestGetAccountingHeadRoleForDetailsDto Request)
    {
        ResultDto<ResultGetAccountingHeadRoleForDetailsDto> Result =
            _accountingHeadRole.GetAccountingHeadRoleForDetailsService.GetAccountingHeadRoleForDetails(Request);
        return new JsonResult(Result);
    }

       
}