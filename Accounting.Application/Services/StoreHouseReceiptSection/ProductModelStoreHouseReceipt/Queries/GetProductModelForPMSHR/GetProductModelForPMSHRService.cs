using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelForPMSHR;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetProductModelForPMSHR;


public class GetProductModelForPMSHRService : IGetProductModelForPMSHRService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetProductModelForPMSHRService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllProductModelForPMSHRDto>> GetAllProductModelList(RequestGetAllProductModelForPMSHRDto Request)
    {
        List<ResultGetAllProductModelForPMSHRDto> lstAllProductModels = _context.ProductModels
            .Where(x => x.ProductId == Request.ProductId)
            .Select(x => new ResultGetAllProductModelForPMSHRDto()
            {
                ProductModelId = x.ID,
                Name = x.Name,
                MainBarCode = x.MainBarcode,
            }).ToList();

        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllProductModelForPMSHRDto>>()
        {
            Data = lstAllProductModels,
            IsSuccess = true,
            Message = strMessage,
            ListCount = lstAllProductModels.Count
        };
    }
}