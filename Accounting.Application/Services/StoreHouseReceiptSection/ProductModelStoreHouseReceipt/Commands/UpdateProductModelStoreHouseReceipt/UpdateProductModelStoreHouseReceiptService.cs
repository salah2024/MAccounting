using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.UpdateProductModelStoreHouseReceipt;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.Common.CountRelateUnitBase;
using Accounting.Application.Services.StoreHouseReceiptSection.Common;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.InsertNewProductModelStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.PropertySubProperty;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouse;
using Accounting.Domain.Entities.StoreHouseReceipt;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.UpdateProductModelStoreHouseReceipt;

public class UpdateProductModelStoreHouseReceiptService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor, IMapper mapper) : IUpdateProductModelStoreHouseReceiptService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid gCurrentUserId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    private readonly IMapper _mapper = mapper;
    private bool? blnAnswerBoolTCFAD = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    public async Task<ResultDto> UpdateProductModelStoreHouseReceipt(UpdateProductModelStoreHouseReceiptFrm request)
    {
        //var now = _dateTimeService.GetDateTimeNow();
        //Guid gCurrentUserId = Guid.Parse(resultGetTokenDto.UserId);

        var result = await _context.ProductModelStoreHouseReceipts.FirstOrDefaultAsync(p => p.ID == request.ProductModelStoreHouseReceiptId);
        if (result != null)
        {
            Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
            List<clsBaseInfo> lstBaseInfoAll = await _context.BaseInfos.Include(x => x.BaseInfoType).Include(x => x.BaseInfoTranslates).ToListAsync();

            clsBaseInfo BaseInfo1 = lstBaseInfoAll.First(x => x.ID == CurrentCurrencyId);
            string CurrentCurrencyName = BaseInfo1.Name;
            string FromCurrency = BaseInfo1.Name;
            string ToCurrency = lstBaseInfoAll.First(x => x.ID == request.OtherCurrencyId).Name;

            //در صورنی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
            bool blnIsDoneCurrencyRound = false;
            bool blnIsDoneCurrencyChanged = false;

            if (FromCurrency.ToLower() != ToCurrency.ToLower())
            {
                blnIsDoneCurrencyChanged = true;
            }

            if (CurrentCurrencyName.ToLower() == "rial")
            {
                blnIsDoneCurrencyRound = true;
            }

            clsStoreHouseReceipt? storeHouseReceipt = await _context.StoreHouseReceipts.Include(x => x.OffOnStoreHouseReceiptType)
                                        .Include(x => x.StoreHouseReceiptOtherCurrencies).ThenInclude(x => x.CurrencyType)
                                        .FirstOrDefaultAsync(x => x.ID == result.StoreHouseReceiptId);

            clsStoreHouseReceiptOtherCurrency? storeHouseReceiptOtherCurrency = null;

            CurrencyEnum enumFromCurrency = CurrencyEnum.Rial;
            CurrencyEnum enumToCurrency = CurrencyEnum.Rial;

            long storeHouseReceiptReview = 1;
            if (storeHouseReceipt != null)
            {
                if (storeHouseReceipt.StoreHouseReceiptOtherCurrencies.Count != 0)
                {
                    storeHouseReceiptOtherCurrency = storeHouseReceipt.StoreHouseReceiptOtherCurrencies.FirstOrDefault();
                    if (storeHouseReceiptOtherCurrency != null)
                    {
                        if (request.OtherCurrencyId != storeHouseReceiptOtherCurrency.CurrencyTypeId)
                        {
                            return new ResultDto()
                            {
                                IsSuccess = false,
                                Message = "Currency Sended Not Set With StoreHouseReceipt Currency",
                            };
                        }
                    }
                }

                storeHouseReceiptReview = storeHouseReceipt.review;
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

            string strStorehouseName = "";
            bool IsHasChild = await _context.Storehouses.AnyAsync(x => x.ParentId == request.StorehouseId);
            if (IsHasChild)
            {
                clsStorehouse? Storehouse = await _context.Storehouses.FirstOrDefaultAsync(x => x.ID == request.StorehouseId);
                if (Storehouse != null)
                {
                    strStorehouseName = Storehouse.Name;
                }
                string strMessage = "insert was not done correctly, storehouse selected is invalid, " + strStorehouseName;
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }

            bool? blnAnswerBool = false;
            clsSetting? AnswerBoolSetting = await _context.Settings.Include(x => x.QuestionSetting).SingleAsync(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD");
            if (AnswerBoolSetting != null)
                blnAnswerBool = AnswerBoolSetting.AnswerBool;


            clsProductModelStoreHouseReceiptHistory productModelStoreHouseReceiptHistory = new clsProductModelStoreHouseReceiptHistory
            {
                EnterDate = result.EnterDate,
                ExpireDate = result.ExpireDate,
                AllCount = result.AllCount,
                AllPrice = result.AllPrice,
                AllPriceInBaseCurrency = result.AllPriceInBaseCurrency,
                BN = result.BN,
                BuyPrice = result.BuyPrice,
                BuyPriceInBaseCurrency = result.BuyPriceInBaseCurrency,
                CarryPrice = result.CarryPrice,
                CarryPriceInBaseCurrency = result.CarryPriceInBaseCurrency,
                CreatorId = gCurrentUserId,
                HasTaxAndToll = result.HasTaxAndToll,
                InsertDateTime = _now,
                MainSellPrice = result.MainSellPrice,
                MainSellPriceInBaseCurrency = result.MainSellPriceInBaseCurrency,
                Off = result.Off,
                OffInBaseCurrency = result.OffInBaseCurrency,
                OffCalculated = result.OffCalculated,
                OffCalculatedInBaseCurrency = result.OffCalculatedInBaseCurrency,
                OffTypeId = result.OffTypeId,
                ProductionDate = result.ProductionDate,
                ProductModelStoreHouseReceiptId = result.ID,
                ProductModelId = result.ProductModelId,
                review = result.review,
                StoreHouseReceiptId = result.StoreHouseReceiptId,
                StoreHouseReceiptReviewNumber = storeHouseReceiptReview,
                StorehouseId = result.StorehouseId,
                TaxAndTollTypeId = result.TaxAndTollTypeId,
                TaxValue = result.TaxValue,
                TaxValueInBaseCurrency = result.TaxValueInBaseCurrency,
                TollValue = result.TollValue,
                TollValueInBaseCurrency = result.TollValueInBaseCurrency,
                TaxAndTollType = result.TaxAndTollType,

            };

            //clsProductModelStoreHouseReceiptHistory productModelStoreHouseReceiptHistory = 
            //    _mapper.Map<clsProductModelStoreHouseReceiptHistory>(result);
            _context.ProductModelStoreHouseReceiptHistories.Add(productModelStoreHouseReceiptHistory);


            clsBaseInfo? OffType = lstBaseInfoAll.FirstOrDefault(x => x.ID == request.OffTypeId);
            string OffTypeName = "";
            if (OffType != null)
            {
                OffTypeName = OffType.Name;
            }

            clsBaseInfo? TaxAndTollValueType = lstBaseInfoAll.FirstOrDefault(x => x.ID == request.TaxAndTollValueTypeId);
            string TaxAndTollValueTypeName = "";
            if (TaxAndTollValueType != null)
            {
                TaxAndTollValueTypeName = TaxAndTollValueType.Name;
            }


            decimal TaxValueInBaseCurrency = 0;
            decimal TollValueInBaseCurrency = 0;
            decimal OffInBaseCurrency = 0;
            decimal BuyPriceInBaseCurrency = 0;
            decimal MainSellPriceInBaseCurrency = 0;
            decimal CarryPriceInBaseCurrency = 0;

            clsCurrencyConversionRate? currencyConversionRate = null;
            if (blnIsDoneCurrencyChanged)
            {
                currencyConversionRate = await _context.CurrencyConversionRates.FirstOrDefaultAsync(x => x.IsActive == true && x.FromCurrency == enumFromCurrency && x.ToCurrency == enumToCurrency);
                if (currencyConversionRate != null)
                {
                    if (TaxAndTollValueTypeName != "%")
                    {

                        TaxValueInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.TaxValue);
                        TollValueInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.TollValue);
                    }
                    else
                    {
                        TaxValueInBaseCurrency = request.TaxValue != null ? request.TaxValue.Value : 0;
                        TollValueInBaseCurrency = request.TollValue != null ? request.TollValue.Value : 0;
                    }

                    ///در صورتی که نوع تخفیف درصد باشد دیگر نیازی به محاسبه بر حسب ارز جاری سیستم نمیباشد
                    if (OffTypeName != "%")
                        OffInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.Off);
                    else
                        OffInBaseCurrency = request.Off;

                    BuyPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.BuyPrice);
                    MainSellPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.MainSellPrice);
                    CarryPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.CarryPrice);
                }
            }

            //long currentStoreHouseReceiptReviewNumber = _context.StoreHouseReceipts.FirstOrDefault(x => x.ID == result.StoreHouseReceiptId).review;
            long review = result.review + 1;
            result.ProductionDate = request.ProductionDate;
            result.ExpireDate = request.ExpireDate;
            result.HasTaxAndToll = request.HasTaxAndToll;
            result.TaxValue = request.TaxValue;
            result.TaxValueInBaseCurrency = TaxValueInBaseCurrency;
            result.TollValue = request.TollValue;
            result.TollValueInBaseCurrency = TollValueInBaseCurrency;
            result.TaxAndTollTypeId = request.TaxAndTollValueTypeId;
            result.Off = request.Off;
            result.OffInBaseCurrency = OffInBaseCurrency;
            result.OffTypeId = request.OffTypeId;
            result.BuyPrice = request.BuyPrice;
            result.BuyPriceInBaseCurrency = BuyPriceInBaseCurrency;
            result.MainSellPrice = request.MainSellPrice;
            result.MainSellPriceInBaseCurrency = MainSellPriceInBaseCurrency;
            result.CarryPrice = request.CarryPrice;
            result.CarryPriceInBaseCurrency = CarryPriceInBaseCurrency;
            result.BN = request.BN;
            result.StorehouseId = request.StorehouseId;
            result.UpdaterId = gCurrentUserId;
            result.UpdateDateTime = _now;
            result.IsUpdate = true;
            result.review = review;
            //result.StoreHouseReceiptReviewNumber = currentStoreHouseReceiptReviewNumber;

            string OffTypeNameCurrentPM = lstBaseInfoAll.Where(x => x.ID == request.OffTypeId).FirstOrDefault() != null ?
                lstBaseInfoAll.Where(x => x.ID == request.OffTypeId).First().Name : "";

            string TaxAndTollValueTypeCurrentPM = "";


            if (request.TaxAndTollValueTypeId != null)
            {
                TaxAndTollValueTypeCurrentPM = lstBaseInfoAll.Where(x => x.ID == request.TaxAndTollValueTypeId).FirstOrDefault() != null ?
                    lstBaseInfoAll.Where(x => x.ID == request.TaxAndTollValueTypeId).First().Name : "";
            }

            List<clsProductModelStoreHouseReceiptValues> lstProductModelStoreHouseReceiptValues
                = _context.ProductModelStoreHouseReceiptValuess
                .Where(x => x.ProductModelStoreHouseReceiptId == request.ProductModelStoreHouseReceiptId).ToList();

            if (lstProductModelStoreHouseReceiptValues.Count != 0)
            {
                foreach (var item in lstProductModelStoreHouseReceiptValues)
                {
                    item.IsDeleted = true;
                    item.RemoveDateTime = _now;
                    item.DeleterId = gCurrentUserId;
                }
            }
            if (request.lstValues != null)
            {
                request.lstValues = request.lstValues.DistinctBy(x => x.UnitId).ToList();
                List<ProductModelUnitsForInsertNewPMSHRDto> AllProductModelUnits = _context.ProductModelUnits
                    .Where(x => x.IsActive == true && x.ProductModelId == result.ProductModelId)
                    .OrderByDescending(x => x.Level)
                    .Select(item => new ProductModelUnitsForInsertNewPMSHRDto
                    {
                        Count = item.Count,
                        UnitId = item.UnitId,
                    }).ToList();

                long lngAllCurrentPMCount = 0;
                List<RequestForGetCountRelateUnitBase> lstCountRelateUnitBase = new List<RequestForGetCountRelateUnitBase>();
                foreach (var Value in request.lstValues)
                {
                    //بررسی صحت واحد وارد شده، که جزو واحدهای این مدل میباشد یا نه
                    bool blnCheck = false;
                    foreach (var item in AllProductModelUnits)
                    {
                        if (item.UnitId == Value.UnitId)
                        {
                            blnCheck = true;
                            break;
                        }
                    }
                    if (blnCheck)
                    {
                        clsProductModelStoreHouseReceiptValues ProductModelStoreHouseReceiptValues = new clsProductModelStoreHouseReceiptValues()
                        {
                            ProductModelStoreHouseReceiptId = result.ID,
                            ProductUnitId = Value.UnitId,
                            Count = Value.Count,
                            CreatorId = gCurrentUserId,
                            InsertDateTime = _now,
                            ProductModelStoreHouseReceiptReviewNumber = review
                        };
                        _context.ProductModelStoreHouseReceiptValuess.Add(ProductModelStoreHouseReceiptValues);
                        lngAllCurrentPMCount += Value.Count;
                        lstCountRelateUnitBase.Add(new RequestForGetCountRelateUnitBase
                        {
                            Count = Value.Count,
                            ProductUnitId = Value.UnitId
                        });
                    }
                }

                //محاسبه هزینه کل محصول جاری
                decimal? AllCurrentPMPrice = 0;
                AllCurrentPMPrice += lngAllCurrentPMCount * result.BuyPrice;

                if (blnAnswerBool != null)
                {
                    ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
                    if (blnAnswerBool.Value)
                    {
                        if (result.Off != 0)
                        {
                            if (OffTypeNameCurrentPM == "%")
                            {
                                AllCurrentPMPrice -= (result.BuyPrice * lngAllCurrentPMCount * result.Off) / 100;

                                //AllCurrentPMPrice = Math.Round(result.Value);
                            }
                            else if (OffTypeNameCurrentPM.ToLower() == "currency")
                            {
                                AllCurrentPMPrice -= lngAllCurrentPMCount * result.Off;
                            }
                        }
                        if (result.HasTaxAndToll == true)
                        {
                            //if (result.TaxAndTollValueType != null)
                            //{
                            if (TaxAndTollValueTypeCurrentPM == "%")
                            {
                                AllCurrentPMPrice += AllCurrentPMPrice * ((result.TaxValue + result.TollValue) / 100);
                            }
                            else if (TaxAndTollValueTypeCurrentPM.ToLower() == "currency")
                            {
                                AllCurrentPMPrice += lngAllCurrentPMCount * (result.TaxValue + result.TollValue);
                            }
                            //}
                        }
                    }
                    else
                    {
                        if (result.HasTaxAndToll == true)
                        {
                            //if (result.TaxAndTollValueType != null)
                            //{
                            if (TaxAndTollValueTypeCurrentPM == "%")
                            {
                                AllCurrentPMPrice += AllCurrentPMPrice * ((result.TaxValue + result.TollValue) / 100);
                            }
                            else if (TaxAndTollValueTypeCurrentPM.ToLower() == "currency")
                            {
                                AllCurrentPMPrice += lngAllCurrentPMCount * (result.TaxValue + result.TollValue);
                            }
                            //}
                        }

                        if (result.Off != 0)
                        {
                            if (OffTypeNameCurrentPM == "%")
                            {
                                AllCurrentPMPrice -= (result.BuyPrice * lngAllCurrentPMCount * result.Off) / 100;
                                //AllCurrentPMPrice = Math.Round(result.Value);
                            }
                            else if (OffTypeNameCurrentPM.ToLower() == "currency")
                            {
                                AllCurrentPMPrice -= lngAllCurrentPMCount * result.Off;
                            }
                        }
                    }
                }

                if (blnIsDoneCurrencyRound)
                {
                    AllCurrentPMPrice = Math.Round(AllCurrentPMPrice == null ? 0 : AllCurrentPMPrice.Value);
                }

                AllCurrentPMPrice += result.CarryPrice == null ? 0 : result.CarryPrice.Value;

                //AllSumPrice += AllPrice;
                ////
                //////
                ///

                //محاسبه مالیات جهت درج
                decimal TaxAndTollCalculated = CalculateTollAndTaxForProductModelStoreHouseReceipt.CalculateTollAndTax(new CalculateTollAndTaxForProductModelStoreHouseReceiptDto
                {
                    TaxValue = request.TaxValue,
                    TollValue = request.TollValue,
                    BuyPrice = request.BuyPrice,
                    HasTaxAndToll = request.HasTaxAndToll,
                    Off = request.Off,
                    OffTypeName = OffTypeName,
                    OffOnCircular = 0,
                    OffTypeOnCircularName = "%",
                    Count = lngAllCurrentPMCount,
                    TaxAndTollTypeName = TaxAndTollValueTypeName,
                    blnAnswerBool = blnAnswerBoolTCFAD
                });
                decimal TaxAndTollCalculatedInBaseCurrency = 0;
                if (currencyConversionRate != null)
                    TaxAndTollCalculatedInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, TaxAndTollCalculated);

                //محاسبه تخفیف جهت درج
                decimal OffCalculated = CalculateOffForProductModelStoreHouseReceipt.CalculateOff(new CalculateTollAndTaxForProductModelStoreHouseReceiptDto
                {
                    TaxValue = request.TaxValue,
                    TollValue = request.TollValue,
                    BuyPrice = request.BuyPrice,
                    HasTaxAndToll = request.HasTaxAndToll,
                    Off = request.Off,
                    OffTypeName = OffTypeName,
                    OffOnCircular = 0,
                    OffTypeOnCircularName = "%",
                    Count = lngAllCurrentPMCount,
                    TaxAndTollTypeName = TaxAndTollValueTypeName,
                    blnAnswerBool = blnAnswerBoolTCFAD
                });
                decimal OffCalculatedInBaseCurrency = 0;
                if (currencyConversionRate != null)
                    OffCalculatedInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, OffCalculated);

                result.OffCalculated = OffCalculated;
                result.OffCalculatedInBaseCurrency = OffCalculatedInBaseCurrency;
                result.TaxAndTollCalculated = TaxAndTollCalculated;
                result.TaxAndTollCalculatedInBaseCurrency = TaxAndTollCalculatedInBaseCurrency;

                result.AllCount = lngAllCurrentPMCount;
                result.AllPrice = AllCurrentPMPrice;
                //List<Guid> lstProductModelId = new List<Guid>();
                //lstProductModelId.Add(result.ProductModelId);

                //محاسبه تعداد و هزینه محصول جاری
                //GetTwoTypeFinalPriceForStorehouseReceipt FinalPriceForCurrentPM = clsStoreHouseReceiptCalculateFinalPriceAndAllCount.Execute(_context, lstProductModelId, result.StoreHouseReceiptId, lstCountRelateUnitBase, null);
                //result.AllCount = FinalPriceForCurrentPM.AllCount;
                //result.AllPrice = FinalPriceForCurrentPM.FinalPriceWithoutFactorOff;

                //List<Guid> lstProductModelId1 = new List<Guid>();
                //List<clsProductModelStoreHouseReceipt> lstPMSHR =
                //    _context.ProductModelStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == result.StoreHouseReceiptId).ToList();
                //foreach (var item in lstPMSHR)
                //{
                //    ///غیر از مدل جاری مابقی مدلهای داخل فاکتور خرید به لیست اضافه میشوند
                //    if (item.ProductModelId != result.ProductModelId)
                //        lstProductModelId1.Add(item.ProductModelId);
                //}
                ///محاسبه کل محصولات موجود در فاکتور خرید، غیر از محصول جاری
                GetTwoTypeFinalPriceForStorehouseReceipt FinalPriceForStorehouseReceipt =
                    clsStoreHouseReceiptCalculateFinalPriceAndAllCount.Execute(_context, request.ProductModelStoreHouseReceiptId, result.StoreHouseReceiptId, blnAnswerBool, blnIsDoneCurrencyRound);//, lstCountRelateUnitBase);

                //clsStoreHouseReceipt? storeHouseReceipt = _context.StoreHouseReceipts.Include(x => x.OffOnStoreHouseReceiptType)
                //    .FirstOrDefault(x => x.ID == result.StoreHouseReceiptId);

                if (storeHouseReceipt != null)
                {
                    bool FixConfirm = storeHouseReceipt.Confirm == null ? false : storeHouseReceipt.Confirm.Value;
                    if (FixConfirm)
                    {
                        return new ResultDto()
                        {
                            IsSuccess = false,
                            Message = ConstantKeys.RecordConfirmed //"this record has confirmed,can not edit it",
                        };
                    }

                    storeHouseReceipt.CountOfProductModel = FinalPriceForStorehouseReceipt.AllCount + lngAllCurrentPMCount;

                    //مجموع هزینه محصولات فاکتور و محصول جاری
                    decimal? AllFinalPriceWithoutFactorOff = FinalPriceForStorehouseReceipt.FinalPriceWithoutFactorOff + AllCurrentPMPrice;

                    decimal? AllFinalPriceWithoutFactorOffInBaseCurrency = FinalPriceForStorehouseReceipt.FinalPriceWithoutFactorOff + AllCurrentPMPrice;
                    ///هزینه بدون تخفیف فاکتور
                    storeHouseReceipt.AllPrice = AllFinalPriceWithoutFactorOff;
                    storeHouseReceipt.AllPriceInBaseCurrency = AllFinalPriceWithoutFactorOffInBaseCurrency;

                    decimal? AllFinalPriceWithFactorOff = AllFinalPriceWithoutFactorOff;

                    string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                    decimal offOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;
                    if (offOnStoreHouseReceiptTypeName == "%")
                    {
                        AllFinalPriceWithFactorOff -= (FinalPriceForStorehouseReceipt.FinalPriceWithoutFactorOff + AllCurrentPMPrice) * (offOnStoreHouseReceipt / 100);
                    }
                    else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                    {
                        AllFinalPriceWithFactorOff -= offOnStoreHouseReceipt;
                    }

                    ///هزینه با تخفیف فاکتور
                    storeHouseReceipt.AllPriceWithFactorOff = AllFinalPriceWithFactorOff;// + FinalPriceForCurrentPM.FinalPriceWithFactorOff;

                    if (currencyConversionRate != null)
                    {
                        decimal AllFinalPriceCurrencyChange = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPriceWithoutFactorOff);
                        decimal AllFinalPriceWithOffCurrencyChange = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPriceWithFactorOff);

                        storeHouseReceipt.AllPriceInBaseCurrency = AllFinalPriceCurrencyChange;
                        storeHouseReceipt.AllPriceWithFactorOffInBaseCurrency = AllFinalPriceWithOffCurrencyChange;
                    }
                }
                //decimal? PriceOffCurrentPM = clsCalculatePriceOffCurrentProduct.CalculatePriceOffCurrentProduct(_context, result);
                //result.AllPrice = PriceOffCurrentPM;

                //GetTwoTypeFinalPriceForStorehouseReceipt FinalPriceForStorehouseReceipt = clsGetFinalPriceForStorehouseReceipt.GetFinalPrice(_context, result.StoreHouseReceiptId, null);
                //long lngAllCountSHR = FinalPriceForStorehouseReceipt.AllCount;


                //if (storeHouseReceipt != null)
                //{
                //    storeHouseReceipt.CountOfProductModel = lngAllCount;

                //    decimal dCurrentProductPrice = PriceOffCurrentPM == null ? 0 : PriceOffCurrentPM.Value;
                //    decimal offOnStoreHouseReceipt = storeHouseReceipt == null ? 0 : storeHouseReceipt.OffOnStoreHouseReceipt;
                //    string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                //    if (offOnStoreHouseReceiptTypeName == "%")
                //    {
                //        decimal dPriceOffCurrentPM = PriceOffCurrentPM != null ? PriceOffCurrentPM.Value : 0;
                //        dCurrentProductPrice -= (dPriceOffCurrentPM * offOnStoreHouseReceipt) / 100;
                //    }
                //    else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                //    {
                //        dCurrentProductPrice -= offOnStoreHouseReceipt;
                //    }

                //    storeHouseReceipt.AllPrice = FinalPriceForStorehouseReceipt.FinalPriceWithoutFactorOff + PriceOffCurrentPM;
                //    //میزان تخفیف کل فاکتور از مبلغ محصول جاری کسر میشود
                //    storeHouseReceipt.AllPriceWithFactorOff = FinalPriceForStorehouseReceipt.FinalPriceWithFactorOff + (PriceOffCurrentPM - dCurrentProductPrice);

                //}
            }

            List<clsProductModelStoreHouseReceiptPropertySubProperty> lstProductModelStoreHouseReceiptPropertySubProperty
                = _context.ProductModelStoreHouseReceiptPropertySubProperties
                .Where(x => x.ProductModelStoreHouseReceiptId == request.ProductModelStoreHouseReceiptId).ToList();
            request.lstPropertySubProperty = request.lstPropertySubProperty.DistinctBy(x => x.PropertyId).ToList();
            if (lstProductModelStoreHouseReceiptPropertySubProperty.Count != 0)
            {
                foreach (var item in lstProductModelStoreHouseReceiptPropertySubProperty)
                {
                    item.IsDeleted = true;
                    item.RemoveDateTime = _now;
                    item.DeleterId = gCurrentUserId;
                }
            }

            if (request.lstPropertySubProperty.Count != 0)
            {
                List<PropertySubPropertyForUpdateProductModelStoreHouseReceiptDto> lstPSP = new List<PropertySubPropertyForUpdateProductModelStoreHouseReceiptDto>();
                foreach (var item in request.lstPropertySubProperty)
                {
                    foreach (var PS in item.SubPropertyIds)
                    {
                        lstPSP.Add(new PropertySubPropertyForUpdateProductModelStoreHouseReceiptDto
                        {
                            PropertyId = item.PropertyId,
                            SubPropertyId = PS
                        });
                    }
                }

                foreach (var item in request.lstPropertySubProperty)
                {
                    foreach (var PS in item.SubPropertyIds)
                    {
                        clsPropertySubProperty? PropertySubProperty = _context.PropertySubProperties.Where(x => x.PropertyId == item.PropertyId
                        && x.SubPropertyId == PS).FirstOrDefault();
                        clsProductModelStoreHouseReceiptPropertySubProperty ProductModelStoreHouseReceiptPropertySubProperty =
                            new clsProductModelStoreHouseReceiptPropertySubProperty
                            {
                                ProductModelStoreHouseReceiptId = request.ProductModelStoreHouseReceiptId,
                                PropertySubPropertyId = PropertySubProperty.ID,
                                ProductModelStoreHouseReceiptReviewNumber = review
                            };
                        _context.ProductModelStoreHouseReceiptPropertySubProperties.Add(ProductModelStoreHouseReceiptPropertySubProperty);
                    }
                }
            }

            await _context.SaveChangesAsync();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = ConstantKeys.UpdateDoneSuccessfully//"Update was successful"
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound//"The record was not found"
            };
        }
    }
}