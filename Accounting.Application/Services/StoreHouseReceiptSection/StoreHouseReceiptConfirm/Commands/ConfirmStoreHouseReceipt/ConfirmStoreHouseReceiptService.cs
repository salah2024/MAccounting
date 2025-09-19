using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptConfirm.Commands;
using Accounting.Application.Services.Common.CheckPropertySubProperty;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Product;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptConfirm.Commands.ConfirmStoreHouseReceipt;

public class ConfirmStoreHouseReceiptService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IConfirmStoreHouseReceiptService
{
    private IDataBaseContext _context = context;
    private readonly Guid gCurrentUserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    //private long GetListOfProductModelStoreHouseReceiptValues(Guid ProductModelStoreHouseReceiptId)
    //{
    //    List<GetAllCountRelateUnitBaseForPMSHRVDto> lstProductModelStoreHouseReceiptValues =
    //        _context.ProductModelStoreHouseReceiptValuess.Include(x => x.ProductModelStoreHouseReceipt)
    //            .Where(x => x.ProductModelStoreHouseReceiptId == ProductModelStoreHouseReceiptId).AsEnumerable()
    //            .Select(x => new GetAllCountRelateUnitBaseForPMSHRVDto()
    //            {
    //                CountRelateUnitBase = GetCountRelateUnitBase(x.ProductModelStoreHouseReceipt.ProductModelId, x.Count, x.ProductUnitId)
    //            }).ToList();

    //    long lngAllCountRelateUnitBase = 0;
    //    foreach (var item in lstProductModelStoreHouseReceiptValues)
    //    {
    //        lngAllCountRelateUnitBase += item.CountRelateUnitBase;
    //    }
    //    return lngAllCountRelateUnitBase;
    //}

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

    private decimal CalculateAveragePrice(decimal dCurrentPrice)
    {
        int intCount = _context.ProductModelStockHistories.Count();
        decimal dBuyPrice = _context.ProductModelStockHistories.Sum(x => x.BuyPrice);
        decimal dAll = dBuyPrice + dCurrentPrice;
        decimal dAvg = dAll / (intCount + 1);
        return dAvg;
    }

    public ResultDto ConfirmStoreHouseReceipt(RequestConfirmStoreHouseReceiptDto reqFrm)
    {
        //try
        //{
        var qryProductModelInStoreHouseReceipt = _context.ProductModelStoreHouseReceipts
            .Include(x => x.StoreHouseReceipt).Where(x => x.StoreHouseReceiptId == reqFrm.StoreHouseReceiptId)
            .Select(PMSHR => new ProductModelInStoreHouseReceiptDto
            {
                Id = PMSHR.ID,
                ProductModelId = PMSHR.ProductModelId,
                ProductModelPrice = PMSHR.MainSellPrice,
                ProductDate = PMSHR.ProductionDate,
                ExpireDate = PMSHR.ExpireDate,
                StorehouseId = PMSHR.StorehouseId,
                AllCount = PMSHR.AllCount,
                MainSellPrice = PMSHR.MainSellPrice,
                BuyPrice = PMSHR.BuyPrice,
                //lstStorehouseCount = PMSHR.ProductModelStoreHouseReceiptValueses.Select(PMSRV => new StorehouseCountDto
                //{
                //    //StorehouseId = PMSRV.StorehouseId,
                //    Count = PMSRV.Count,
                //    ProductUnitId = PMSRV.ProductUnitId,
                //}).ToList(),
                lstPropertySubPropertyIds = PMSHR.ProductModelStoreHouseReceiptPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
            }).AsEnumerable().Select(PMSHR => new ProductModelInStoreHouseReceiptDto
            {
                ProductModelId = PMSHR.ProductModelId,
                ProductModelPrice = PMSHR.ProductModelPrice,
                ProductDate = PMSHR.ProductDate,
                ExpireDate = PMSHR.ExpireDate,
                StorehouseId = PMSHR.StorehouseId,
                AllCount = PMSHR.AllCount,
                MainSellPrice = PMSHR.MainSellPrice,
                BuyPrice = PMSHR.BuyPrice,
                //lstStorehouseCount = PMSHR.lstStorehouseCount.Select(xx => new StorehouseCountDto
                //{
                //    //StorehouseId = xx.StorehouseId,
                //    Count = xx.Count,
                //    ProductUnitId = xx.ProductUnitId,
                //    CountRelateUnitBase = GetCountRelateUnitBase(PMSHR.ProductModelId, xx.Count, xx.ProductUnitId)
                //}).ToList(),
                lstPropertySubPropertyIds = PMSHR.lstPropertySubPropertyIds,
                //BuyCount = GetListOfProductModelStoreHouseReceiptValues(PMSHR.Id)
            }).ToList();

        var ProductModelInStoreHouseReceipt = qryProductModelInStoreHouseReceipt.ToList();
        List<Guid> lstProductModelIds = ProductModelInStoreHouseReceipt.Select(x => x.ProductModelId).ToList();

        List<clsProductModelStock> lstPMS = _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties).Where(x => lstProductModelIds.Contains(x.ProductModelId)).ToList();

        foreach (var PMStoreHouseReceipt in ProductModelInStoreHouseReceipt)
        {
            bool blnFindProductInStock = false;
            //بررسی اینکه قبلا این محصول در استوک درج شده است یا نه
            if (lstPMS != null)
            {
                foreach (var ProductModelSTock in lstPMS)
                {
                    if (PMStoreHouseReceipt.ProductModelId == ProductModelSTock.ProductModelId
                         && PMStoreHouseReceipt.ProductDate == ProductModelSTock.ProductDate
                         && PMStoreHouseReceipt.ExpireDate == ProductModelSTock.ExpireDate
                         && PMStoreHouseReceipt.StorehouseId == ProductModelSTock.StorehouseId
                         && PMStoreHouseReceipt.BuyPrice == ProductModelSTock.BuyPrice
                         && CheckPropertySubProperty.CheckProductModelPropertySubproperty(
                             PMStoreHouseReceipt.lstPropertySubPropertyIds,
                             ProductModelSTock.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList()))
                    {
                        blnFindProductInStock = true;
                        List<clsProductModelStockHistory> lstPMSHistories = _context.ProductModelStockHistories.Where(x => x.ProductModelStockId == ProductModelSTock.ID).ToList();
                        bool blnCheckIsPMInHistory = lstPMSHistories.Any(x => x.SourceId == PMStoreHouseReceipt.Id);
                        //اگر قبلا درج شده باشد نیازی به درج مجدد تعداد در تاریخچه نمی باشد
                        if (!blnCheckIsPMInHistory)
                        {
                            clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory()
                            {
                                ProductModelStockId = ProductModelSTock.ID,
                                Count = PMStoreHouseReceipt.AllCount,
                                Confirm = true,
                                Type = ProductModelStockBuySellType.Buy,
                                CreatorId = gCurrentUserId,
                                InsertDateTime = _now,
                                SourceId = PMStoreHouseReceipt.Id,
                                BuyPrice = PMStoreHouseReceipt.BuyPrice
                            };
                            _context.ProductModelStockHistories.Add(productModelStockHistory);

                            ProductModelSTock.MainSellPrice = PMStoreHouseReceipt.MainSellPrice;
                            //لیفو آخرین قیمت خرید میباشد پس هر بار محصولی به استوک اضافه میشود، قیمت لیفو نیز تغییر میابد
                            //ولی فیفو فقط اولین بار که محصولی به استوک اضافه میشود درج میگردد
                            //میانگین هم هر بار محصولی اضافه میشود، بایستی دوباره میانگین آن محاسبه گردد
                            ProductModelSTock.LIFOPrice = PMStoreHouseReceipt.BuyPrice;
                            ProductModelSTock.AVGPrice = CalculateAveragePrice(PMStoreHouseReceipt.BuyPrice);
                            ProductModelSTock.BuyPrice = PMStoreHouseReceipt.BuyPrice;
                            //ProductModelSTock.BuyPriceInBaseCurrency = dBuyPriceInBaseCurrency;

                            ProductModelSTock.StockCount += PMStoreHouseReceipt.AllCount;
                            ProductModelSTock.UpdaterId = gCurrentUserId;
                            ProductModelSTock.UpdateDateTime = _now;
                            break;
                        }
                    }
                }
            }
            //اگر درج نشده باشد بایستی در استوک درج گردد
            if (!blnFindProductInStock)
            {
                Guid gPMSId = Guid.NewGuid();
                clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory()
                {
                    ProductModelStockId = gPMSId,
                    Count = PMStoreHouseReceipt.AllCount,
                    Confirm = true,
                    Type = ProductModelStockBuySellType.Buy,
                    CreatorId = gCurrentUserId,
                    InsertDateTime = _now,
                    SourceId = PMStoreHouseReceipt.Id,
                    BuyPrice = PMStoreHouseReceipt.BuyPrice
                };
                _context.ProductModelStockHistories.Add(productModelStockHistory);

                clsProductModelStock productModelStock = new clsProductModelStock
                {
                    ID = gPMSId,
                    ProductDate = PMStoreHouseReceipt.ProductDate,
                    ExpireDate = PMStoreHouseReceipt.ExpireDate,
                    MainSellPrice = PMStoreHouseReceipt.MainSellPrice,
                    ProductModelId = PMStoreHouseReceipt.ProductModelId,
                    StorehouseId = PMStoreHouseReceipt.StorehouseId,
                    StockCount = PMStoreHouseReceipt.AllCount,
                    CreatorId = gCurrentUserId,
                    InsertDateTime = _now,
                    //لیفو آخرین قیمت خرید میباشد پس هر بار محصولی به استوک اضافه میشود، قیمت لیفو نیز تغییر میابد
                    //ولی فیفو فقط اولین بار که محصولی به استوک اضافه میشود درج میگردد
                    //میانگین هم هر بار محصولی اضافه میشود، بایستی دوباره میانگین آن محاسبه گردد
                    LIFOPrice = PMStoreHouseReceipt.BuyPrice,
                    FIFOPrice = PMStoreHouseReceipt.BuyPrice,
                    AVGPrice = PMStoreHouseReceipt.BuyPrice,
                    BuyPrice = PMStoreHouseReceipt.BuyPrice
                };
                _context.ProductModelStocks.Add(productModelStock);

                List<Guid> lstProductModelStoreHouseReceiptPropertySubProperty =
                            PMStoreHouseReceipt.lstPropertySubPropertyIds;

                foreach (var item in lstProductModelStoreHouseReceiptPropertySubProperty)
                {
                    clsProductModelStockPropertySubProperty productModelStockPropertySubProperty = new clsProductModelStockPropertySubProperty
                    {
                        ProductModelStockId = gPMSId,
                        PropertySubPropertyId = item,
                        CreatorId = gCurrentUserId,
                        InsertDateTime = _now
                    };
                    _context.ProductModelStockPropertySubProperties.Add(productModelStockPropertySubProperty);
                }
            }
        }

        //var lstProductModelStocks = _context.ProductModelStocks.ToList();
        //if (lstProductModelStocks.Count == 0)
        //{
        //    Guid productModelStockId = new Guid();
        //    foreach (var item in ProductModelInStoreHouseReceipt)
        //    {
        //        productModelStockId = Guid.NewGuid();
        //        foreach (var StorehouseCount in item.lstStorehouseCount)
        //        {
        //            clsProductModelStock productModelStock = new clsProductModelStock
        //            {
        //                ID = productModelStockId,
        //                ProductModelId = item.ProductModelId,
        //                //MainSellPrice = item.ProductModelPrice,
        //                ProductDate = item.ProductDate,
        //                ExpireDate = item.ExpireDate,
        //                StorehouseId = item.StorehouseId,
        //            };
        //            _context.ProductModelStocks.Add(productModelStock);

        //            clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
        //            {
        //                ProductModelStockId = productModelStockId,
        //                Count = StorehouseCount.CountRelateUnitBase,
        //                Confirm = true,
        //                Type = 1
        //            };
        //            _context.ProductModelStockHistories.Add(productModelStockHistory);

        //            foreach (var item1 in item.lstPropertySubPropertyIds)
        //            {
        //                clsProductModelStockPropertySubProperty productModelStockPropertySubProperty = new clsProductModelStockPropertySubProperty
        //                {
        //                    ProductModelStockId = productModelStockId,
        //                    PropertySubPropertyId = item1
        //                };
        //                _context.ProductModelStockPropertySubProperties.Add(productModelStockPropertySubProperty);
        //            }
        //        }
        //    }
        //}
        //else
        //{
        //    foreach (var item in ProductModelInStoreHouseReceipt)
        //    {
        //        foreach (var PMS in lstProductModelStocks)
        //        {
        //            if (PMS.ProductModelId == item.ProductModelId &&
        //                PMS.ProductDate == item.ProductDate &&
        //                PMS.ExpireDate == item.ExpireDate &&
        //                PMS.StorehouseId == item.StorehouseId &&
        //                PMS.ProductModelStockPropertySubProperties == item.lstPropertySubPropertyIds)
        //            {
        //                foreach (var StorehouseCount in item.lstStorehouseCount)
        //                {
        //                    Guid productModelStockId = new Guid();
        //                    bool blnCheck = false;
        //                    //if (StorehouseCount.StorehouseId == PMS.StorehouseId)
        //                    //{
        //                    productModelStockId = PMS.ID;
        //                    clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
        //                    {
        //                        ProductModelStockId = productModelStockId,
        //                        Count = StorehouseCount.CountRelateUnitBase,
        //                        Confirm = true,
        //                        Type = 1
        //                    };
        //                    _context.ProductModelStockHistories.Add(productModelStockHistory);
        //                    blnCheck = true;
        //                    //break;
        //                    //}

        //                    if (!blnCheck)
        //                    {
        //                        productModelStockId = Guid.NewGuid();
        //                        clsProductModelStock productModelStock = new clsProductModelStock
        //                        {
        //                            ID = productModelStockId,
        //                            ProductModelId = item.ProductModelId,
        //                            //MainSellPrice = item.ProductModelPrice,
        //                            ProductDate = item.ProductDate,
        //                            ExpireDate = item.ExpireDate,
        //                            StorehouseId = item.StorehouseId,
        //                        };
        //                        _context.ProductModelStocks.Add(productModelStock);

        //                        productModelStockHistory = new clsProductModelStockHistory
        //                        {
        //                            ProductModelStockId = productModelStockId,
        //                            Count = StorehouseCount.CountRelateUnitBase,
        //                            Confirm = true,
        //                            Type = 1
        //                        };
        //                        _context.ProductModelStockHistories.Add(productModelStockHistory);

        //                        foreach (var item1 in item.lstPropertySubPropertyIds)
        //                        {
        //                            clsProductModelStockPropertySubProperty productModelStockPropertySubProperty = new clsProductModelStockPropertySubProperty
        //                            {
        //                                ProductModelStockId = productModelStockId,
        //                                PropertySubPropertyId = item1
        //                            };
        //                            _context.ProductModelStockPropertySubProperties.Add(productModelStockPropertySubProperty);
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}


        _context.SaveChanges();

        string strMessage = ConstantKeys.ConfirmIsSuccess; //"Confirm is successful";
        return new ResultDto()
        {
            IsSuccess = true,
            Message = strMessage
        };
        //}
        //catch (Exception ex)
        //{
        //    LoggedSave loggedSave = new LoggedSave(_appLogService);
        //    string strMessage = "An error occurred while inserting";
        //    Guid UserId = new Guid();
        //    LoggPropertyDto loggProperty = new LoggPropertyDto
        //    {
        //        Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
        //        Message = ex.Message,
        //        Logger = UserId.ToString(),
        //        logLevel = LogLevel.Error,
        //        ApplicationName = "Error"
        //    };
        //    loggedSave.LoggedSaveMethod(loggProperty);
        //    return new ResultDto()
        //    {
        //        IsSuccess = false,
        //        Message = strMessage
        //    };
        //}
    }
}