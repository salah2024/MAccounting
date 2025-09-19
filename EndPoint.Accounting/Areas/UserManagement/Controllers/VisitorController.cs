using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.UserSection.Visitor.Commands.ChangeStatusLoginApp;
using Accounting.Application.Services.UserSection.Visitor.Commands.DeleteMultipleVisitorByAdmin;
using Accounting.Application.Services.UserSection.Visitor.Commands.DeleteVisitor;
using Accounting.Application.Services.UserSection.Visitor.Commands.DeleteVisitorMedia;
using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitor;
using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorGuilds;
using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorInGroup;
using Accounting.Application.Services.UserSection.Visitor.Commands.InsertVisitorMedia;
using Accounting.Application.Services.UserSection.Visitor.Forms;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllGuildsForVisitor;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllLanguageForVisitorInsert;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllRegisterCustomer;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllUserGroupForVisitor;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorForCombo;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorMedia;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetCountryForVisitorInsert;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetRegisterByVisitor;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetSocialNumberTypeForUpdateVisitor;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorGroups;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorGuilds;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorMediaWithId;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorsInDictionary;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorThumb;
using Accounting.Application.Services.UserSection.Visitor.Queries.GetVisitorWithId;
using Accounting.Application.Services.VisitorSection.Visitor.Queries.GetAllVisitors;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;
[ApiController]
[Route("api/[controller]")]


public class VisitorController : ControllerBase
{
    private readonly IVisitorFacad _visitorFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;
    public VisitorController(IVisitorFacad visitorFacad,
        IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _visitorFacad = visitorFacad;
        _fieldsForFilterFacad = fieldsForFilterFacad;
    }
    [HttpGet]
    [Route("GetAllVisitorsFieldsForFilterSearch")]
    public ActionResult GetAllVisitorsFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "VisitorsList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllVisitors")]
    public ActionResult GetAllVisitors(RequestGetAllVisitorsDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultAllVisitorsDto>> Result =
            _visitorFacad.getAllVisitorService.GetAllVisitor(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertNewVisitor")]
    public ActionResult InsertNewVisitor(VisitorInsertFrm Request)
    {
        var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var resultGetTokenDto = ApiToken.GetDataFromToken(token);
        ResultWithValidationDto<ResultInsertVisitorDto> Result = _visitorFacad.insertVisitorService.InsertVisitor(Request, resultGetTokenDto);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("InsertVisitorGuilds")]
    public ActionResult InsertVisitorGuilds(RequestVisitorGuildListForInsertDto Request)
    {
        ResultDto Result = _visitorFacad.insertVisitorGuildsService.InsertVisitorGuild(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetCountryForVisitorInsert")]
    public ActionResult GetCountryForVisitorInsert()
    {
        ResultDto<List<ResultAllCountryForVisitorInsertDto>> Result =
            _visitorFacad.getCountryForVisitorInsertService.GetCountryForVisitorInsert();
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllLanguageForVisitorInsert")]
    public ActionResult GetAllLanguageForVisitorInsert()
    {
        ResultDto<List<ResultGetAllLanguageForVisitorDto>> Result =
            _visitorFacad.getAllLanguageForVisitorInsertService.GetAllLanguageForVisitorInsert();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetVisitorGuilds")]
    public ActionResult GetVisitorGuilds(RequestVisitorGuildsDto Request)
    {
        ResultDto<List<ResultVisitorGuildsDto>> Result = _visitorFacad.getVisitorGuildsService.GetVisitorGuilds(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetVisitorWithId")]
    public ActionResult GetVisitorWithId(RequestGetVisitorWithIdDto Request)
    {
        ResultDto<ResultGetVisitorWithIdDto> Result =
            _visitorFacad.getVisitorWithIdService.GetVisitorWithId(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("UpdateVisitor")]
    public ActionResult UpdateVisitor(VisitorUpdateFrm Request)
    {
        ResultDto Result = _visitorFacad.updateVisitorService.UpdateVisitor(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteVisitor")]
    public async Task<ActionResult> DeleteVisitor(RequestDeleteVisitorDto Request)
    {
        ResultDto Result = await _visitorFacad.deleteVisitorService.DeleteVisitor(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetVisitorGroups")]
    public ActionResult GetVisitorGroups(RequestVisitorGroupsDto Request)
    {
        ResultDto<List<ResultVisitorGroupsDto>> Result = _visitorFacad.getVisitorGroupsService.GetVisitorGroups(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertVisitorInGroup")]
    public ActionResult InsertVisitorInGroup(RequestInsertVisitorInGroupDto Request)
    {
        ResultDto Result = _visitorFacad.insertVisitorInGroupService.InsertVisitorInGroup(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllGuildsForVisitor")]
    public ActionResult GetAllGuildsForVisitor()
    {
        ResultDto<List<ResultAllGuildsForVisitorDto>> Result = _visitorFacad.getAllGuildsForVisitorService.GetAllGuildsForVisitor();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllUserGroupsForVisitor")]
    public ActionResult GetAllUserGroupsForVisitor()
    {
        ResultDto<List<ResultGetAllUserGroupForVisitorDto>> Result = _visitorFacad.getAllUserGroupForVisitorService.GetAllUserGroupForVisitor();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetSocialNumberTypeForUpdateVisitor")]
    public ActionResult GetSocialNumberTypeForUpdateVisitor()
    {
        ResultDto<List<ResultGetSocialNumberTypeForUpdateVisitorDto>> Result = _visitorFacad.getSocialNumberTypeForUpdateVisitorService.GetSocialNumberTypeForUpdateVisitor();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("ActiveDeActiveVisitor")]
    public ActionResult ActiveDeActiveVisitor(ActiveDeActiveVisitorFrm request)
    {
        ResultDto Result = _visitorFacad.activeDeActiveVisitorService.ActiveDeActiveVisitor(request);
        return new JsonResult(Result);
    }


    [HttpPost]
    [Route("ChangeStatusLoginApp")]
    public ActionResult ChangeStatusLoginApp(RequestChangeStatusLoginAppDto request)
    {
        ResultDto Result = _visitorFacad.changeStatusLoginAppService.ChangeStatusLoginApp(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("InsertVisitorMedia")]
    public ActionResult InsertVisitorMedia([FromForm] NewVisitorMediaFrm Request)
    {
        ResultDto Result =
            _visitorFacad.insertVisitorMediaService.InsertVisitorMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllUserMedia")]
    public ActionResult GetAllVisitorMedia(RequestGetAllVisitorMediaDto Request)
    {
        ResultDto<List<ResultGetAllVisitorMediaDto>> Result =
            _visitorFacad.getAllVisitorMediaService.GetAllVisitorMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteVisitorMedia")]
    public ActionResult DeleteVisitorMedia(RequestDeleteVisitorMediaDto Request)
    {
        ResultDto Result =
            _visitorFacad.deleteVisitorMediaService.DeleteVisitorMedia(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetMediaTypeForVisitorMedia")]
    public ActionResult GetMediaTypeForVisitorMedia()
    {
        var Result =
            _visitorFacad.getMediaTypeForVisitorMediaService.GetMediaTypeForVisitorMedia();
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetVisitorMediaWithId")]
    public ActionResult GetVisitorMediaWithId(RequestVisitorMediaWithIdDto Request)
    {
        ResultDto<ResultVisitorMediaWithIdDto> Result = _visitorFacad.getVisitorMediaWithIdService.GetVisitorMediaWithId(Request);
        if (Result.IsSuccess)
        {
            if (System.IO.File.Exists(Result.Data.FilePath))
            {
                var fileStream = System.IO.File.OpenRead(Result.Data.FilePath);
                return File(fileStream, Result.Data.ContentType);
            }
            else
            {
                var fileStream1 = System.IO.File.OpenRead("Medias/User/no-image.png");
                return File(fileStream1, Result.Data.ContentType);
            }
        }
        else
        {
            return new JsonResult(
                new ResultDto
                {
                    IsSuccess = false,
                    Message = "file can not returned success",
                });
        }
    }

    [HttpPost]
    [Route("GetVisitorThumb")]
    public ActionResult GetVisitorThumb(RequestGetVisitorThumbDto Request)
    {
        FileStream fileStream = null;
        if (Request.FileName != null)
        {
            if (System.IO.File.Exists(Request.FilePath + "/thumb/" + Request.FileName))
                fileStream = System.IO.File.OpenRead(Request.FilePath + "/thumb/" + Request.FileName);
            else
                fileStream = System.IO.File.OpenRead(Request.FilePath + "/thumb/no-image.png");
            return File(fileStream, Request.ContentType);
        }
        else
        {
            fileStream = System.IO.File.OpenRead("Medias/User/thumb/no-image.png");
            return File(fileStream, "image/jpeg");
        }
    }
    [HttpPost]
    [Route("GetRegisterByVisitor")]
    public ActionResult GetRegisterByVisitor(RequestGetRegisterByVisitorDto request)
    {
        var result = _visitorFacad.registerByVisitorService.GetRegisterByVisitor(request);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("DeleteMultipleVisitors")]
    public async Task<ActionResult> DeleteMultipleVisitors(List<RequestDeleteMultipleVisitorByAdminDto> request)
    {
        var Result = await _visitorFacad.deleteMultipleVisitorByAdminService.DeleteMultipleVisitorService(request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("GetAllRegisterCustomerWithVisitor")]
    public ActionResult GetAllRegisterCustomerWithVisitor(RequestGetAllRegisterCustomerDto reqFrm)
    {
        var result = _visitorFacad.getAllRegisterCustomerService.GetAllRegisterCustomer(reqFrm);
        return new JsonResult(result);
    }

    [HttpGet]
    [Route(nameof(GetAllVisitorsForCombo))]
    public async Task<IActionResult> GetAllVisitorsForCombo([FromQuery] RequestVisitorForCombo request)
    {
        var result = await _visitorFacad.GetAllVisitorForComboService.ExecuteAsync(request);
        return new JsonResult(result);
    }

    [HttpPost("[action]")]
    public async Task<ActionResult<ResultDto<Dictionary<Guid, string>>>> GetVisitorsInDictionary(RequestGetVisitorsInDictionaryDto request)
    {
        var result = new ResultDto<Dictionary<Guid, string>>()
        {
            IsSuccess = true,
            Data = await _visitorFacad.GetVisitorsInDictionaryService.ExecuteAsync(request),
        };
        return Ok(result);
    }
}