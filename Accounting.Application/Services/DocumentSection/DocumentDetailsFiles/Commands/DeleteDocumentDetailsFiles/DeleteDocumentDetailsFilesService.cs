using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.DocumentSection.DocumentDetailsFiles.Commands.DeleteDocumentDetailsFiles;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.DocumentDetailsFiles.Commands.DeleteDocumentDetailsFiles;

public class DeleteDocumentDetailsFilesService : IDeleteDocumentDetailsFilesService
{
    private readonly IDataBaseContext _context;
    private readonly DateTime _now;
    private readonly Guid UserId;

    public DeleteDocumentDetailsFilesService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _now = dateTimeService.GetDateTimeNow();
        UserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    }

    private void DeleteFiles(string FilePath, string FileName)
    {
        DirectoryInfo di = new DirectoryInfo(FilePath);
        foreach (FileInfo fi in di.GetFiles())
        {
            if (fi.Name == FileName)
            {
                fi.MoveTo(FilePath + "/" + "Deleted_" + FileName);
            }
        }
    }

    public ResultDto DeleteDocumentDetailsFiles(RequestDeleteDocumentDetailsFilesDto request)
    {
        var result = _context.DocumentDetailsFilesMedia.Include(x => x.Media).FirstOrDefault(c => c.ID == request.DocumentDetailsFilesId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = _now;
            result.DeleterId = UserId;
            _context.SaveChanges();

            DeleteFiles(result.Media.FilePath, result.Media.FileName);
            if (result.Media.ContentType.ToLower() == "image/jpeg" || result.Media.ContentType.ToLower() == "image/bmp"
                                                                   || result.Media.ContentType.ToLower() == "image/png")
            {
                DeleteFiles(result.Media.FilePath + "/thumb", result.Media.FileName);
            }
            return new ResultDto()
            {
                IsSuccess = true,
                Message = ConstantKeys.RecordFound //"Delete was successful"//حذف با موفقیت انجام شد
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound//"The record was not found"//رکورد یافت نشد
            };
        }
    }
}