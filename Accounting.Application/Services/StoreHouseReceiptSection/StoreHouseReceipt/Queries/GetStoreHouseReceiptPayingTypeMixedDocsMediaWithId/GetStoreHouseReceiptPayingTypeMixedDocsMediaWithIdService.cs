using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptPayingTypeMixedDocsMediaWithId;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetStoreHouseReceiptPayingTypeMixedDocsMediaWithId;



public class GetStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService: IGetStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService
{
    private readonly IDataBaseContext _context;
    public GetStoreHouseReceiptPayingTypeMixedDocsMediaWithIdService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<ResultStoreHouseReceiptPayingTypeMixedDocsMediaWithIdDto> GetStoreHouseReceiptPayingTypeMixedDocsMediaWithId(RequestStoreHouseReceiptPayingTypeMixedDocsMediaWithIdDto Request)
    {
        clsStoreHouseReceiptPayingTypeMixedDocsMedia StoreHouseReceiptPayingTypeMixedDocsMedia = _context.StoreHouseReceiptPayingTypeMixedDocsMedias
            .Include(x => x.Media).Where(x => x.ID == Request.StoreHouseReceiptPayingTypeMixedDocsMediaId).FirstOrDefault();
        string FilePath = StoreHouseReceiptPayingTypeMixedDocsMedia.Media.FilePath + "/" + StoreHouseReceiptPayingTypeMixedDocsMedia.Media.FileName;
        return new ResultDto<ResultStoreHouseReceiptPayingTypeMixedDocsMediaWithIdDto>()
        {
            IsSuccess = true,
            Message = "the file was returned correctly",
            Data = new ResultStoreHouseReceiptPayingTypeMixedDocsMediaWithIdDto
            {
                ContentType = StoreHouseReceiptPayingTypeMixedDocsMedia.Media.ContentType,
                FilePath = FilePath
            }
        };
    }
}