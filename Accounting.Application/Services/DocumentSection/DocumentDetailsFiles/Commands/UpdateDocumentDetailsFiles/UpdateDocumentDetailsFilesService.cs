using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Commands.UpdateDocumentDetailsFiles;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Commands.UpdateDocumentDetailsFiles;

public class UpdateDocumentDetailsFilesService: IUpdateDocumentDetailsFilesService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UpdateDocumentDetailsFilesService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private void UpdateFiles(string FilePath, string FileName)
    {
        DirectoryInfo di = new DirectoryInfo(FilePath);
        foreach (FileInfo fi in di.GetFiles())
        {
            if (fi.Name == FileName)
            {
                fi.MoveTo(FilePath + "/" + "Edited_" + FileName);
            }
        }
    }

    private void uploadFiles(IFormFile Item, string DirectoryName, string FileName)
    {
        string FilePath = Path.Combine(DirectoryName);
        if (!Directory.Exists(FilePath))
            Directory.CreateDirectory(FilePath);
        var fileName = FileName;
        var filePath = Path.Combine(FilePath, fileName);
        using (FileStream fs = File.Create(filePath))
        {
            Item.CopyTo(fs);
        }
    }

    public ResultDto UpdateDocumentDetailsFiles(UpdateDocumentDetailsFilesFrm reqFrm)
    {
        try
        {
            var result = _context.DocumentDetailsFileses.FirstOrDefault(c => c.ID == reqFrm.DocumentDetailsFilesId);
            if (result != null)
            {
                result.DocNum = reqFrm.DocNum;
                result.DocDate = reqFrm.DocDate;
                result.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();

                if (reqFrm.File!=null)
                {
                    UpdateFiles(result.FilePath, result.FileName);
                    uploadFiles(reqFrm.File, result.FilePath, reqFrm.File.FileName);
                }

                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = "Update was successful"
                };
            }
            else
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "The record was not found"
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}