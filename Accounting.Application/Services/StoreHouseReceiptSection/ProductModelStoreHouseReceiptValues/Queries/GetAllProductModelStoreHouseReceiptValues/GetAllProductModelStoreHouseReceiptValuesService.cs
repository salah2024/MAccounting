using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllProductModelStoreHouseReceiptValues;
using Accounting.Common.Dto;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllProductModelStoreHouseReceiptValues;



public class GetAllProductModelStoreHouseReceiptValuesService : IGetAllProductModelStoreHouseReceiptValuesService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllProductModelStoreHouseReceiptValuesService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private long GetCountRelateUnitBase(Guid ProductModelId, long lngCount, Guid ProductUnitId)
    {
        var AllProductModelUnits = _context.ProductModelUnits.Where(x => x.IsActive == true && x.ProductModelId == ProductModelId)
            .OrderByDescending(x => x.Level).ToList();
        bool blnCheck = false;
        foreach (var item in AllProductModelUnits)
        {
            if (item.UnitId == ProductUnitId)
            {
                blnCheck = true;
            }
            if (blnCheck)
            {
                lngCount *= (item.Count == 0 ? 1 : item.Count);
            }
        }
        return lngCount;
    }

    public ResultDto<List<ResultGetAllProductModelStoreHouseReceiptValuesDto>> GetAllProductModelStoreHouseReceiptValues(RequestProductModelStoreHouseReceiptValuesDto Request)
    {
        List<ResultGetAllProductModelStoreHouseReceiptValuesDto> lstProductModelStoreHouseReceiptValues =
            _context.ProductModelStoreHouseReceiptValuess.Include(x => x.ProductUnit).Include(x => x.ProductModelStoreHouseReceipt)
                .OrderBy(x => x.InsertDateTime).Where(x => x.ProductModelStoreHouseReceiptId == Request.ProductModelStoreHouseReceiptId).AsEnumerable()
                .Select(x => new ResultGetAllProductModelStoreHouseReceiptValuesDto()
                {
                    Id = x.ID,
                    ProductUnitId = x.ProductUnitId,
                    ProductUnitName = x.ProductUnit.Name,
                    Count = x.Count,
                    //StorehouseId = x.StorehouseId,
                    //StorehouseName = GetStorehouseName(x.StorehouseId),
                    CountRelateUnitBase = GetCountRelateUnitBase(x.ProductModelStoreHouseReceipt.ProductModelId, x.Count, x.ProductUnitId)
                }).ToList();
        string strMessage = "The list was returned correctly";
        return new ResultDto<List<ResultGetAllProductModelStoreHouseReceiptValuesDto>>()
        {
            Data = lstProductModelStoreHouseReceiptValues,
            IsSuccess = true,
            Message = strMessage,
            ListCount = lstProductModelStoreHouseReceiptValues.Count
        };
    }
}
