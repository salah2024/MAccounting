using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.InsertProductModelStock;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Product;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.Store.ProductModelStock.Commands.InsertProductModelStock;

public class StoreInsertProductModelStockService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IStoreInsertProductModelStockService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;


    private bool CheckPMStockPS(List<Guid> lstPMSPropertySubPropertyId, List<Guid> lstRequestPS)
    {
        if (lstPMSPropertySubPropertyId.Count != lstRequestPS.Count)
        {
            return false;
        }
        foreach (var PMSPS in lstPMSPropertySubPropertyId)
        {
            bool blnCheck = false;
            foreach (var RequestPS in lstRequestPS)
            {
                if (PMSPS == RequestPS)
                {
                    blnCheck = true;
                    break;
                }
            }
            if (!blnCheck)
            {
                return false;
            }
        }
        return true;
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

    public ResultDto InsertProductModelStock(InsertProductModelStockDto request)
    {
        long lngCount = 0;
        foreach (var item in request.lstUnitValues)
        {
            lngCount += GetCountRelateUnitBase(request.ProductModelId, item.Value, item.UnitId);
        }

        List<clsProductModelStock> lstProductModelStocks =
            _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties).Where(x => x.ProductModelId == request.ProductModelId
                && (x.ProductDate == request.ProductDate && x.ExpireDate == request.ExpireDate) && x.StorehouseId == request.StorehouseId).ToList();

        clsProductModelStock? productModelStock = null;
        foreach (var item in lstProductModelStocks)
        {
            bool blnCheck =
                CheckPMStockPS(item.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                    request.lstPropertySubProperties);
            if (blnCheck)
            {
                productModelStock = item;
                break;
            }
        }
        Guid ProductModelStockId = new Guid();
        if (productModelStock == null)
        {
            ProductModelStockId = Guid.NewGuid();
            productModelStock = new clsProductModelStock
            {
                ID = ProductModelStockId,
                ProductModelId = request.ProductModelId,
                StockCount = lngCount,
                MainSellPrice = request.SellPrice,
                ProductDate = request.ProductDate,
                ExpireDate = request.ExpireDate,
                StorehouseId = request.StorehouseId,
            };
            _context.ProductModelStocks.Add(productModelStock);

            foreach (var item in request.lstPropertySubProperties)
            {
                clsProductModelStockPropertySubProperty productModelStockPropertySubProperty =
                    new clsProductModelStockPropertySubProperty
                    {
                        ProductModelStockId = ProductModelStockId,
                        PropertySubPropertyId = item
                    };
                _context.ProductModelStockPropertySubProperties.Add(productModelStockPropertySubProperty);
            }

            clsProductModelStockStoreSellPriceHistory productModelStockStoreSellPriceHistory = new clsProductModelStockStoreSellPriceHistory
            {
                ProductModelStockId = ProductModelStockId,
                StartDate = _now,
                IsActive = true,
                StoreSellPrice = request.SellPrice,
            };
            _context.ProductModelStockStoreSellPriceHistories.Add(productModelStockStoreSellPriceHistory);
        }
        else
        {
            ProductModelStockId = productModelStock.ID;
            productModelStock.StockCount += lngCount;

            if (productModelStock.MainSellPrice != request.SellPrice)
            {
                productModelStock.MainSellPrice = request.SellPrice;

                List<clsProductModelStockStoreSellPriceHistory> StockStoreSellPriceHistory =
                    _context.ProductModelStockStoreSellPriceHistories.ToList();

                foreach (var item in StockStoreSellPriceHistory)
                {
                    item.EndDate = _now;
                    item.IsActive = false;
                }

                clsProductModelStockStoreSellPriceHistory productModelStockStoreSellPriceHistory = new clsProductModelStockStoreSellPriceHistory
                {
                    ProductModelStockId = ProductModelStockId,
                    StartDate = _now,
                    IsActive = true,
                    StoreSellPrice = request.SellPrice,
                };
                _context.ProductModelStockStoreSellPriceHistories.Add(productModelStockStoreSellPriceHistory);
            }
        }


        clsProductModelStockHistory ProductModelStockHistory = new clsProductModelStockHistory
        {
            ProductModelStockId = ProductModelStockId,
            Count = lngCount,
            Type = ProductModelStockBuySellType.Buy,
            Confirm = true,
        };
        _context.ProductModelStockHistories.Add(ProductModelStockHistory);
        _context.SaveChanges();

        return new ResultDto
        {
            IsSuccess = true,
            Message = ConstantKeys.InsertDoneSuccessfully //"insert was done correctly"
        };
    }
}