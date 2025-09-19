using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Media;
using Microsoft.AspNetCore.Http;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertStoreHouseRecieptDocsMedia;
using Accounting.Common.Constants;
using Accounting.Common.IdentityToolkit;
using Accounting.Application.Interface.DateTimeSection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertStoreHouseRecieptDocsMedia;

public class InsertStoreHouseRecieptDocsMediaService : IInsertStoreHouseRecieptDocsMediaService
{
    private readonly IDataBaseContext _context;
    private readonly Guid _userId;
    private readonly DateTime _now;

    public InsertStoreHouseRecieptDocsMediaService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
        _now = dateTimeService.GetDateTimeNow();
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

    public ResultDto InsertStoreHouseRecieptDocsMedia(NewStoreHouseRecieptMediaFrm request)
    {
        int intFileNum = 0;
        List<int> intFiles = new List<int>();
        List<clsStoreHouseReceiptDocsMedia> lstStoreHouseReceiptDocsMedia = _context.StoreHouseReceiptDocsMedias
            .Where(x => x.StorehouseReceiptId == request.StorehouseReceiptId).OrderBy(x => x.Order).ToList();
        if (lstStoreHouseReceiptDocsMedia != null)
        {
            intFileNum = lstStoreHouseReceiptDocsMedia.Count + 1;
        }
        string DirectoryName = "Medias/StoreHouseReciept/" + request.StorehouseReceiptId;

        clsStoreHouseReceipt currentStoreHouseReceipt = _context.StoreHouseReceipts.Where(x => x.ID == request.StorehouseReceiptId).FirstOrDefault();

        Guid mediaTypeId = _context.BaseInfos.Include(x => x.BaseInfoType)
            .Where(x => x.BaseInfoType.Name.ToLower() == "mediatype" && x.Name.ToLower() == "photo")
            .Select(x => x.ID).FirstOrDefault();
        int Order = lstStoreHouseReceiptDocsMedia.Count != 0 ? lstStoreHouseReceiptDocsMedia.LastOrDefault().Order + 1 : 1;
        for (int i = 0; i < request.File.Count; i++)
        {
            uploadFiles(request.File[i], DirectoryName, intFileNum.ToString() + "_" + request.File[i].FileName);
            clsStoreHouseReceiptDocsMedia storeHouseReceiptDocsMedia = new clsStoreHouseReceiptDocsMedia()
            {
                Media = new clsMedia()
                {
                    FilePath = DirectoryName,
                    FileName = intFileNum.ToString() + "_" + request.File[i].FileName,
                    ContentType = request.File[i].ContentType,
                    FileLength = request.File[i].Length.ToString(),
                    MediaTypeId = mediaTypeId,
                    Description = request.Description,
                    CreatorId = _userId,
                    InsertDateTime = _now
                },
                DocName = request.DocName,
                DocNum = request.DocNum,
                DocDate = request.DocDate,
                StorehouseReceiptId = request.StorehouseReceiptId,
                StoreHouseReceiptReviewNumber = currentStoreHouseReceipt.review,
                CreatorId = _userId,
                Order = Order++,
                InsertDateTime = _now
            };
            _context.StoreHouseReceiptDocsMedias.Add(storeHouseReceiptDocsMedia);
            intFiles.Add(intFileNum);
            intFileNum++;
        }
        _context.SaveChanges();
        return new ResultDto()
        {
            IsSuccess = true,
            Message = ConstantKeys.InsertDoneSuccessfully //"insert was done correctly",//درج بدرستی صورت گرفت
        };
    }
}