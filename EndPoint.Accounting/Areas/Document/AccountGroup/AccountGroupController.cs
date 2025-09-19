using Accounting.Application.Interface.OtherSection.FacadPattern.AccountingHead;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.DocumentSection.AccountGroup.Commands.DeleteAccountGroup;
using Accounting.Application.Services.DocumentSection.AccountGroup.Forms;
using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupForDetails;
using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupWithId;
using Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAllAccountGroup;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Securities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Document.AccountGroup;

[Route("api/[controller]")]
[ApiController]
    
public class AccountGroupController : ControllerBase
{
    private IAccountGroupFacad _accountGroupFacad;
    private IFieldsForFilterFacad _fieldsForFilterFacad;
    private IUserFacad _userFacad;

    public AccountGroupController(IAccountGroupFacad accountGroupFacad, IFieldsForFilterFacad fieldsForFilterFacad, IUserFacad userFacad)
    {
        _accountGroupFacad = accountGroupFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
        _userFacad = userFacad;
    }
    //[HttpGet]
    //[Route("GetAllAccountGroupFieldsForFilterSearch")]
    //public ActionResult GetAllAccountGroupFieldsForFilterSearch()
    //{
    //    RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
    //    {
    //        ObjectName = "AccountGroupsList"
    //    };
    //    ResultDto<Dictionary<string, object>> Result =
    //        _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
    //    return new JsonResult(Result);
    //}
    /*[HttpGet]
    [Route("AccountGroupLogin")]
    [AllowAnonymous]
    public string AccountGroupLogin()
    {
        //var zz = HashEncode.HashPassword("");
        UserLoginFrm userLoginFrm = new UserLoginFrm();
        userLoginFrm.UserName = "kardani";
        userLoginFrm.Password = "kardani**2403";

        var result = _userFacad.loginUserService.CheckUserLogin(userLoginFrm);
        return result.Data.Token;
    }*/
    [HttpPost]
    [Route("GetAllAccountGroup")]
        
    public IActionResult GetAllAccountGroup(RequestGetAllAccountGroupDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        var result = _accountGroupFacad.getAllAccountGroupService.GetAllAccountGroup(Request);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetAllNatureForAccountGroup")]
    public IActionResult GetAllNatureForAccountGroup()
    {
        var result = _accountGroupFacad.GetAllNatureAccountGroupService.GetAllNatureAccountGroup();
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetGenerateCodeForAccountGroupInsert")]
    public IActionResult GetGenerateCodeForAccountGroupInsert()
    {
        var result = _accountGroupFacad.getGenerateCodeForAccountGroupInsert.GetGenerateCodeForAccountGroupInsert();
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAccountGroupWithId")]
    public IActionResult GetAccountGroupWithId(RequestAccountGroupWithIdDto request)
    {
        var result = _accountGroupFacad.getAccountGroupWithIdService.GetAccountGroupWithId(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetAccountGroupForDetails")]
    public IActionResult GetAccountGroupForDetails(RequestAccountGroupForDetailsDto request)
    {
        var result = _accountGroupFacad.getAccountGroupForDetailsService.GetAccountGroupForDetails(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("AddNewAccountGroup")]
    public IActionResult AddNewAccountGroup(NewAccountGroupFrm request)
    {
        var result = _accountGroupFacad.insertNewAccountGroupService.InsertNewAccountGroup(request);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteAccountGroup")]
    public IActionResult DeleteAccountGroup(RequestDeleteAccountGroupDto request)
    {
        var result = _accountGroupFacad.deleteAccountGroupService.DeleteAccountGroup(request);
        return new JsonResult(result);
    }
    //[HttpPost]
    //[Route("GetAccountGroupForUpdate")]
    //public IActionResult GetAccountGroupForUpdate(RequestAccountGroupForUpdateDto request)
    //{
    //    var result = _accountGroupFacad.getAccountGroupForUpdateService.GetAccountGroupForUpdate(request);
    //    return new JsonResult(result);
    //}
    [HttpPost]
    [Route("UpdateAccountGroup")]
    public IActionResult UpdateAccountGroup(UpdateAccountGroupFrm request)
    {
        var result = _accountGroupFacad.updateAccountGroupService.UpdateAccountGroup(request);
        return new JsonResult(result);
    }

    //[HttpPost]
    //[Route("GetGenerateCodeForInsert")]
    //public ActionResult GetGenerateCodeForInsert()
    //{
    //    var Result = _accountGroupFacad.getGenerateCodeForInsert.GetGenerateCodeForInsert();
    //    return new JsonResult(Result);
    //}
}