using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.DeleteCustomerMedia;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerMediaIraq;

public class DeleteCustomerMediaIraqService: IDeleteCustomerMediaIraqService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteCustomerMediaIraqService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteCustomerMediaIraq(RequestDeleteCustomerMediaIraqDto request)
    {
        try
        {
            var result = _context.UserInfoMedias.Include(x => x.Media)
                .FirstOrDefault(a => a.MediaId == request.MediaId && a.UserInfoId == request.CustomerId);
            if (result != null)
            {
                result.IsDeleted = true;
                result.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();
                DeleteFizicalFiles(result.Media.FilePath, result.Media.FileName);
                if (result.Media.ContentType.ToLower() == "image/jpeg" || result.Media.ContentType.ToLower() == "image/bmp"
                                                                       || result.Media.ContentType.ToLower() == "image/png")
                {
                    DeleteFizicalFiles(result.Media.FilePath + "/thumb", result.Media.FileName);
                }
                string strMessage = "Delete was successful";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        catch
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while deleting";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = strMessage,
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
    private void DeleteFizicalFiles(string DirectoryName, string FileName)
    {
        DirectoryInfo di = new DirectoryInfo(DirectoryName);
        foreach (FileInfo fi in di.GetFiles())
        {
            if (fi.Name == FileName)
            {
                fi.Delete();
            }
        }
    }
}