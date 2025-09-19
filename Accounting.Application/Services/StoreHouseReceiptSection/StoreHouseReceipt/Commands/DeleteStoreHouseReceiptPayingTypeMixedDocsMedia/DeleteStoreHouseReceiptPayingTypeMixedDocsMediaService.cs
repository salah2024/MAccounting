using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.DeleteStoreHouseReceiptPayingTypeMixedDocsMedia;

public class DeleteStoreHouseReceiptPayingTypeMixedDocsMediaService : IDeleteStoreHouseReceiptPayingTypeMixedDocsMediaService
{
    private readonly IDataBaseContext _context;
    private readonly DateTime _now;
    private readonly Guid _userId;

    public DeleteStoreHouseReceiptPayingTypeMixedDocsMediaService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
        _now = dateTimeService.GetDateTimeNow();
    }
    public ResultDto DeleteStoreHouseReceiptPayingTypeMixedDocsMedia(RequestDeleteStoreHouseReceiptPayingTypeMixedDocsMediaDto request)
    {
        var result = _context.StoreHouseReceiptPayingTypeMixedDocsMedias.Include(x => x.Media)
            .FirstOrDefault(a => a.ID == request.StoreHouseReceiptPayingTypeMixedDocsMediaId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = _now;
            result.DeleterId = _userId;
            _context.SaveChanges();
            string strMessage = ConstantKeys.DeleteDoneSuccessfully; //"Delete was successful";
            DeleteFizicalFiles(result.Media.FilePath, result.Media.FileName);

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
