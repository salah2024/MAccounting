using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetProductModelStoreHouseReceiptValuesWithId;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetProductModelStoreHouseReceiptValuesWithId;



public class GetProductModelStoreHouseReceiptValuesWithIdService : IGetProductModelStoreHouseReceiptValuesWithIdService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetProductModelStoreHouseReceiptValuesWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultProductModelStoreHouseReceiptValuesWithIdDto> GetProductModelStoreHouseReceiptValuesWithId(RequestProductModelStoreHouseReceiptValuesWithIdDto Request)
    {
        var ProductModelStoreHouseReceiptValues = _context.ProductModelStoreHouseReceiptValuess.Where(x => x.ID == Request.ProductModelStoreHouseReceiptValuesId)
            .Select(x => new ResultProductModelStoreHouseReceiptValuesWithIdDto()
            {
                //StorehouseId = x.StorehouseId,
                UnitId = x.ProductUnitId,
                Count = x.Count
            }).AsQueryable();
        if (ProductModelStoreHouseReceiptValues.Count() != 0)
        {
            string strMessage = "The record found";
            ResultProductModelStoreHouseReceiptValuesWithIdDto ResultProductModelStoreHouseReceiptValues = ProductModelStoreHouseReceiptValues.FirstOrDefault();
            return new ResultDto<ResultProductModelStoreHouseReceiptValuesWithIdDto>()
            {
                Data = ResultProductModelStoreHouseReceiptValues,
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = "The record was not found";
            return new ResultDto<ResultProductModelStoreHouseReceiptValuesWithIdDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}