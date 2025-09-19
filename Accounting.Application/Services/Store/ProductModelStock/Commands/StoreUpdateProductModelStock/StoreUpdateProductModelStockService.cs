using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.ProductModelStock.Commands.StoreUpdateProductModelStock;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Product;

namespace Accounting.Application.Services.Store.ProductModelStock.Commands.StoreUpdateProductModelStock;

public class StoreUpdateProductModelStockService : IStoreUpdateProductModelStockService
{
    private IDataBaseContext _context;
    public StoreUpdateProductModelStockService(IDataBaseContext context)
    {
        _context = context;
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
    public ResultDto UpdateProductModelStock(UpdateProductModelStockDto request)
    {
        clsProductModelStock ProductModelStock = _context.ProductModelStocks.Where(x => x.ID == request.ProductModelStockId).FirstOrDefault();
        long lngCount = 0;
        foreach (var item in request.lstUnitValues)
        {
            lngCount += GetCountRelateUnitBase(ProductModelStock.ProductModelId, item.Value, item.UnitId);
        }
        if (ProductModelStock.StockCount != lngCount)
        {
            List<clsProductModelStockHistory> lstProductModelStockHistory =
                _context.ProductModelStockHistories.Where(x => x.ProductModelStockId == ProductModelStock.ID).ToList();
            foreach (var PMSH in lstProductModelStockHistory)
            {
                PMSH.IsDeleted = true;
                PMSH.RemoveDateTime = DateTime.Now;
            }
            clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
            {
                ProductModelStockId = ProductModelStock.ID,
                Count = lngCount,
            };
            _context.ProductModelStockHistories.Add(productModelStockHistory);
        }

        List<clsProductModelStockPropertySubProperty> lstProductModelStockPropertySubProperty =
            _context.ProductModelStockPropertySubProperties.Where(x => x.ProductModelStockId == ProductModelStock.ID).ToList();
        foreach (var PMSPS in lstProductModelStockPropertySubProperty)
        {
            PMSPS.IsDeleted = true;
            PMSPS.RemoveDateTime = DateTime.Now;
        }
        foreach (var PS in request.lstPropertySubProperties)
        {
            clsProductModelStockPropertySubProperty productModelStockPropertySubProperty =
                new clsProductModelStockPropertySubProperty
                {
                    ProductModelStockId = ProductModelStock.ID,
                    PropertySubPropertyId = PS
                };
            _context.ProductModelStockPropertySubProperties.Add(productModelStockPropertySubProperty);
        }

        clsProductModelStockStoreSellPriceHistory productModelStockStoreSellPriceHistory =
            _context.ProductModelStockStoreSellPriceHistories.Where(x => x.ProductModelStockId == ProductModelStock.ID
                                                                         && x.IsActive == true).FirstOrDefault();
        if (productModelStockStoreSellPriceHistory.StoreSellPrice!=request.SellPrice)
        {
            productModelStockStoreSellPriceHistory.EndDate = DateTime.Now;
            productModelStockStoreSellPriceHistory.IsActive = false;
            clsProductModelStockStoreSellPriceHistory PMSSPH = new clsProductModelStockStoreSellPriceHistory
            {
                ProductModelStockId = ProductModelStock.ID,
                StoreSellPrice = request.SellPrice,
                StartDate = DateTime.Now,
                IsActive = true
            };
            _context.ProductModelStockStoreSellPriceHistories.Add(PMSSPH);
        }

        ProductModelStock.ProductDate = request.ProductDate;
        ProductModelStock.ExpireDate = request.ExpireDate;
        ProductModelStock.MainSellPrice = request.SellPrice;
        ProductModelStock.StockCount = lngCount;
        ProductModelStock.StorehouseId = request.StorehouseId;
        ProductModelStock.UpdateDateTime = DateTime.Now;
        _context.SaveChanges();

        return new ResultDto
        {
            IsSuccess = true,
            Message = "update was done correctly"
        };
    }
}

public class UpdateProductModelStockDto
{
    public Guid ProductModelStockId { get; set; }
    public Guid StorehouseId { get; set; }
    public DateTime? ProductDate { get; set; }
    public DateTime? ExpireDate { get; set; }
    public decimal SellPrice { get; set; }
    public List<UnitValueProductModelStockForUpdateDto> lstUnitValues { get; set; }
    public List<Guid> lstPropertySubProperties { get; set; }
}

public class UnitValueProductModelStockForUpdateDto
{
    public Guid UnitId { get; set; }
    public long Value { get; set; }
}