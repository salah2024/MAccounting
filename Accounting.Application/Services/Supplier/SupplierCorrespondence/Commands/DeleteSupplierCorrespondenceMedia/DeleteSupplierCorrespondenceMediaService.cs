using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondenceMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondenceMedia;

public class DeleteSupplierCorrespondenceMediaService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteSupplierCorrespondenceMediaService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();

    public ResultDto DeleteSupplierCorrespondenceMedia(RequestDeleteSupplierCorrespondenceDto request)
    {
        var result = _context.SupplierCorrespondenceMedias.Include(x => x.Media)
            .FirstOrDefault(a => a.ID == request.SupplierCorrespondenceId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.DeleterId = _userId;
            result.RemoveDateTime = _now;
            _context.SaveChanges();
            string strMessage = ConstantKeys.DeleteDoneSuccessfully; //"Delete was successful";
            DeleteFizicalFiles(result.Media.FilePath, result.Media.FileName);
            if (result.Media.ContentType.ToLower() == "image/jpeg" || result.Media.ContentType.ToLower() == "image/bmp"
                                                                   || result.Media.ContentType.ToLower() == "image/png")
            {
                DeleteFizicalFiles(result.Media.FilePath + "/thumb", result.Media.FileName);
            }
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound; //"The record was not found";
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