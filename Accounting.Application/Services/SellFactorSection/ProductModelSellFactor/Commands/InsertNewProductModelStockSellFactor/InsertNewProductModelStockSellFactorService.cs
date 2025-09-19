using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Commands.InsertNewProductModelSellFactor;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.SellFactorSection.Common;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Forms;
using Accounting.Application.Services.SellFactorSection.SellFactor.Common;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.InsertNewProductModelStockSellFactor;

public class InsertNewProductModelStockSellFactorService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService) : IInsertNewProductModelStockSellFactorService
{
    private readonly IDataBaseContext _context = context;
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    //محاسبه مالیات در فاکتور، بعد از اعمال تخفیف باشد؟
    //Should the tax calculation on the Factor be after applying discount
    private bool? blnAnswerBoolTCFAD = context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    public async Task<ResultDto<ResultInsertNewProductModelStockSellFactorDto>> InsertNewProductModelStockSellFactor(InsertNewProductModelSellFactorFrm request)
    {
        var result = new ResultDto<ResultInsertNewProductModelStockSellFactorDto>
        {
            Data = new ResultInsertNewProductModelStockSellFactorDto()
        };

        clsProductModelStock? ProductModelStock = await _context.ProductModelStocks.FirstOrDefaultAsync(x => x.ID == request.ProductModelStockId);
        if (ProductModelStock == null)
        {
            result.Message = "Stock Not Found";
            return result;
        }

        //string MessageForExistPrize = "";
        var sellFactor = await _context.SellFactors.Include(x => x.OffOnSellFactorType).Include(x => x.OffTypeSellFactorOnCircular)
                                                   .Include(x => x.SellFactorOtherCurrencies).ThenInclude(x => x.CurrencyType)
                                                   .Where(x => x.ID == request.SellFactorId).FirstOrDefaultAsync();
        // بررسی وجود فاکتور
        if (sellFactor is null)
        {
            result.Message = ConstantKeys.RecordNotFound; // SellFactor Not Found
            return result;
        }

        //var getAllProductUnitId = _context.ProductModelUnits.Where(p => p.ProductModelId == request.ProductModelId)
        //    .OrderByDescending(x => x.Level)
        //    .Select(item => new GetAllProductModelUnitsForInsertNewProductModelSellFactorDto()
        //    {
        //        UnitId = item.UnitId,
        //        Count = item.Count
        //    }).ToList();
        //var count = request.Count; 

        //ConvertRequestCountToCount(getAllProductUnitId, request.Count);

        // var getSellsCurrentProductModel = _context.ProductModelStockSellFactors.Where(x=>)

        //var chekProductModel = CheckProductModel(request.ProductModelId);

        var strExtraMessage = "";
        // اگر فاکتور تایید شده بود
        if (sellFactor.Confirm ?? false)
        {
            result.Message = ConstantKeys.RecordConfirmed;
            return result;
        }

        var lstPMStockHistory = _context.ProductModelStockHistories
            .Where(x => x.ProductModelStockId == request.ProductModelStockId && x.Confirm)
            .ToList();
        long lngBuy = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Buy).Sum(x => x.Count);
        long lngSell = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Sell).Sum(x => x.Count);

        lngSell += request.Count;
        long AllExistCount = lngBuy - lngSell;

        //بررسی اینکه امکان فروش منفی وجود دارد یا خیر؟
        //در صورت امکان وجود فروش منفی فاکتور با تعداد منفی ثبت میشود،
        //تعداد محصولات ناموجود در پیش فاکتوری برای بعد بایستی ثبت گردد
        bool? blnAnswerValue = null;
        clsSetting? setting = _context.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "NegativeSell".ToUpper());
        if (setting != null)
        {
            blnAnswerValue = setting.AnswerBool;
        }
        var blnAnswerValue1 = blnAnswerValue ?? false;

        ////تعداد موجودی انبار کمتر از تعداد درخواستی می باشد
        if (AllExistCount < 0)
        {
            if (!blnAnswerValue1)
            {
                return new ResultDto<ResultInsertNewProductModelStockSellFactorDto>
                {
                    IsSuccess = false,
                    Message = ConstantKeys.CountGreaterThanExist //"Count of request product greater than exist in Storehouse"
                };
            }
            else
            {
                strExtraMessage += ConstantKeys.CountGreaterThanExist;
            }
        }


        ////بررسی فاکتورهای باز
        long sumCountPMStockSF = _context.ProductModelStockSellFactors.Where(x => x.ProductModelStockId == request.ProductModelStockId && x.Confirm != true).Sum(x => x.Count);
        long AllExistCountWithoutOpenFactor = AllExistCount - sumCountPMStockSF;
        //موجودی انبار اگر از فاکتورهای باز کم شود کمتر از صفر میشود
        if (AllExistCountWithoutOpenFactor < 0)
        {
            if (!blnAnswerValue1)
            {
                return new ResultDto<ResultInsertNewProductModelStockSellFactorDto>
                {
                    IsSuccess = false,
                    Message = ConstantKeys.CountWithOpenFactorGreaterThanExist //"Count of request product with open factor greater than exist in Storehouse"
                };
            }
            else
            {
                if (strExtraMessage == "")
                    strExtraMessage += ConstantKeys.CountWithOpenFactorGreaterThanExist;
            }
        }

        //List<Guid> lstPMStockSFStockIds = lstPMStockSF.Select(x => x.ProductModelStockId).ToList();
        //List<clsProductModelStock> lstPMStocks = _context.ProductModelStocks.Where(x => lstPMStockSFStockIds.Contains(x.ID)).ToList();
        //List<clsProductModelStockSellFactor> lstProductModelStockSellFactor = _context.ProductModelStockSellFactors.Where(x => lstPMStocks.Select(x => x.ID).Contains(x.ProductModelStockId)).ToList();
        //List<clsProductModelStockSellFactor> currentPMSSF =
        //lstProductModelStockSellFactor.Where(x => x.ProductModelStockId == PMStockSF.ProductModelStockId).ToList();
        //long lngSumOpenFactor = currentPMSSF.Sum(x => x.Count);

        //اعمال و دریافت بخشنامه روی مدل محصول جاری
        //RequestSetPMCircularInSellFactorDto requestSetPMCircularInSellFactor = new RequestSetPMCircularInSellFactorDto
        //{
        //    Count = request.Count,
        //    ProductModelStockId = request.ProductModelStockId,
        //    SellPrice = request.SellPrice,
        //    SellFactorId=request.SellFactorId
        //};
        //SetPMCircularInSellFactorDto PMCircularInSellFactor = await SetPMCircularInSellFactorService.SetPMCircularInSellFactor(requestSetPMCircularInSellFactor, _context, _dateTimeService, _now, _userId);
        //MessageForExistPrize = PMCircularInSellFactor.MessageForExistPrize;
        //decimal OffOnCircular = PMCircularInSellFactor.OffOnCircular != null ? PMCircularInSellFactor.OffOnCircular.Value : 0;
        //Guid? OffTypeOnCircularId = PMCircularInSellFactor.OffTypeOnCircularId;
        ////////////////////////////////////



        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        List<clsBaseInfo> lstBaseInfoAll = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
        clsBaseInfo BaseInfo1 = lstBaseInfoAll.First(x => x.ID == CurrentCurrencyId);
        string FromCurrency = BaseInfo1.Name;
        string ToCurrency = lstBaseInfoAll.First(x => x.ID == request.OtherCurrencyId).Name;

        //در صورتی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
        bool blnIsDoneCurrencyRound = false;
        bool blnIsDoneCurrencyChanged = false;

        if (FromCurrency.ToLower() != ToCurrency.ToLower())
        {
            blnIsDoneCurrencyChanged = true;
        }

        if (FromCurrency.ToLower() == "rial")
        {
            blnIsDoneCurrencyRound = true;
        }

        clsSellFactorOtherCurrency? sellFactorOtherCurrency = null;
        CurrencyEnum enumFromCurrency = CurrencyEnum.Rial;
        CurrencyEnum enumToCurrency = CurrencyEnum.Rial;

        if (sellFactor != null)
        {
            sellFactorOtherCurrency = sellFactor.SellFactorOtherCurrencies.FirstOrDefault();
            if (sellFactorOtherCurrency != null)
            {
                if (request.OtherCurrencyId != sellFactorOtherCurrency.CurrencyTypeId)
                {
                    return new ResultDto<ResultInsertNewProductModelStockSellFactorDto>
                    {
                        IsSuccess = false,
                        Message = "Currency Sended Not Set With SellFactor Currency",
                    };
                }
            }

        }

        if (ToCurrency != "")
        {
            if (ToCurrency.ToLower() != "rial")
            {
                blnIsDoneCurrencyRound = false;
            }
            else if (ToCurrency.ToLower() == "rial")
            {
                blnIsDoneCurrencyRound = true;
            }
        }
        else
        {
            if (FromCurrency.ToLower() != "rial")
            {
                blnIsDoneCurrencyRound = false;
            }
            else if (FromCurrency.ToLower() == "rial")
            {
                blnIsDoneCurrencyRound = true;
            }
        }

        switch (FromCurrency.ToLower())
        {
            case "rial":
                enumFromCurrency = CurrencyEnum.Rial;
                break;
            case "dolar":
                enumFromCurrency = CurrencyEnum.Dolar;
                break;
            case "$":
                enumFromCurrency = CurrencyEnum.Dolar;
                break;
            case "dinar":
                enumFromCurrency = CurrencyEnum.Dinar;
                break;
            case "euro":
                enumFromCurrency = CurrencyEnum.Euro;
                break;
            case "pond":
                enumFromCurrency = CurrencyEnum.Pond;
                break;
            default:
                break;
        }


        switch (ToCurrency.ToLower())
        {
            case "rial":
                enumToCurrency = CurrencyEnum.Rial;
                break;
            case "dolar":
                enumToCurrency = CurrencyEnum.Dolar;
                break;
            case "$":
                enumToCurrency = CurrencyEnum.Dolar;
                break;
            case "dinar":
                enumToCurrency = CurrencyEnum.Dinar;
                break;
            case "euro":
                enumToCurrency = CurrencyEnum.Euro;
                break;
            case "pond":
                enumToCurrency = CurrencyEnum.Pond;
                break;
            default:
                break;
        }

        clsBaseInfo? OffType = lstBaseInfoAll.FirstOrDefault(x => x.ID == request.OffTypeId);
        string OffTypeName = "";
        if (OffType != null)
        {
            OffTypeName = OffType.Name;
        }

        clsBaseInfo? VisitorPoorsantType = lstBaseInfoAll.FirstOrDefault(x => x.ID == request.VisitorPoorsantTypeId);
        string VisitorPoorsantTypeName = "";
        if (VisitorPoorsantType != null)
        {
            VisitorPoorsantTypeName = VisitorPoorsantType.Name;
        }


        decimal SellPriceInBaseCurrency = 0;
        decimal OffInBaseCurrency = 0;
        decimal OffOnCircularInBaseCurrency = 0;
        decimal VisitorPoorsantInBaseCurrency = 0;

        clsCurrencyConversionRate? currencyConversionRate = null;
        if (blnIsDoneCurrencyChanged)
        {
            currencyConversionRate = _context.CurrencyConversionRates.FirstOrDefault(x => x.IsActive == true && x.FromCurrency == enumFromCurrency && x.ToCurrency == enumToCurrency);
            if (currencyConversionRate != null)
            {
                ///در صورتی که نوع تخفیف درصد باشد دیگر نیازی به محاسبه بر حسب ارز جاری سیستم نمیباشد
                if (OffTypeName != "%")
                    OffInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.Off);
                else
                    OffInBaseCurrency = request.Off;

                OffOnCircularInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, 0);
                SellPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.SellPrice);

                if (VisitorPoorsantTypeName != "%")
                    VisitorPoorsantInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.VisitorPoorsant);
                else
                    VisitorPoorsantInBaseCurrency = request.VisitorPoorsant;
            }
        }

        RequestProductModelSellFactorOperationsDto requestForOperations = new RequestProductModelSellFactorOperationsDto
        {
            Count = request.Count,
            HasTaxAndToll = request.HasTaxAndToll,
            Off = request.Off,
            OffOnCircular = 0,
            OffTypeName = OffTypeName,
            OffTypeOnCircularName = "%",
            SellPrice = request.SellPrice,
        };

        decimal AllPriceProductModel = ProductModelSellFactorOperations.GetFinalPrice(_context, requestForOperations, blnIsDoneCurrencyRound, blnAnswerBoolTCFAD);

        decimal AllPriceProductModelInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, AllPriceProductModel);

        //محاسبه مالیات جهت درج
        decimal TaxAndTollCalculated = CalculateTollAndTaxForProductModelSellFactor.CalculateTollAndTax(new CalculateTollAndTaxForProductModelSellFactorDto
        {
            SellPrice = request.SellPrice,
            HasTaxAndToll = request.HasTaxAndToll,
            Off = request.Off,
            OffTypeName = OffTypeName,
            OffOnCircular = 0,
            OffTypeOnCircularName = "%",
            Count = request.Count,
            blnAnswerBool = blnAnswerBoolTCFAD
        });
        decimal TaxAndTollCalculatedInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, TaxAndTollCalculated);

        //محاسبه تخفیف جهت درج
        decimal OffCalculated = CalculateOffForProductModelSellFactor.CalculateOff(new CalculateTollAndTaxForProductModelSellFactorDto
        {
            SellPrice = request.SellPrice,
            HasTaxAndToll = request.HasTaxAndToll,
            Off = request.Off,
            OffTypeName = OffTypeName,
            OffOnCircular = 0,
            OffTypeOnCircularName = "%",
            Count = request.Count,
            blnAnswerBool = blnAnswerBoolTCFAD
        });
        decimal OffCalculatedInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, OffCalculated);

        decimal dProfit = request.Count * (request.SellPrice - ProductModelStock.BuyPrice);
        if (dProfit < 0)
        {
            result.Message = "Profit is less of zero";
            return result;
        }
        decimal dProfitInBaseCurrency = 0;
        if (dProfit > 0)
            dProfitInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, dProfit);

        Guid productModelSellFactorId = Guid.NewGuid();
        clsProductModelStockSellFactor productModelSellFactor = new clsProductModelStockSellFactor()
        {
            ID = productModelSellFactorId,
            SellFactorId = request.SellFactorId,
            ProductModelStockId = request.ProductModelStockId,
            Off = request.Off,
            OffInBaseCurrency = OffInBaseCurrency,
            OffTypeId = request.OffTypeId,
            OffOnCircular = 0,
            OffOnCircularInBaseCurrency = 0,
            OffCalculated = OffCalculated,
            OffCalculatedInBaseCurrency = OffCalculatedInBaseCurrency,
            OffTypeOnCircularId = null,
            SellPrice = request.SellPrice,
            SellPriceInBaseCurrency = SellPriceInBaseCurrency,
            VisitorPoorsant = request.VisitorPoorsant,
            VisitorPoorsantInBaseCurrency = VisitorPoorsantInBaseCurrency,
            VisitorPoorsantTypeId = request.VisitorPoorsantTypeId,
            Count = request.Count,
            HasTaxAndToll = request.HasTaxAndToll,
            TaxAndTollCalculated = TaxAndTollCalculated,
            TaxAndTollCalculatedInBaseCurrency = TaxAndTollCalculatedInBaseCurrency,
            review = 1,
            AllPrice = AllPriceProductModel,
            AllPriceInBaseCurrency = AllPriceProductModelInBaseCurrency,
            Profit = dProfit,
            ProfitInBaseCurrency = dProfitInBaseCurrency
            //SellFactorReviewNumber = currentSellFactor.review
            //ProductionDate = request.ProductionDate,
            //ExpireDate = request.ExpireDate,
            //StorehouseId = request.StorehouseId
        };
        _context.ProductModelStockSellFactors.Add(productModelSellFactor);
        await _context.SaveChangesAsync();



        if (sellFactor != null)
        {
            decimal? AllFinalPrice = 0;
            long AllCount = 0;

            AllFinalPrice = SellFactorOperations.GetFinalPrice(_context, request.SellFactorId, sellFactor.OffOnSellFactor,
                sellFactor.OffOnSellFactorType.Name, sellFactor.OffSellFactorOnCircular,
                sellFactor.OffTypeSellFactorOnCircular != null ? sellFactor.OffTypeSellFactorOnCircular.Name : "", blnAnswerBoolTCFAD, blnIsDoneCurrencyRound).FinalPriceWithOff;
            AllCount = SellFactorOperations.GetAllCount(_context, request.SellFactorId);
            decimal AllFinalPriceInBaseCurrency = 0;
            if (currencyConversionRate != null)
            {
                AllFinalPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPrice);
            }

            sellFactor.AllPrice = AllFinalPrice;
            sellFactor.AllPriceInBaseCurrency = AllFinalPriceInBaseCurrency;
            sellFactor.AllCount = AllCount;
        }


        //string[] PropertySubPropertyIds = request.PropertySubPropertyId.Split(',');
        //for (int i = 0; i <= PropertySubPropertyIds.Length - 1; i++)
        //{
        //    clsProductModelSellFactorPropertySubProperty propertySubProperty =
        //        new clsProductModelSellFactorPropertySubProperty()
        //        {
        //            ProductModelSellFactorId = request.SellFactorId,
        //            PropertySubPropertyId = Guid.Parse(PropertySubPropertyIds[i])
        //        };
        //    _context.ProductModelSellFactorPropertySubProperties.Add(propertySubProperty);
        //}

        //if (request.lstPropertySubPropertyIdsForPMSF != null)
        //{
        //    foreach (var item in request.lstPropertySubPropertyIdsForPMSF)
        //    {
        //        //Guid propertyId = item.PropertyId;
        //        //Guid subPropertyId = item.SubPropertyId;
        //        //clsPropertySubProperty PropertySubProperty = _context.PropertySubProperties
        //        //        .Where(x => x.PropertyId == propertyId && x.SubPropertyId == subPropertyId).FirstOrDefault();
        //        //if (PropertySubProperty != null)
        //        //{
        //        clsProductModelSellFactorPropertySubProperty propertySubProperty =
        //        new clsProductModelSellFactorPropertySubProperty()
        //        {
        //            ProductModelSellFactorId = productModelSellFactorId,
        //            PropertySubPropertyId = item
        //        };
        //        _context.ProductModelSellFactorPropertySubProperties.Add(propertySubProperty);
        //        //}
        //    }
        //}
        await _context.SaveChangesAsync();

        result.Data.ProductModelStockSellFactorId = productModelSellFactor.ID;
        result.Message = ConstantKeys.InsertDoneSuccessfully + " , " + strExtraMessage;
        result.IsSuccess = true;
        return result;
    }

    //private object CheckProductModel(Guid productModelId)
    //{
    // var result = _context.
    //}

    //private long ConvertRequestCountToCount(List<GetAllProductModelUnitsForInsertNewProductModelSellFactorDto> lstAllUnits,List<RequestCountProductForInsertNewProductModelSellFactorDto> lstRecivedUnit)
    //{
    //    var blnCheck = false;
    //    List<long> lstLong = new List<long>();
    //    foreach (var itemLstRecivedUnit in lstRecivedUnit)
    //    {
    //        // long Value= 0;
    //        blnCheck = false;
    //        foreach (var itemLstAllUnit in lstAllUnits)
    //        {
    //            if (itemLstRecivedUnit.UnitId == itemLstAllUnit.UnitId)
    //            {
    //                blnCheck = true;
    //            }
    //            if (blnCheck)
    //            {
    //                itemLstRecivedUnit.Count *= (itemLstAllUnit.Count == 0 ? 1 : itemLstAllUnit.Count);
    //               // Value = itemLstRecivedUnit.Count;
    //            }
    //        }
    //        lstLong.Add(itemLstRecivedUnit.Count);
    //    }
    //    return lstLong.AsQueryable().Sum();
    //}   
}