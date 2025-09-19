using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.InsertNewProductModelStoreHouseReceipt;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.Common.CountRelateUnitBase;
using Accounting.Application.Services.StoreHouseReceiptSection.Common;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Commands.InsertNewProductModelStoreHouseReceipt;

public class InsertNewProductModelStoreHouseReceiptService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IInsertNewProductModelStoreHouseReceiptService
{
    private IDataBaseContext _context = context;
    private readonly Guid gCurrentUserId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly int _review = 1;
    private bool? blnAnswerBoolTCFAD = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    public async Task<ResultDto<ResultInsertNewProductModelStoreHouseReceiptDto>> InsertNewProductModelStoreHouseReceipt(InsertNewProductModelStoreHouseReceiptFrm reqFrm)
    {
        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        List<clsBaseInfo> lstBaseInfoAll = await _context.BaseInfos.Include(x => x.BaseInfoType).ToListAsync();
        clsBaseInfo BaseInfo1 = lstBaseInfoAll.First(x => x.ID == CurrentCurrencyId);
        string FromCurrency = BaseInfo1.Name;
        string ToCurrency = lstBaseInfoAll.First(x => x.ID == reqFrm.OtherCurrencyId).Name;

        //در صورتی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
        bool blnIsDoneCurrencyRound = false;
        bool blnIsDoneCurrencyChanged = false;

        if (FromCurrency.ToLower() != ToCurrency.ToLower())
        {
            blnIsDoneCurrencyChanged = true;
        }

        //if (FromCurrency.ToLower() == "rial")
        //{
        //    blnIsDoneCurrencyRound = true;
        //}

        clsStoreHouseReceipt? storeHouseReceipt = await _context.StoreHouseReceipts.Include(x => x.OffOnStoreHouseReceiptType)
                                    .Include(x => x.StoreHouseReceiptOtherCurrencies).ThenInclude(x => x.CurrencyType)
                                    .FirstOrDefaultAsync(x => x.ID == reqFrm.StoreHouseReceiptId);

        clsStoreHouseReceiptOtherCurrency? storeHouseReceiptOtherCurrency = null;
        CurrencyEnum enumFromCurrency = CurrencyEnum.Rial;
        CurrencyEnum enumToCurrency = CurrencyEnum.Rial;

        if (storeHouseReceipt != null)
        {
            if (storeHouseReceipt.StoreHouseReceiptOtherCurrencies.Count != 0)
            {
                storeHouseReceiptOtherCurrency = storeHouseReceipt.StoreHouseReceiptOtherCurrencies.FirstOrDefault();
                if (storeHouseReceiptOtherCurrency != null)
                {
                    if (reqFrm.OtherCurrencyId != storeHouseReceiptOtherCurrency.CurrencyTypeId)
                    {
                        return new ResultDto<ResultInsertNewProductModelStoreHouseReceiptDto>()
                        {
                            IsSuccess = false,
                            Message = "Currency Sended Not Set With StoreHouseReceipt Currency",
                        };
                    }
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


        clsBaseInfo? OffType = lstBaseInfoAll.FirstOrDefault(x => x.ID == reqFrm.OffTypeId);
        string OffTypeName = "";
        if (OffType != null)
        {
            OffTypeName = OffType.Name;
        }

        clsBaseInfo? TaxAndTollValueType = lstBaseInfoAll.FirstOrDefault(x => x.ID == reqFrm.TaxAndTollValueTypeId);
        string TaxAndTollValueTypeName = "";
        if (TaxAndTollValueType != null)
        {
            TaxAndTollValueTypeName = TaxAndTollValueType.Name;
        }

        List<clsProductModelStoreHouseReceipt> lstPMSHR = await _context.ProductModelStoreHouseReceipts.Include(x => x.ProductModelStoreHouseReceiptPropertySubProperties)
            .Where(x => x.ProductModelId == reqFrm.ProductModelId && x.StoreHouseReceiptId == reqFrm.StoreHouseReceiptId).ToListAsync();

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
                    TaxValueInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, reqFrm.TaxValue);
                    TollValueInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, reqFrm.TollValue);
                }
                else
                {
                    TaxValueInBaseCurrency = reqFrm.TaxValue != null ? reqFrm.TaxValue.Value : 0;
                    TollValueInBaseCurrency = reqFrm.TollValue != null ? reqFrm.TollValue.Value : 0;
                }

                ///در صورتی که نوع تخفیف درصد باشد دیگر نیازی به محاسبه بر حسب ارز جاری سیستم نمیباشد
                if (OffTypeName != "%")
                    OffInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, reqFrm.Off);
                else
                    OffInBaseCurrency =  reqFrm.Off;

                BuyPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, reqFrm.BuyPrice);
                MainSellPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, reqFrm.MainSellPrice);
                CarryPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, reqFrm.CarryPrice);
            }
        }

        decimal? AllCurrentPMPrice = 0;
        clsProductModelStoreHouseReceipt ProductModelStoreHouseReceipt = new clsProductModelStoreHouseReceipt()
        {
            StoreHouseReceiptId = reqFrm.StoreHouseReceiptId,
            ProductModelId = reqFrm.ProductModelId,
            ProductionDate = reqFrm.ProductionDate,
            ExpireDate = reqFrm.ExpireDate,
            EnterDate = _now,
            HasTaxAndToll = reqFrm.HasTaxAndToll,
            TaxValue = reqFrm.TaxValue,
            TaxValueInBaseCurrency = TaxValueInBaseCurrency,
            TollValue = reqFrm.TollValue,
            TollValueInBaseCurrency = TollValueInBaseCurrency,
            TaxAndTollTypeId = reqFrm.TaxAndTollValueTypeId,
            Off = reqFrm.Off,
            OffInBaseCurrency = OffInBaseCurrency,
            OffTypeId = reqFrm.OffTypeId,
            BuyPrice = reqFrm.BuyPrice,
            BuyPriceInBaseCurrency = BuyPriceInBaseCurrency,
            MainSellPrice = reqFrm.MainSellPrice,
            MainSellPriceInBaseCurrency = MainSellPriceInBaseCurrency,
            CarryPrice = reqFrm.CarryPrice,
            CarryPriceInBaseCurrency = CarryPriceInBaseCurrency,
            BN = reqFrm.BN,
            StorehouseId = reqFrm.StorehouseId,
            CreatorId = gCurrentUserId,
            InsertDateTime = _now,
            review = _review
        };

        //List<clsProductModelStoreHouseReceiptPropertySubProperty> lstPMSHRPS = new List<clsProductModelStoreHouseReceiptPropertySubProperty>();
        //if (reqFrm.lstPropertySubProperty != null)
        //{
        //    foreach (var item in reqFrm.lstPropertySubProperty)
        //    {
        //        foreach (var SP in item.SubPropertyIds)
        //        {
        //            clsPropertySubProperty PropertySubProperty = _context.PropertySubProperties.Where(x => x.PropertyId == item.PropertyId
        //                && x.SubPropertyId == SP).FirstOrDefault();
        //            clsProductModelStoreHouseReceiptPropertySubProperty ProductModelStoreHouseReceiptPropertySubProperty =
        //                new clsProductModelStoreHouseReceiptPropertySubProperty
        //                {
        //                    ProductModelStoreHouseReceiptId = ProductModelStoreHouseReceipt.ID,
        //                    PropertySubPropertyId = PropertySubProperty.ID,
        //                    CreatorId = gCurrentUserId,
        //                    InsertDateTime = _now,
        //                    ProductModelStoreHouseReceiptReviewNumber = _review
        //                };
        //            lstPMSHRPS.Add(ProductModelStoreHouseReceiptPropertySubProperty);
        //            _context.ProductModelStoreHouseReceiptPropertySubProperties.Add(ProductModelStoreHouseReceiptPropertySubProperty);
        //        }
        //    }
        //}

        //bool blnCheckFindThisProduct = false;
        //clsProductModelStoreHouseReceipt ItemFinded = null;
        //decimal? dPriceOfItemFinded = 0;
        //foreach (var item in lstPMSHR)
        //{
        //    if (item.ProductModelId == ProductModelStoreHouseReceipt.ProductModelId
        //                             && item.ProductionDate == ProductModelStoreHouseReceipt.ProductionDate
        //                             && item.ExpireDate == ProductModelStoreHouseReceipt.ExpireDate
        //                             && item.StorehouseId == ProductModelStoreHouseReceipt.StorehouseId
        //                             && CheckPropertySubProperty.CheckProductModelPropertySubproperty(
        //                                 item.ProductModelStoreHouseReceiptPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
        //                                 lstPMSHRPS.Select(x => x.PropertySubPropertyId).ToList())
        //                             )
        //    {
        //        blnCheckFindThisProduct = true;
        //        ItemFinded = item;
        //        break;
        //    }
        //}



        string OffTypeNameCurrentPM = lstBaseInfoAll.Where(x => x.ID == reqFrm.OffTypeId).FirstOrDefault() != null ? lstBaseInfoAll.Where(x => x.ID == reqFrm.OffTypeId).First().Name : "";
        string TaxAndTollValueTypeCurrentPM = "";
        if (reqFrm.TaxAndTollValueTypeId != null)
        {
            TaxAndTollValueTypeCurrentPM = lstBaseInfoAll.Where(x => x.ID == reqFrm.TaxAndTollValueTypeId).FirstOrDefault() != null ?
                lstBaseInfoAll.Where(x => x.ID == reqFrm.TaxAndTollValueTypeId).First().Name : "";
        }

        List<ProductModelUnitsForInsertNewPMSHRDto> AllProductModelUnits = await _context.ProductModelUnits
            .Where(x => x.IsActive == true && x.ProductModelId == ProductModelStoreHouseReceipt.ProductModelId)
            .OrderByDescending(x => x.Level)
            .Select(item => new ProductModelUnitsForInsertNewPMSHRDto
            {
                Count = item.Count,
                UnitId = item.UnitId,
            }).ToListAsync();

        long lngAllCurrentPMCount = 0;
        List<RequestForGetCountRelateUnitBase> lstCountRelateUnitBase = new List<RequestForGetCountRelateUnitBase>();
        if (reqFrm.lstValues != null)
        {
            foreach (var Value in reqFrm.lstValues)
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
                    //if (!blnCheckFindThisProduct)
                    //{
                    clsProductModelStoreHouseReceiptValues ProductModelStoreHouseReceiptValues = new clsProductModelStoreHouseReceiptValues()
                    {
                        ProductModelStoreHouseReceiptId = ProductModelStoreHouseReceipt.ID,
                        ProductUnitId = Value.UnitId,
                        Count = Value.Count,
                        CreatorId = gCurrentUserId,
                        InsertDateTime = _now,
                        ProductModelStoreHouseReceiptReviewNumber = _review
                    };
                    _context.ProductModelStoreHouseReceiptValuess.Add(ProductModelStoreHouseReceiptValues);
                    //}
                    //else
                    //{
                    //    if (ItemFinded != null)
                    //    {
                    //        clsProductModelStoreHouseReceiptValues ProductModelStoreHouseReceiptValues = new clsProductModelStoreHouseReceiptValues()
                    //        {
                    //            ProductModelStoreHouseReceiptId = ItemFinded.ID,
                    //            ProductUnitId = Value.UnitId,
                    //            Count = Value.Count,
                    //            CreatorId = gCurrentUserId,
                    //            InsertDateTime = _now,
                    //            ProductModelStoreHouseReceiptReviewNumber = _review
                    //        };
                    //        _context.ProductModelStoreHouseReceiptValuess.Add(ProductModelStoreHouseReceiptValues);
                    //    }
                    //}
                    lngAllCurrentPMCount += Value.Count;


                    //List<GetAllCountRelateUnitBaseForInsertNewPMSHRDto> lstProductModelStoreHouseReceiptValues = _context.ProductModelStoreHouseReceiptValuess.Include(x => x.ProductModelStoreHouseReceipt)
                    //    .Where(x => x.ProductModelStoreHouseReceiptId == ProductModelStoreHouseReceipt.ID).AsEnumerable()
                    //    .Select(x => new GetAllCountRelateUnitBaseForInsertNewPMSHRDto()
                    //    {
                    //        Count = x.Count,
                    //        ProductUnitId = x.ProductUnitId
                    //    }).ToList();

                    lstCountRelateUnitBase.Add(new RequestForGetCountRelateUnitBase
                    {
                        Count = Value.Count,
                        ProductUnitId = Value.UnitId
                    });
                }
            }


            #region IsDoneCurrencyRound

            //Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
            //clsBaseInfo BaseInfo1 = lstBaseInfoAll.Single(x => x.ID == CurrentCurrencyId);
            //string CurrentCurrencyName = BaseInfo1.Name;

            //if (CurrentCurrencyName.ToLower() == "rial")
            //{
            //    blnIsDoneCurrencyRound = true;
            //}

            //if (storeHouseReceipt != null)
            //{
            //    string currentCurrencyName = storeHouseReceipt.StoreHouseReceiptOtherCurrencies.FirstOrDefault() != null ?
            //                                 storeHouseReceipt.StoreHouseReceiptOtherCurrencies.First().CurrencyType.Name : "";

            //    if (currentCurrencyName.ToLower() != "rial")
            //    {
            //        blnIsDoneCurrencyRound = false;
            //    }
            //    else if (currentCurrencyName.ToLower() == "rial")
            //    {
            //        blnIsDoneCurrencyRound = true;
            //    }
            //}
            #endregion


            //محاسبه هزینه کل محصول جاری
            AllCurrentPMPrice += lngAllCurrentPMCount * reqFrm.BuyPrice;

            if (blnAnswerBoolTCFAD != null)
            {
                ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
                if (blnAnswerBoolTCFAD.Value)
                {
                    if (reqFrm.Off != 0)
                    {
                        if (OffTypeNameCurrentPM == "%")
                        {
                            AllCurrentPMPrice -= (reqFrm.BuyPrice * lngAllCurrentPMCount * reqFrm.Off) / 100;
                        }
                        else if (OffTypeNameCurrentPM.ToLower() == "currency")
                        {
                            AllCurrentPMPrice -= lngAllCurrentPMCount * reqFrm.Off;
                        }
                    }

                    if (reqFrm.HasTaxAndToll == true)
                    {
                        if (TaxAndTollValueTypeCurrentPM == "%")
                            AllCurrentPMPrice += AllCurrentPMPrice * ((reqFrm.TaxValue + reqFrm.TollValue) / 100);
                        else if (TaxAndTollValueTypeCurrentPM.ToLower() == "currency")
                            AllCurrentPMPrice += lngAllCurrentPMCount * (reqFrm.TaxValue + reqFrm.TollValue);
                    }
                }
                else
                {
                    if (reqFrm.HasTaxAndToll == true)
                    {
                        if (TaxAndTollValueTypeCurrentPM == "%")
                            AllCurrentPMPrice += AllCurrentPMPrice * ((reqFrm.TaxValue + reqFrm.TollValue) / 100);
                        else if (TaxAndTollValueTypeCurrentPM.ToLower() == "currency")
                            AllCurrentPMPrice += lngAllCurrentPMCount * (reqFrm.TaxValue + reqFrm.TollValue);
                    }

                    if (reqFrm.Off != 0)
                    {
                        if (OffTypeNameCurrentPM == "%")
                        {
                            AllCurrentPMPrice -= (reqFrm.BuyPrice * lngAllCurrentPMCount * reqFrm.Off) / 100;
                        }
                        else if (OffTypeNameCurrentPM.ToLower() == "currency")
                        {
                            AllCurrentPMPrice -= lngAllCurrentPMCount * reqFrm.Off;
                        }
                    }
                }
            }

            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
            if (blnIsDoneCurrencyRound)
            {
                AllCurrentPMPrice = Math.Round(AllCurrentPMPrice == null ? 0 : AllCurrentPMPrice.Value);
            }
            AllCurrentPMPrice += reqFrm.CarryPrice == null ? 0 : reqFrm.CarryPrice.Value;
            //////


            //محاسبه مالیات جهت درج
            decimal TaxAndTollCalculated = CalculateTollAndTaxForProductModelStoreHouseReceipt.CalculateTollAndTax(new CalculateTollAndTaxForProductModelStoreHouseReceiptDto
            {
                TaxValue = reqFrm.TaxValue,
                TollValue = reqFrm.TollValue,
                BuyPrice = reqFrm.BuyPrice,
                HasTaxAndToll = reqFrm.HasTaxAndToll,
                Off = reqFrm.Off,
                OffTypeName = OffTypeName,
                OffOnCircular = 0,
                OffTypeOnCircularName = "%",
                Count = lngAllCurrentPMCount,
                TaxAndTollTypeName = TaxAndTollValueTypeName,
                blnAnswerBool = blnAnswerBoolTCFAD
            });
            decimal TaxAndTollCalculatedInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, TaxAndTollCalculated);

            //محاسبه تخفیف جهت درج
            decimal OffCalculated = CalculateOffForProductModelStoreHouseReceipt.CalculateOff(new CalculateTollAndTaxForProductModelStoreHouseReceiptDto
            {
                TaxValue = reqFrm.TaxValue,
                TollValue = reqFrm.TollValue,
                BuyPrice = reqFrm.BuyPrice,
                HasTaxAndToll = reqFrm.HasTaxAndToll,
                Off = reqFrm.Off,
                OffTypeName = OffTypeName,
                OffOnCircular = 0,
                OffTypeOnCircularName = "%",
                Count = lngAllCurrentPMCount,
                TaxAndTollTypeName = TaxAndTollValueTypeName,
                blnAnswerBool = blnAnswerBoolTCFAD
            });
            decimal OffCalculatedInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, OffCalculated);


            ProductModelStoreHouseReceipt.OffCalculated = OffCalculated;
            ProductModelStoreHouseReceipt.OffCalculatedInBaseCurrency = OffCalculatedInBaseCurrency;
            ProductModelStoreHouseReceipt.TaxAndTollCalculated = TaxAndTollCalculated;
            ProductModelStoreHouseReceipt.TaxAndTollCalculatedInBaseCurrency = TaxAndTollCalculatedInBaseCurrency;

            ProductModelStoreHouseReceipt.AllCount = lngAllCurrentPMCount;
            ProductModelStoreHouseReceipt.AllPrice = AllCurrentPMPrice;

            if (currencyConversionRate != null)
            {
                decimal AllFinalPriceCurrencyChange = clsChangeToCurrencyBase.Change(currencyConversionRate, AllCurrentPMPrice);
                ProductModelStoreHouseReceipt.AllPriceInBaseCurrency = AllFinalPriceCurrencyChange;
            }

            //List<Guid> lstProductModelId = new List<Guid>();
            //lstProductModelId.Add(ProductModelStoreHouseReceipt.ProductModelId);
            //lngAllCount = CountRelateUnitBaseService.Execute(_context, lstProductModelId, lstCountRelateUnitBase);
            //ProductModelStoreHouseReceipt.AllCount = lngAllCount;

            //decimal? PriceOffCurrentPM = clsCalculatePriceOffCurrentProduct.CalculatePriceOffCurrentProduct(_context,ProductModelStoreHouseReceipt);
            //ProductModelStoreHouseReceipt.AllPrice = PriceOffCurrentPM;

            ///محاسبه کل محصولات موجود در فاکتور خرید، غیر از محصول جاری
            GetTwoTypeFinalPriceForStorehouseReceipt FinalPriceForStorehouseReceipt =
            clsStoreHouseReceiptCalculateFinalPriceAndAllCount.Execute(_context, null, reqFrm.StoreHouseReceiptId, blnAnswerBoolTCFAD, blnIsDoneCurrencyRound);//, lstCountRelateUnitBase);
            long lngAllCountSHR = FinalPriceForStorehouseReceipt.AllCount;

            //clsStoreHouseReceipt storeHouseReceipt = _context.StoreHouseReceipts.Include(x=>x.OffOnStoreHouseReceiptType).Where(x => x.ID == reqFrm.StoreHouseReceiptId).FirstOrDefault();
            //if (storeHouseReceipt != null)
            //{
            //storeHouseReceipt.CountOfProductModel = lngAllCountSHR + lngAllCurrentPMCount;

            //decimal dCurrentProductPrice = 0;
            //decimal offOnStoreHouseReceipt = storeHouseReceipt == null ? 0 : storeHouseReceipt.OffOnStoreHouseReceipt;
            //string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
            //if (offOnStoreHouseReceiptTypeName == "%")
            //{
            //    decimal dPriceOffCurrentPM = PriceOffCurrentPM != null ? PriceOffCurrentPM.Value : 0;
            //    dCurrentProductPrice -= (dPriceOffCurrentPM * offOnStoreHouseReceipt) / 100;
            //}
            //else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
            //{
            //    dCurrentProductPrice -= offOnStoreHouseReceipt;
            //}

            //storeHouseReceipt.AllPrice = FinalPriceForStorehouseReceipt.FinalPriceWithoutFactorOff + PriceOffCurrentPM;


            ///محاسبه کل محصولات موجود در فاکتور خرید، غیر از محصول جاری
            //GetTwoTypeFinalPriceForStorehouseReceipt FinalPriceForStorehouseReceipt =
            //    clsStoreHouseReceiptCalculateFinalPriceAndAllCount.Execute(_context, ProductModelStoreHouseReceipt.ID, ProductModelStoreHouseReceipt.StoreHouseReceiptId, lstCountRelateUnitBase);


            if (storeHouseReceipt != null)
            {
                bool FixConfirm = storeHouseReceipt.Confirm == null ? false : storeHouseReceipt.Confirm.Value;
                if (FixConfirm)
                {
                    return new ResultDto<ResultInsertNewProductModelStoreHouseReceiptDto>()
                    {
                        Data = null,
                        IsSuccess = false,
                        Message = ConstantKeys.RecordConfirmed //"this record has confirmed,can not edit it",
                    };
                }

                storeHouseReceipt.CountOfProductModel = lngAllCurrentPMCount; //FinalPriceForStorehouseReceipt.AllCount + lngAllCurrentPMCount;

                //مجموع هزینه محصولات فاکتور و محصول جاری
                decimal? AllFinalPriceWithoutFactorOff = FinalPriceForStorehouseReceipt.FinalPriceWithoutFactorOff + AllCurrentPMPrice;
                ///هزینه بدون تخفیف فاکتور
                storeHouseReceipt.AllPrice = AllFinalPriceWithoutFactorOff;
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
            //}
        }

        //if (blnCheckFindThisProduct)
        //{
        //    ItemFinded.AllCount += lngAllCurrentPMCount;
        //    ItemFinded.AllPrice += AllCurrentPMPrice;
        //}
        //else
        //{
        _context.ProductModelStoreHouseReceipts.Add(ProductModelStoreHouseReceipt);
        //}
        await _context.SaveChangesAsync();

        string strMessage = ConstantKeys.InsertDoneSuccessfully;// "insert was done correctly";
        return new ResultDto<ResultInsertNewProductModelStoreHouseReceiptDto>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = new ResultInsertNewProductModelStoreHouseReceiptDto()
            {
                ProductModelStoreHouseReceiptId = ProductModelStoreHouseReceipt.ID
            }
        };
    }
}
