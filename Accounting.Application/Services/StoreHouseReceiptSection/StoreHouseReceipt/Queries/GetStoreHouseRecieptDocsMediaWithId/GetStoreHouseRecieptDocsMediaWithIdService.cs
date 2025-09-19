using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseRecieptDocsMediaWithId;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseRecieptDocsMediaWithId;



public class GetStoreHouseRecieptDocsMediaWithIdService: IGetStoreHouseRecieptDocsMediaWithIdService
{
    private readonly IDataBaseContext _context;
    public GetStoreHouseRecieptDocsMediaWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultStoreHouseReceiptDocsMediaWithIdDto> GetStoreHouseRecieptDocsMediaWithId(RequestStoreHouseReceiptDocsMediaWithIdDto Request)
    {
        clsStoreHouseReceiptDocsMedia StoreHouseReceiptDocsMedia = _context.StoreHouseReceiptDocsMedias
            .Include(x => x.Media).Where(x => x.ID == Request.StoreHouseReceiptDocsMediaId).FirstOrDefault();
        string FilePath = StoreHouseReceiptDocsMedia.Media.FilePath + "/" + StoreHouseReceiptDocsMedia.Media.FileName;
        return new ResultDto<ResultStoreHouseReceiptDocsMediaWithIdDto>()
        {
            IsSuccess = true,
            Message = "the file was returned correctly",
            Data = new ResultStoreHouseReceiptDocsMediaWithIdDto
            {
                ContentType = StoreHouseReceiptDocsMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}