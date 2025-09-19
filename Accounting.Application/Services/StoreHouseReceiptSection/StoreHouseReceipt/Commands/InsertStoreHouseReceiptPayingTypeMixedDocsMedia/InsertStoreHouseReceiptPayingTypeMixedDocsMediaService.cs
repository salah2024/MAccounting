using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertStoreHouseReceiptPayingTypeMixedDocsMedia;



public class InsertStoreHouseReceiptPayingTypeMixedDocsMediaService : IInsertStoreHouseReceiptPayingTypeMixedDocsMediaService
{
    private readonly IDataBaseContext _context;
    private readonly DateTime _now;
    private readonly Guid UserId;

    public InsertStoreHouseReceiptPayingTypeMixedDocsMediaService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _now = dateTimeService.GetDateTimeNow();
        UserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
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

    public ResultDto InsertStoreHouseRecieptPayingTypeMixedDocsMedia(NewStoreHouseRecieptPayingTypeMixedDocsMediaFrm request)
    {
        int intFileNum = 0;
        List<int> intFiles = new List<int>();
        List<clsStoreHouseReceiptPayingTypeMixedDocsMedia> lstStoreHouseReceiptPayingTypeMixedDocsMedia = _context.StoreHouseReceiptPayingTypeMixedDocsMedias
            .Where(x => x.StoreHouseReceiptPayingTypeMixedId == request.StoreHouseReceiptPayingTypeMixedId).OrderBy(x => x.Order).ToList();
        if (lstStoreHouseReceiptPayingTypeMixedDocsMedia != null)
        {
            intFileNum = lstStoreHouseReceiptPayingTypeMixedDocsMedia.Count + 1;
        }
        string DirectoryName = "Medias/StoreHouseRecieptPayingTypeMixed/" + request.StoreHouseReceiptPayingTypeMixedId;

        Guid mediaTypeId = _context.BaseInfos.Include(x => x.BaseInfoType)
            .Where(x => x.BaseInfoType.Name.ToLower() == "mediatype" && x.Name.ToLower() == "photo")
            .Select(x => x.ID).FirstOrDefault();


        var currentStoreHouseReceipt = _context.StoreHouseReceiptPayingTypeMixeds.Include(x => x.StoreHouseReceipt)
            .Where(x => x.ID == request.StoreHouseReceiptPayingTypeMixedId)
            .Select(item => new
            {
                StoreHouseReceiptReview = item.StoreHouseReceipt.review
            }).FirstOrDefault();

        int Order = lstStoreHouseReceiptPayingTypeMixedDocsMedia.Count != 0 ? lstStoreHouseReceiptPayingTypeMixedDocsMedia.LastOrDefault().Order + 1 : 1;
        for (int i = 0; i < request.File.Count; i++)
        {
            uploadFiles(request.File[i], DirectoryName, intFileNum.ToString() + "_" + request.File[i].FileName);
            clsStoreHouseReceiptPayingTypeMixedDocsMedia storeHouseReceiptPayingTypeMixedDocsMedia = new clsStoreHouseReceiptPayingTypeMixedDocsMedia()
            {
                Media = new clsMedia()
                {
                    FilePath = DirectoryName,
                    FileName = intFileNum.ToString() + "_" + request.File[i].FileName,
                    ContentType = request.File[i].ContentType,
                    FileLength = request.File[i].Length.ToString(),
                    MediaTypeId = mediaTypeId,
                    Description = request.Description,
                    CreatorId = UserId,
                    InsertDateTime = _now
                },
                DocName = request.DocName,
                DocNum = request.DocNum,
                DocDate = request.DocDate,
                StoreHouseReceiptPayingTypeMixedId = request.StoreHouseReceiptPayingTypeMixedId,
                Order = Order++,
                CreatorId = UserId,
                InsertDateTime = _now,
                StoreHouseReceiptReviewNumber = currentStoreHouseReceipt.StoreHouseReceiptReview
            };
            _context.StoreHouseReceiptPayingTypeMixedDocsMedias.Add(storeHouseReceiptPayingTypeMixedDocsMedia);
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