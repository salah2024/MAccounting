using Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;
using Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Commands.DeleteAccountingHeadRoleDate;
using Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Commands.InsertNewAccountingHeadRoleDate;
using Accounting.Application.Services.DocumentSection.AccountingHeadRoleDate.Forms;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Document.AcountingRoleDate;

[Route("api/[controller]")]
[ApiController]
    
public class AccountingHeadRoleDateController : ControllerBase
{
    private readonly IAccountingHeadRole _accountingHeadRole;

    public AccountingHeadRoleDateController(IAccountingHeadRole accountingHeadRole)
    {
        _accountingHeadRole = accountingHeadRole;
    }
    [HttpPost]
    [Route("AddNewAccountingHeadRoleDate")]
    public IActionResult AddNewAccountingHeadRole(NewAccountingHeadRoleDateFrm reqFrm)
    {
        ResultDto<ResultInsertNewAccountingHeadRoleDateDto> Result =
            _accountingHeadRole
                .InsertNewAccountingHeadRoleDateService
                .InsertNewAccountingHeadRoleDate(reqFrm);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateAccountingHeadRoleDate")]
    public IActionResult UpdateAccountingHeadRoleDate(UpdateAccountingHeadRoleDateFrm reqFrm)
    {
        ResultDto Result =
            _accountingHeadRole
                .UpdateAccountingHeadRoleDateService
                .UpdateAccountingHeadRoleDate(reqFrm);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("DeleteAccountingHeadRoleDate")]
    public IActionResult DeleteAccountingHeadRoleDate(RequestDeleteAccountingHeadRoleDateDto request)
    {
        ResultDto Result =
            _accountingHeadRole
                .DeleteAccountingHeadRoleDateService
                .DeleteAccountingHeadRoleDate(request);
        return new JsonResult(Result);
    }
}