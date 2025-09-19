using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceiptPayingTypeMixedDocsMedia;
using Accounting.Common.Dto;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceiptPayingTypeMixedDocsMedia;



public class GetAllStoreHouseReceiptPayingTypeMixedDocsMediaService: IGetAllStoreHouseReceiptPayingTypeMixedDocsMediaService
{
    private readonly IDataBaseContext _context;

    public GetAllStoreHouseReceiptPayingTypeMixedDocsMediaService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<List<ResultGetAllStoreHouseReceiptPayingTypeMixedDocsMediaDto>> 
        GetAllStoreHouseReceiptPayingTypeMixedDocsMedia(RequestGetAllStoreHouseReceiptPayingTypeMixedDocsMediaDto request)
    {
        List<ResultGetAllStoreHouseReceiptPayingTypeMixedDocsMediaDto> result = _context.StoreHouseReceiptPayingTypeMixedDocsMedias.Include(x => x.Media).ThenInclude(x => x.MediaType)
            .Where(x => x.StoreHouseReceiptPayingTypeMixedId == request.StoreHouseReceiptPayingTypeMixedId).Select(
                x => new ResultGetAllStoreHouseReceiptPayingTypeMixedDocsMediaDto()
                {
                    StoreHouseReceiptPayingTypeMixedDocsMediaId = x.ID,
                    StoreHouseReceiptPayingTypeMixedId = request.StoreHouseReceiptPayingTypeMixedId,
                    MediaId = x.Media.ID,
                    MediaTypeName = x.Media.ContentType,
                    FileName = x.Media.FileName,
                    FilePath = x.Media.FilePath,
                    Order = x.Order,
                }).OrderBy(x => x.Order).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllStoreHouseReceiptPayingTypeMixedDocsMediaDto>>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = result,
        };
    }
}
public class RequestGetAllStoreHouseReceiptPayingTypeMixedDocsMediaDto
{
    public Guid StoreHouseReceiptPayingTypeMixedId { get; set; }
}
public class ResultGetAllStoreHouseReceiptPayingTypeMixedDocsMediaDto
{
    public Guid StoreHouseReceiptPayingTypeMixedDocsMediaId { get; set; }
    public Guid StoreHouseReceiptPayingTypeMixedId { get; set; }
    public Guid MediaId { get; set; }
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public string MediaTypeName { get; set; }
    public int Order { get; set; }
}