using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.OtherSection.FieldsForFilter.Queries.GetAllWithObjectName;
using Accounting.Application.Services.UserSection.Guilds.Commands.DeleteGuilds;
using Accounting.Application.Services.UserSection.Guilds.Commands.InsertNewGuilds;
using Accounting.Application.Services.UserSection.Guilds.Forms;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuilds;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetAllGuildsForCheckBox;
using Accounting.Application.Services.UserSection.Guilds.Queries.GetGuildsWithId;
using Accounting.Application.Services.UserSection.Guilds.Queries.ViewGuildsDetails;
using Accounting.Common.Dto;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controller;

[Route("api/[controller]")]
[ApiController]
    
public class GuildsController : ControllerBase
{
    private readonly IGuildsFacad _guildsFacad;
    private readonly IFieldsForFilterFacad _fieldsForFilterFacad;
    public GuildsController(IGuildsFacad guildsFacad,
        IFieldsForFilterFacad fieldsForFilterFacad)
    {
        _guildsFacad = guildsFacad;
        _fieldsForFilterFacad= fieldsForFilterFacad;
    }

    [HttpGet]
    [Route("GetAllAccountingHeadFieldsForFilterSearch")]
    public ActionResult GetAllAccountingHeadFieldsForFilterSearch()
    {
        RequestGetAllWithObjectNameDto request = new RequestGetAllWithObjectNameDto
        {
            ObjectName = "GuildsList"
        };
        ResultDto<Dictionary<string, object>> Result =
            _fieldsForFilterFacad.getAllWithObjectNameService.GetAllWithObjectName(request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllGuilds")]
    public async Task<ActionResult> GetAllGuilds(RequestGetAllGuildsDto Request)
    {
        Request.Page = Request.Page == 0 ? 1 : Request.Page;
        Request.PageSize = Request.PageSize == 0 ? 10 : Request.PageSize;
        ResultDto<List<ResultGetAllGuildsDto>> Result = await 
            _guildsFacad.getAllGuildsService.GetAllGuilds(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetGuildsWithId")]
    public ActionResult GetGuildsWithId(RequestGuildsDto Request)
    {
        ResultDto<ResultGuildsDto> Result =
            _guildsFacad.getGuildsWithIdService.GetGuildsWithId(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("AddNewGuilds")]
    public ActionResult AddNewGuilds(NewGuildsFrm Request)
    {
        ResultDto<ResultAddNewGuildsDto> Result = _guildsFacad.insertNewGuildsService.InsertNewGuilds(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("UpdateGuilds")]
    public ActionResult UpdateGuilds(UpdateGuildsFrm Request)
    {
        ResultDto Result = _guildsFacad.updateGuildsService.UpdateGuilds(Request);
        return new JsonResult(Result);
    }
    [HttpPost]
    [Route("DeleteGuilds")]
    public ActionResult DeleteGuilds(RequestDeleteGuildsDto Request)
    {
        ResultDto Result = _guildsFacad.deleteGuildsService.DeleteGuilds(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("ViewGuildsDetails")]
    public ActionResult ViewGuildsDetails(RequestGuildsForDetailsDto Request)
    {
        ResultDto<ResultGuildsForDetailsDto> Result = _guildsFacad.viewGuildsDetailsService.ViewGuildsDetails(Request);
        return new JsonResult(Result);
    }

    [HttpPost]
    [Route("GetAllGuildsForCheckBox")]
    public ActionResult GetAllGuildsForCheckBox()
    {
        ResultDto<List<ResultAllGuildsForCheckBoxDto>> Result = _guildsFacad.getAllGuildsForCheckBoxService.GetAllGuilds();
        return new JsonResult(Result);
    }

}