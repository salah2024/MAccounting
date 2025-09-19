using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.DeleteProductModelStoreHouseReceiptValues;
using Accounting.Application.Services.Common.CountRelateUnitBase;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Queries.GetAllCountRelateUnitBaseForPMSHRV;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.StoreHouseReceipt;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceiptValues.Commands.DeleteProductModelStoreHouseReceiptValues;



public class DeleteProductModelStoreHouseReceiptValuesService : IDeleteProductModelStoreHouseReceiptValuesService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteProductModelStoreHouseReceiptValuesService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteProductModelStoreHouseReceiptValues(RequestDeleteProductModelStoreHouseReceiptValuesDto request)
    {
        var result = _context.ProductModelStoreHouseReceiptValuess.Include(x=>x.ProductModelStoreHouseReceipt).FirstOrDefault(c => c.ID == request.ProductModelStoreHouseReceiptValueId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = DateTime.Now;

            long lngAllCount = 0;
            List<RequestForGetCountRelateUnitBase> lstCountRelateUnitBase = new List<RequestForGetCountRelateUnitBase>();

            List<GetAllCountRelateUnitBaseForPMSHRVDto> lstProductModelStoreHouseReceiptValues = _context.ProductModelStoreHouseReceiptValuess.Include(x => x.ProductModelStoreHouseReceipt)
                .Where(x => x.ProductModelStoreHouseReceiptId == result.ProductModelStoreHouseReceiptId).AsEnumerable()
                .Select(x => new GetAllCountRelateUnitBaseForPMSHRVDto()
                {
                    Count = x.Count,
                    ProductUnitId = x.ProductUnitId
                }).ToList();

            foreach (var item in lstProductModelStoreHouseReceiptValues)
            {
                lstCountRelateUnitBase.Add(new RequestForGetCountRelateUnitBase
                {
                    Count = item.Count,
                    ProductUnitId = item.ProductUnitId
                });
            }

            lstCountRelateUnitBase.Add(new RequestForGetCountRelateUnitBase
            {
                Count = (-1) * result.Count,
                ProductUnitId = result.ProductUnitId,
            });
            List<Guid> lstProductModelId=new List<Guid>();
            lstProductModelId.Add(result.ProductModelStoreHouseReceipt.ProductModelId);
            lngAllCount = CountRelateUnitBaseService.Execute(_context, lstProductModelId, lstCountRelateUnitBase);


            clsProductModelStoreHouseReceipt ProductModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts
                .Where(x => x.ID == result.ProductModelStoreHouseReceiptId).FirstOrDefault();

            _context.SaveChanges();

            string strMessage = "Delete was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage//حذف با موفقیت انجام شد
            };
        }
        else
        {
            string strMessage = "The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage//رکورد یافت نشد
            };
        }
    }
}