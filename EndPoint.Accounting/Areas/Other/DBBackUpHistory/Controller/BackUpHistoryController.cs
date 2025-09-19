using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Services.OtherSection.DBBackUp.Queries.GetAllBackUpWithYear;
using Accounting.Common.Constants;
using Microsoft.AspNetCore.Mvc;

namespace EndPoint.Accounting.Areas.Other.BackUpHistory.Controller;

[Route("api/[controller]")]
[ApiController]
    
public class BackUpHistoryController : ControllerBase
{
    private IBackUpHistoryFacad _backUpHistoryFacad;
    private IWebHostEnvironment _webHostEnvironment;

    public BackUpHistoryController(
        IBackUpHistoryFacad backUpHistoryFacad,
        IWebHostEnvironment webHostEnvironment)
    {
        _backUpHistoryFacad = backUpHistoryFacad;
        _webHostEnvironment = webHostEnvironment;
    }

    [HttpGet]
    [Route("TestPath")]
    public IActionResult TestPath()
    {
        var projectPath = _webHostEnvironment.ContentRootPath;
        var backUpPath = Path.Combine(projectPath, ConstantKeys.DbBackUpFolderName);
        if (!Directory.Exists(backUpPath))
        {
            Directory.CreateDirectory(backUpPath);
        }
        return Ok(_webHostEnvironment.ContentRootPath);
    }

    [HttpGet]
    [Route(nameof(CheckForBackupFileExists))]
    public IActionResult CheckForBackupFileExists(string fileNameToCheckIsExists)
    {
        var projectPath = _webHostEnvironment.ContentRootPath;
        var backUpFilePath = Path.Combine(projectPath, ConstantKeys.DbBackUpFolderName, fileNameToCheckIsExists);
        var result = System.IO.File.Exists(backUpFilePath);
        return Ok(result);
    }

    [HttpGet]
    [Route("TakeBackUp")]
    public async Task<ActionResult> TakeBackUp()
    {
        var result = await _backUpHistoryFacad.takeBackUpService.BackupDatabase();
        return new JsonResult(result);
    }

    [HttpGet]
    [Route(nameof(UploadBackupToFtp))]
    public IActionResult UploadBackupToFtp()
    {
        return Ok();
    }

    [HttpGet]
    [Route("GetBackUpYears")]
    public ActionResult GetBackUpYears()
    {
        var result = _backUpHistoryFacad.getBackUpYearsService.GetBackUpYears();
        return new JsonResult(result);
    }

    [HttpPost]
    [Route("GetAllBackUpWithYear")]
    public ActionResult GetAllBackUpWithYear(RequestAllBackUpWithYearDto request)
    {
        var result = _backUpHistoryFacad.getAllBackUpWithYearService.GetAllBackUpWithYear(request);
        return new JsonResult(result);
    }
}