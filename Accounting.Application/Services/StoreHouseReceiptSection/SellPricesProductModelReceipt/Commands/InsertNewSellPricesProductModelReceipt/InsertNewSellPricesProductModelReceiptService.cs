using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.InsertNewSellPricesProductModelReceipt;
using Accounting.Application.Services.Common.CheckPropertySubProperty;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Forms;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.InsertNewSellPricesProductModelReceipt;



public class InsertNewSellPricesProductModelReceiptService : IInsertNewSellPricesProductModelReceiptService
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public InsertNewSellPricesProductModelReceiptService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }

    //private bool CheckProductModelPropertySubproperty(List<Guid> lstPMSPropertySubPropertyId, List<Guid> lstRequestPS)
    //{
    //    if (lstPMSPropertySubPropertyId.Count != lstRequestPS.Count)
    //    {
    //        return false;
    //    }
    //    foreach (var PMSPS in lstPMSPropertySubPropertyId)
    //    {
    //        bool blnCheck = false;
    //        foreach (var RequestPS in lstRequestPS)
    //        {
    //            if (PMSPS == RequestPS)
    //            {
    //                blnCheck = true;
    //                break;
    //            }
    //        }
    //        if (!blnCheck)
    //        {
    //            return false;
    //        }
    //    }
    //    return true;
    //}

    public ResultDto<ResultInsertNewSellPricesProductModelReceiptDto> InsertNewSellPricesProductModelReceipt(InsertNewSellPricesProductModelReceiptFrm reqFrm, ResultGetTokenDto resultGetTokenDto)
    {
        DateTime _now = _dateTimeService.GetDateTimeNow();
        Guid gCurrentUserId = _httpContextAccessor.HttpContext.GetLoggedInUserId(); //Guid.Parse(resultGetTokenDto.UserId);
        clsProductModelStoreHouseReceipt productModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts.FirstOrDefault(x => x.ID == reqFrm.ProductModelStoreHouseReceiptId);
        if (productModelStoreHouseReceipt == null)
        {
            return new ResultDto<ResultInsertNewSellPricesProductModelReceiptDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = "the record not found",
                ListCount = 0
            };
        }

        List<Guid> lstProductModelStoreHouseReceiptPropertySubProperty =
            _context.ProductModelStoreHouseReceiptPropertySubProperties.Where(z => z.ProductModelStoreHouseReceiptId == reqFrm.ProductModelStoreHouseReceiptId).Select(x => x.PropertySubPropertyId).ToList();

        Guid gPMSId = new Guid();
        List<clsProductModelStock> lstproductModelStock = _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties)
            .Where(x => x.ProductModelId == productModelStoreHouseReceipt.ProductModelId
                        && x.ProductDate == productModelStoreHouseReceipt.ProductionDate
                        && x.ExpireDate == productModelStoreHouseReceipt.ExpireDate
                        && x.StorehouseId == productModelStoreHouseReceipt.StorehouseId
            //&& CheckProductModelPropertySubproperty(x.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
            //reqFrm.lstPropertySubProperties)
            ).ToList();
        clsProductModelStock ProductModelStock = null;
        if (lstproductModelStock.Count != 0)
        {
            foreach (var item in lstproductModelStock)
            {
                if (CheckPropertySubProperty.CheckProductModelPropertySubproperty(item.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                        lstProductModelStoreHouseReceiptPropertySubProperty))
                {
                    ProductModelStock = item;
                    break;
                }
            }
        }
        if (ProductModelStock == null)
        {
            gPMSId = Guid.NewGuid();
            clsProductModelStock productModelStock = new clsProductModelStock
            {
                ID = gPMSId,
                ProductDate = productModelStoreHouseReceipt.ProductionDate,
                ExpireDate = productModelStoreHouseReceipt.ExpireDate,
                MainSellPrice = 0,
                ProductModelId = productModelStoreHouseReceipt.ProductModelId,
                StorehouseId = productModelStoreHouseReceipt.StorehouseId,
                StockCount = 0,
                CreatorId = gCurrentUserId,
            };
            _context.ProductModelStocks.Add(productModelStock);

            foreach (var item in lstProductModelStoreHouseReceiptPropertySubProperty)
            {
                clsProductModelStockPropertySubProperty productModelStockPropertySubProperty = new clsProductModelStockPropertySubProperty
                {
                    ProductModelStockId = gPMSId,
                    PropertySubPropertyId = item,
                    CreatorId = gCurrentUserId,
                };
                _context.ProductModelStockPropertySubProperties.Add(productModelStockPropertySubProperty);
            }
        }
        else
            gPMSId = ProductModelStock.ID;

        clsSellPricesProductModelStock sellPriceProductModel = _context.SellPricesProductModelStocks.Where(x => x.ProductModelStockId == gPMSId
            //&& x.ProductDate == reqFrm.ProductDate
            //&& x.ExpireDate == reqFrm.ExpireDate
            && x.IsActive == true
            //&& CheckProductModelPropertySubproperty(x.SellPricesProductModelPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(), reqFrm.lstPropertySubProperties)
            && x.RangesSellPriceId == reqFrm.RangesSellPriceId
            && x.CurrencyTypeId == reqFrm.CurrencyTypeId
            && (reqFrm.CountryProvinceCityId != null ? x.CoPrCiId == reqFrm.CountryProvinceCityId : true
                && reqFrm.AreaId != null ? x.AreaId == reqFrm.AreaId : true
                && reqFrm.RouteId != null ? x.RouteId == reqFrm.RouteId : true)).FirstOrDefault();
        if (sellPriceProductModel != null)
        {
            sellPriceProductModel.EndDate = _now;
            sellPriceProductModel.IsActive = false;
            sellPriceProductModel.UpdateDateTime = _now;
            sellPriceProductModel.UpdaterId = gCurrentUserId;
        }
        clsSellPricesProductModelStock SellPricesProductModel = new clsSellPricesProductModelStock()
        {
            RangesSellPriceId = reqFrm.RangesSellPriceId,
            ProductModelStockId = gPMSId,
            //ProductDate = reqFrm.ProductDate,
            //ExpireDate = reqFrm.ExpireDate,
            Price = reqFrm.Price,
            CurrencyTypeId = reqFrm.CurrencyTypeId,
            RouteId = reqFrm.RouteId,
            AreaId = reqFrm.AreaId,
            CoPrCiId = reqFrm.CountryProvinceCityId,
            CreatorId = gCurrentUserId,
            StartDate = _now
        };
        _context.SellPricesProductModelStocks.Add(SellPricesProductModel);
        _context.SaveChanges();

        string strMessage = "insert was done correctly";
        return new ResultDto<ResultInsertNewSellPricesProductModelReceiptDto>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = new ResultInsertNewSellPricesProductModelReceiptDto()
            {
                SellPricesProductModelReceiptId = SellPricesProductModel.ID
            }
        };
    }
}