using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllCountRelateUnitBaseForPMSHRV;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.StoreHouseReceipt;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllCountRelateUnitBaseForPMSHRV;



public class GetAllCountRelateUnitBaseForPMSHRVService : IGetAllCountRelateUnitBaseForPMSHRVService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllCountRelateUnitBaseForPMSHRVService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    //private long GetCountRelateUnitBase(Guid ProductModelId, long lngCount, Guid ProductUnitId)
    //{
    //    var AllProductModelUnits = _context.ProductModelUnits.Where(x => x.IsActive == true && x.ProductModelId == ProductModelId)
    //        .OrderByDescending(x => x.Level).ToList();
    //    bool blnCheck = false;
    //    foreach (var item in AllProductModelUnits)
    //    {
    //        if (item.UnitId == ProductUnitId)
    //        {
    //            blnCheck = true;
    //        }
    //        if (blnCheck)
    //        {
    //            lngCount *= (item.Count == 0 ? 1 : item.Count);
    //        }
    //    }
    //    return lngCount;
    //}

    public ResultDto<ResultGetAllCountRelateUnitBaseForPMSHRVDto> GetAllCountRelateUnitBaseForPMSHRV(RequestGetAllCountRelateUnitBaseForPMSHRVDto Request)
    {
        //List<GetAllCountRelateUnitBaseForPMSHRVDto> lstProductModelStoreHouseReceiptValues =
        //    _context.ProductModelStoreHouseReceiptValuess.Include(x => x.ProductModelStoreHouseReceipt)
        //        .Where(x => x.ProductModelStoreHouseReceiptId == Request.ProductModelStoreHouseReceiptId).AsEnumerable()
        //        .Select(x => new GetAllCountRelateUnitBaseForPMSHRVDto()
        //        {
        //            CountRelateUnitBase = GetCountRelateUnitBase(x.ProductModelStoreHouseReceipt.ProductModelId, x.Count, x.ProductUnitId)
        //        }).ToList();
        //long lngAllCountRelateUnitBase = 0;
        //foreach (var item in lstProductModelStoreHouseReceiptValues)
        //{
        //    lngAllCountRelateUnitBase += item.CountRelateUnitBase;
        //}
        clsProductModelStoreHouseReceipt productModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts.FirstOrDefault(x => x.ID == Request.ProductModelStoreHouseReceiptId);

        ResultGetAllCountRelateUnitBaseForPMSHRVDto resultGetAllCountRelateUnitBaseForPMSHRVDto
            = new ResultGetAllCountRelateUnitBaseForPMSHRVDto
            {
                AllCountRelateUnitBase = productModelStoreHouseReceipt.AllCount //lngAllCountRelateUnitBase
            };
        string strMessage = "The data was returned correctly";
        return new ResultDto<ResultGetAllCountRelateUnitBaseForPMSHRVDto>()
        {
            Data = resultGetAllCountRelateUnitBaseForPMSHRVDto,
            IsSuccess = true,
            Message = strMessage,
            ListCount = 1
        };
    }
}