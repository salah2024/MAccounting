using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseRecieptDocsMedia;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseRecieptDocsMedia;



public class GetAllStoreHouseRecieptDocsMediaService: IGetAllStoreHouseRecieptDocsMediaService
{
    private readonly IDataBaseContext _context;

    public GetAllStoreHouseRecieptDocsMediaService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllStoreHouseRecieptDocsMediaDto>> GetAllStoreHouseRecieptDocsMedia(RequestGetAllStoreHouseReceiptDocsMediaDto request)
    {
        List<ResultGetAllStoreHouseRecieptDocsMediaDto> result = _context.StoreHouseReceiptDocsMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
            .Where(x => x.StorehouseReceiptId == request.StoreHouseReceiptId).Select(
                x => new ResultGetAllStoreHouseRecieptDocsMediaDto()
                {
                    StoreHouseRecieptDocsMediaId = x.ID,
                    StoreHouseRecieptId = request.StoreHouseReceiptId,
                    MediaId = x.Media.ID,
                    MediaTypeName = x.Media.ContentType,
                    FileName = x.Media.FileName,
                    FilePath = x.Media.FilePath,
                    Order = x.Order,
                }).OrderBy(x => x.Order).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllStoreHouseRecieptDocsMediaDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = result,
        };
    }
}