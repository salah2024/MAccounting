using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.DeleteProductModelMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.DeleteProductModelMedia;

public class DeleteProductModelMediaService : IDeleteProductModelMediaService
{
    private readonly IDataBaseContext _context;
    private readonly DateTime _now;
    private readonly Guid UserId;

    public DeleteProductModelMediaService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        UserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
        _now = dateTimeService.GetDateTimeNow();
    }
    public ResultDto DeleteProductModelMedia(RequestDeleteProductModelMediaDto request)
    {
        var result = _context.ProductModelMedias.Include(x => x.Media)
            .FirstOrDefault(a => a.ID == request.ProductModelMediaId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = _now;
            result.DeleterId = UserId;
            _context.SaveChanges();
            DeleteFizicalFiles(result.Media.FilePath, result.Media.FileName);
            if (result.Media.ContentType.ToLower() == "image/jpeg" || result.Media.ContentType.ToLower() == "image/bmp"
                                                                   || result.Media.ContentType.ToLower() == "image/png")
            {
                DeleteFizicalFiles(result.Media.FilePath + "/thumb", result.Media.FileName);
            }
            string strMessage = ConstantKeys.DeleteDoneSuccessfully; //"Delete was successful";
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