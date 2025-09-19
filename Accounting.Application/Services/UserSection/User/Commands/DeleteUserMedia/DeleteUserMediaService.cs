using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.DeleteUserMedia;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Commands.DeleteUserMedia;

public class DeleteUserMediaService: IDeleteUserMediaService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteUserMediaService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto DeleteUserMedia(RequestDeleteUserInfoMediaDto request)
    {
        var result = _context.UserInfoMedias.Include(x => x.Media)
            .FirstOrDefault(a => a.MediaId == request.MediaId && a.UserInfoId == request.UserInfoId);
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