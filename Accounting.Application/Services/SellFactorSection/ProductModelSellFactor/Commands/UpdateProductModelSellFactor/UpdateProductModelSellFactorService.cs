using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Commands.UpdateProductModelSellFactor;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.SellFactorSection.Common;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.InsertNewProductModelStockSellFactor;
using Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Forms;
using Accounting.Application.Services.SellFactorSection.SellFactor.Common;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.UpdateProductModelSellFactor;

public class UpdateProductModelSellFactorService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService, IMapper mapper) : IUpdateProductModelSellFactorService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    //private readonly IDateTimeService _dateTimeService = dateTimeService;
    private readonly Guid _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    private bool? blnAnswerBoolTCFAD = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    private readonly IMapper _mapper = mapper;

    public async Task<ResultDto> UpdateProductModelSellFactor(UpdateProductModelSellFactorFrm request)
    {
        var result = new ResultDto();

        clsProductModelStock? ProductModelStock = await _context.ProductModelStocks.FirstOrDefaultAsync(x => x.ID == request.ProductModelStockId);
        if (ProductModelStock == null)
        {
            result.Message = "Stock Not Found";
            return result;
        }

        clsProductModelStockSellFactor? productModelStockSellFactor = await _context.ProductModelStockSellFactors.Where(x => x.ID == request.ProductModelSellFactorId).FirstOrDefaultAsync();
        if (productModelStockSellFactor != null)
        {
            //var qqq = await _context.SellFactors.FirstOrDefaultAsync();
            //var aaaaa = await _context.SellFactors.FirstOrDefaultAsync(x => x.ID == productModelStockSellFactor.SellFactorId);
            clsSellFactor? SellFactor = await _context.SellFactors.FirstOrDefaultAsync(x => x.ID == productModelStockSellFactor.SellFactorId);
            if (SellFactor is null)
            {
                result.Message = ConstantKeys.RecordNotFound;
                return result;
            }

            long SellFactorReview = SellFactor.review;
            clsProductModelStockSellFactorHistory productModelStockSellFactorHistory = new clsProductModelStockSellFactorHistory
            {
                Count = productModelStockSellFactor.Count,
                CreatorId = _userId,
                InsertDateTime = _now,
                HasTaxAndToll = productModelStockSellFactor.HasTaxAndToll,
                Off = productModelStockSellFactor.Off,
                OffInBaseCurrency = productModelStockSellFactor.OffInBaseCurrency,
                OffCalculated = productModelStockSellFactor.OffCalculated,
                OffCalculatedInBaseCurrency = productModelStockSellFactor.OffCalculatedInBaseCurrency,
                TaxAndTollCalculated = productModelStockSellFactor.TaxAndTollCalculated,
                TaxAndTollCalculatedInBaseCurrency = productModelStockSellFactor.TaxAndTollCalculatedInBaseCurrency,
                OffTypeId = productModelStockSellFactor.OffTypeId,
                OffOnCircularInBaseCurrency = productModelStockSellFactor.OffOnCircularInBaseCurrency,
                OffTypeOnCircularId = productModelStockSellFactor.OffTypeOnCircularId,
                ProductModelStockId = productModelStockSellFactor.ProductModelStockId,
                ProductModelStockSellFactorId = productModelStockSellFactor.ID,
                review = productModelStockSellFactor.review,
                SellFactorReviewNumber = SellFactorReview,
                SellFactorId = productModelStockSellFactor.SellFactorId,
                SellPrice = productModelStockSellFactor.SellPrice,
                SellPriceInBaseCurrency = productModelStockSellFactor.SellPriceInBaseCurrency,
                VisitorPoorsantTypeId = productModelStockSellFactor.VisitorPoorsantTypeId,
                VisitorPoorsant = productModelStockSellFactor.VisitorPoorsant,
                VisitorPoorsantInBaseCurrency = productModelStockSellFactor.VisitorPoorsantInBaseCurrency,
                VisitorPoorsantType = productModelStockSellFactor.VisitorPoorsantType,
            };
            //clsProductModelStockSellFactorHistory productModelStockSellFactorHistory = _mapper.Map<clsProductModelStockSellFactorHistory>(productModelStockSellFactor);
            _context.ProductModelStockSellFactorHistories.Add(productModelStockSellFactorHistory);

            //اعمال و دریافت بخشنامه روی مدل محصول جاری
            //RequestSetPMCircularInSellFactorDto requestSetPMCircularInSellFactor = new RequestSetPMCircularInSellFactorDto
            //{
            //    Count = request.Count,
            //    ProductModelStockId = request.ProductModelStockId,
            //    SellPrice = request.SellPrice,
            //    SellFactorId = productModelStockSellFactor.SellFactorId
            //};
            //SetPMCircularInSellFactorDto PMCircularInSellFactor = await SetPMCircularInSellFactorService.SetPMCircularInSellFactor(requestSetPMCircularInSellFactor, _context, _dateTimeService, _now, _userId);
            //string MessageForExistPrize = PMCircularInSellFactor.MessageForExistPrize;
            //decimal OffOnCircular = PMCircularInSellFactor.OffOnCircular != null ? PMCircularInSellFactor.OffOnCircular.Value : 0;
            //Guid? OffTypeOnCircularId = PMCircularInSellFactor.OffTypeOnCircularId;
            ////////////////////////////////////


            Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
            List<clsBaseInfo> lstBaseInfoAll = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
            clsBaseInfo BaseInfo1 = lstBaseInfoAll.Single(x => x.ID == CurrentCurrencyId);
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

            clsSellFactor? currentSellFactor = await _context.SellFactors.Include(x => x.OffOnSellFactorType).Include(x => x.OffTypeSellFactorOnCircular)
                                                       .Include(x => x.SellFactorOtherCurrencies).ThenInclude(x => x.CurrencyType)
                                        .Where(x => x.ID == productModelStockSellFactor.SellFactorId).FirstOrDefaultAsync();

            clsSellFactorOtherCurrency? sellFactorOtherCurrency = null;
            CurrencyEnum enumFromCurrency = CurrencyEnum.Rial;
            CurrencyEnum enumToCurrency = CurrencyEnum.Rial;

            if (currentSellFactor != null)
            {
                sellFactorOtherCurrency = currentSellFactor.SellFactorOtherCurrencies.FirstOrDefault();
                if (sellFactorOtherCurrency != null)
                {
                    if (request.OtherCurrencyId != sellFactorOtherCurrency.CurrencyTypeId)
                    {
                        return new ResultDto()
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
                currencyConversionRate = await _context.CurrencyConversionRates.FirstOrDefaultAsync(x => x.IsActive == true && x.FromCurrency == enumFromCurrency && x.ToCurrency == enumToCurrency);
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


            long lngPMSSF = productModelStockSellFactor.review + 1;
            productModelStockSellFactor.ProductModelStockId = request.ProductModelStockId;
            productModelStockSellFactor.Off = request.Off;
            productModelStockSellFactor.OffInBaseCurrency = OffInBaseCurrency;
            productModelStockSellFactor.OffCalculated = OffCalculated;
            productModelStockSellFactor.OffCalculatedInBaseCurrency = OffCalculatedInBaseCurrency;
            productModelStockSellFactor.OffTypeId = request.OffTypeId;
            productModelStockSellFactor.OffOnCircular = 0;
            productModelStockSellFactor.OffOnCircularInBaseCurrency = OffOnCircularInBaseCurrency;
            productModelStockSellFactor.OffTypeOnCircularId = null;
            productModelStockSellFactor.SellPrice = request.SellPrice;
            productModelStockSellFactor.SellPriceInBaseCurrency = SellPriceInBaseCurrency;
            productModelStockSellFactor.AllPrice = AllPriceProductModel;
            productModelStockSellFactor.AllPriceInBaseCurrency = AllPriceProductModelInBaseCurrency;
            productModelStockSellFactor.VisitorPoorsant = request.VisitorPoorsant;
            productModelStockSellFactor.VisitorPoorsantInBaseCurrency = VisitorPoorsantInBaseCurrency;
            productModelStockSellFactor.VisitorPoorsantTypeId = request.VisitorPoorsantTypeId;
            productModelStockSellFactor.Count = request.Count;
            productModelStockSellFactor.HasTaxAndToll = request.HasTaxAndToll;
            productModelStockSellFactor.TaxAndTollCalculated = TaxAndTollCalculated;
            productModelStockSellFactor.TaxAndTollCalculatedInBaseCurrency = TaxAndTollCalculatedInBaseCurrency;
            productModelStockSellFactor.review = lngPMSSF;
            productModelStockSellFactor.Profit = dProfit;
            productModelStockSellFactor.ProfitInBaseCurrency = dProfitInBaseCurrency;

            //productModelStockSellFactor.SellFactorReviewNumber = sellFactor.review;
            _context.SaveChanges();

            string strExtraMessage = "";

            if (currentSellFactor != null)
            {
                bool FixConfirm = currentSellFactor.Confirm == null ? false : currentSellFactor.Confirm.Value;
                if (FixConfirm)
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = ConstantKeys.RecordConfirmed
                    };
                }

                List<clsProductModelStockHistory> lstPMStockHistory = await _context.ProductModelStockHistories.Where(x => x.ProductModelStockId == request.ProductModelStockId && x.Confirm == true).ToListAsync();
                long lngBuy = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Buy).Sum(x => x.Count);
                long lngSell = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Sell).Sum(x => x.Count);
                //ابتدا مقدار قبلی ازش کم میشود 
                lngSell -= currentSellFactor.AllCount;
                //سپس مقدار تغییر یافته به آن اضافه میشود
                lngSell += request.Count;
                long AllExistCount = lngBuy - lngSell;

                //بررسی اینکه امکان فروش منفی وجود دارد یا خیر؟
                //در صورت امکان وجود فروش منفی فاکتور با تعداد منفی ثبت میشود،
                //تعداد محصولات ناموجود در پیش فاکتوری برای بعد بایستی ثبت گردد
                bool? blnAnswerValue = null;
                clsSetting? setting = await _context.Settings.FirstOrDefaultAsync(x => x.QuestionSetting.Abbreviation.ToUpper() == "NegativeSell".ToUpper());
                if (setting != null)
                {
                    blnAnswerValue = setting.AnswerBool;
                }
                bool blnAnswerValue1 = blnAnswerValue != null ? blnAnswerValue.Value : false;

                ////تعداد موجودی انبار کمتر از تعداد درخواستی می باشد
                if (AllExistCount < 0)
                {
                    if (!blnAnswerValue1)
                    {
                        return new ResultDto
                        {
                            IsSuccess = false,
                            Message = ConstantKeys.CountGreaterThanExist //"Count of request product greater than exist in Storehouse"
                        };
                    }
                }

                ////بررسی فاکتورهای باز
                long sumCountPMStockSF = await _context.ProductModelStockSellFactors.Where(x => x.ProductModelStockId == request.ProductModelStockId && x.Confirm != true).SumAsync(x => x.Count);
                long AllExistCountWithoutOpenFactor = AllExistCount - sumCountPMStockSF;
                //موجودی انبار اگر از فاکتورهای باز کم شود کمتر از صفر میشود
                if (AllExistCountWithoutOpenFactor < 0)
                {
                    if (!blnAnswerValue1)
                    {
                        return new ResultDto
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

                //Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
                //clsBaseInfo BaseInfo1 =
                //    _context.BaseInfos.Include(x => x.BaseInfoTranslates).Single(x => x.ID == CurrentCurrencyId);
                //string CurrentCurrencyName = BaseInfo1.Name;

                ////در صورنی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
                //bool blnIsDoneCurrencyRound = false;
                //if (CurrentCurrencyName.ToLower() == "rial")
                //{
                //    blnIsDoneCurrencyRound = true;
                //}


                //string currentCurrencyName = currentSellFactor.SellFactorOtherCurrencies.FirstOrDefault() != null ?
                //    currentSellFactor.SellFactorOtherCurrencies.First().CurrencyType.Name : "";

                //if (currentCurrencyName.ToLower() != "rial")
                //{
                //    blnIsDoneCurrencyRound = false;
                //}
                //else if (currentCurrencyName.ToLower() == "rial")
                //{
                //    blnIsDoneCurrencyRound = true;
                //}

                decimal? AllFinalPrice = 0;
                long AllCount = 0;
                AllFinalPrice = SellFactorOperations.GetFinalPrice(_context, productModelStockSellFactor.SellFactorId,
                                currentSellFactor.OffOnSellFactor, currentSellFactor.OffOnSellFactorType.Name,
                                currentSellFactor.OffSellFactorOnCircular,
                                currentSellFactor.OffTypeSellFactorOnCircular != null ? currentSellFactor.OffTypeSellFactorOnCircular.Name : "%",
                                blnAnswerBoolTCFAD, blnIsDoneCurrencyRound).FinalPriceWithOff;

                AllCount = SellFactorOperations.GetAllCount(_context, productModelStockSellFactor.SellFactorId);

                decimal AllFinalPriceInBaseCurrency = 0;
                if (currencyConversionRate != null)
                {
                    AllFinalPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPrice);
                }

                currentSellFactor.AllPrice = AllFinalPrice;
                currentSellFactor.AllPriceInBaseCurrency = AllFinalPriceInBaseCurrency;
                currentSellFactor.AllCount = AllCount;
            }
            await _context.SaveChangesAsync();

            return new ResultDto()
            {
                IsSuccess = true,
                Message = ConstantKeys.UpdateDoneSuccessfully + " , " + strExtraMessage  //"update was done correctly"
            };
        }
        else
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound //"record not found"
            };
    }
}