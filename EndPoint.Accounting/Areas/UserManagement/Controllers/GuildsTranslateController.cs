using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Services.UserSection.GuildsTranslate.Commands.DeleteGuildsTranslate;
using Accounting.Application.Services.UserSection.GuildsTranslate.Forms;
using Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetAllGuildsTranslate;
using Accounting.Application.Services.UserSection.GuildsTranslate.Queries.GetGuildsTranslateWithId;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.UserManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
    
public class GuildsTranslateController : ControllerBase
{
    private IGuildsTranslateFacad _guildsTranslateFacad;

    public GuildsTranslateController(IGuildsTranslateFacad guildsTranslateFacad)
    {
        _guildsTranslateFacad = guildsTranslateFacad;
    }
    [HttpPost]
    [Route("InsertNewGuildsTranslate")]
    public IActionResult InsertNewGuildsTranslate(NewGuildsTranslateFrm reqFrm)
    {
        var result = _guildsTranslateFacad.insertGuildsTranslateService.InsertGuildsTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("UpdateGuildsTranslate")]
    public IActionResult UpdateGuildsTranslate(UpdateGuildsTranslateFrm reqFrm)
    {
        var result = _guildsTranslateFacad.updateGuildsTranslateService.UpdateGuildsTranslate(reqFrm);
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("DeleteGuildsTranslate")]
    public IActionResult DeleteGuildsTranslate(RequestDeleteGuildsTranslateDto reqFrm)
    {
        var result = _guildsTranslateFacad.deleteGuildsTranslateService.DeleteGuildsTranslate(reqFrm);
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllGuildsTranslate")]
    public IActionResult GetAllGuildsTranslate(RequestGetAllGuildsTranslateDto reqFrm)
    {
        var result = _guildsTranslateFacad.getAllGuildsTranslateService.GetAllGuildsTranslate(reqFrm);
        return new JsonResult(result);
    }
    [HttpGet]
    [Route("GetAllLanguageForGuildsTranslate")]
    public IActionResult GetAllLanguageFotGuildsTranslate()
    {
        var result =
            _guildsTranslateFacad.GetAllLanguageForGuildsTranslateService.GetAllLanguagesForGuildsTranslate();
        return new JsonResult(result);
    }
    [HttpPost]
    [Route("GetGuildsTranslateWithId")]
    public IActionResult GetGuildsTranslateWithId(RequestGetGuildsTranslateWithIdDto reqFrm)
    {
        var result = _guildsTranslateFacad.GetGuildsTranslateWithIdService.GetGuildsTranslateWithId(reqFrm);
        return new JsonResult(result);
    }
}