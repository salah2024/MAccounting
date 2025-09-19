using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Commands.UpdateStoreHouseReceipt;
using Accounting.Application.Services.Common.CalculateAveragePrice;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.Common.CheckPropertySubProperty;
using Accounting.Application.Services.Common.StorehouseReceiptAutoDocumenting;
using Accounting.Application.Services.Common.WorkFlowEvents;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouseReceipt;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.UpdateStoreHouseReceipt;

public class UpdateStoreHouseReceiptService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService,
    IMapper mapper) : IUpdateStoreHouseReceiptService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid gCurrentUserId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    private readonly DateTime dateTimeNow = dateTimeService.GetDateTimeNow();
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();
    //private readonly List<clsAccountingHead> lstAccountingHead = context.AccountingHeads.ToList();
    private readonly IMapper _mapper = mapper;
    private bool? blnAnswerBool = context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    //public UpdateStoreHouseReceiptService
    //{
    //    _context = context;
    //    _httpContextAccessor = httpContextAccessor;
    //    _dateTimeService = dateTimeService;
    //    _mapper = mapper;
    //}

    //private FinalPriceAndTaxAndTollValue GetFinalPrice(RequestForGetAllPriceDto Request)
    //{
    //    decimal? AllPrice = 0;
    //    decimal? BasePrice = Request.AllCountRelateUnitBase * Request.BuyPrice;
    //    AllPrice = BasePrice;
    //    FinalPriceAndTaxAndTollValue finalPriceAndTaxAndTollValue = new FinalPriceAndTaxAndTollValue();

    //    if (blnAnswerBool != null)
    //    {
    //        ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
    //        if (blnAnswerBool.Value)
    //        {
    //            if (Request.Off != 0)
    //            {
    //                if (Request.OffTypeName == "%")
    //                {
    //                    AllPrice -= (BasePrice * Request.Off) / 100;
    //                    //در صورتی که ارز ریال باشد، مبالغ رند میگردند
    //                    if (Request.blnIsDoneCurrencyRound)
    //                    {
    //                        AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
    //                    }
    //                }
    //                else if (Request.OffTypeName.ToLower() == "currency")
    //                {
    //                    AllPrice -= Request.AllCountRelateUnitBase * Request.Off;
    //                }
    //            }
    //            if (Request.HasTaxAndToll == true)
    //            {
    //                if (Request.TaxAndTollValueTypeName != null)
    //                {
    //                    if (Request.TaxAndTollValueTypeName == "%")
    //                    {
    //                        AllPrice += AllPrice * ((Request.TaxValue + Request.TollValue) / 100);
    //                        //در صورتی که ارز ریال باشد، مبالغ رند میگردند
    //                        if (Request.blnIsDoneCurrencyRound)
    //                        {
    //                            AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
    //                        }
    //                    }
    //                    else if (Request.TaxAndTollValueTypeName.ToLower() == "currency")
    //                        AllPrice += Request.TaxValue + Request.TollValue;
    //                }

    //                decimal dTaxValue = Request.TaxValue == null ? 0 : Request.TaxValue.Value;
    //                decimal dTollValue = Request.TollValue == null ? 0 : Request.TollValue.Value;
    //                finalPriceAndTaxAndTollValue.TaxAndTollTitle = (dTaxValue + dTollValue).ToString("0");
    //                finalPriceAndTaxAndTollValue.TaxAndTollTypeName = Request.TaxAndTollValueTypeName;
    //            }
    //        }
    //        else
    //        {
    //            if (Request.HasTaxAndToll == true)
    //            {
    //                if (Request.TaxAndTollValueTypeName != null)
    //                {
    //                    if (Request.TaxAndTollValueTypeName == "%")
    //                    {
    //                        AllPrice += AllPrice * ((Request.TaxValue + Request.TollValue) / 100);
    //                        //در صورتی که ارز ریال باشد، مبالغ رند میگردند
    //                        if (Request.blnIsDoneCurrencyRound)
    //                        {
    //                            AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
    //                        }
    //                    }
    //                    else if (Request.TaxAndTollValueTypeName.ToLower() == "currency")
    //                        AllPrice += Request.TaxValue + Request.TollValue;
    //                }

    //                decimal dTaxValue = Request.TaxValue == null ? 0 : Request.TaxValue.Value;
    //                decimal dTollValue = Request.TollValue == null ? 0 : Request.TollValue.Value;
    //                finalPriceAndTaxAndTollValue.TaxAndTollTitle = (dTaxValue + dTollValue).ToString("0");
    //                finalPriceAndTaxAndTollValue.TaxAndTollTypeName = Request.TaxAndTollValueTypeName;
    //            }
    //            if (Request.Off != 0)
    //            {
    //                if (Request.OffTypeName == "%")
    //                {
    //                    AllPrice -= (BasePrice * Request.Off) / 100;
    //                    //در صورتی که ارز ریال باشد، مبالغ رند میگردند
    //                    if (Request.blnIsDoneCurrencyRound)
    //                    {
    //                        AllPrice = Math.Round(AllPrice != null ? AllPrice.Value : 0);
    //                    }
    //                }
    //                else if (Request.OffTypeName.ToLower() == "currency")
    //                {
    //                    AllPrice -= Request.AllCountRelateUnitBase * Request.Off;
    //                }
    //            }
    //        }
    //    }
    //    AllPrice += Request.CarryPrice == null ? 0 : Request.CarryPrice;
    //    finalPriceAndTaxAndTollValue.FinalPrice = AllPrice;
    //    return finalPriceAndTaxAndTollValue;
    //}

    //private decimal CalculateAveragePrice(decimal dCurrentPrice)
    //{
    //    int intCount = _context.ProductModelStockHistories.Count();
    //    decimal dBuyPrice = _context.ProductModelStockHistories.Sum(x => x.BuyPrice);
    //    decimal dAll = dBuyPrice + dCurrentPrice;
    //    decimal dAvg = dAll / (intCount + 1);
    //    return dAvg;
    //}

    public ResultDto UpdateStoreHouseReceipt(UpdateStoreHouseReceiptFrm reqFrm,bool IsTemp)
    {
        //clsUserInfo currentUser = _context.Users.Where(x => x.Id == gCurrentUserId).FirstOrDefault();

        //var ProductModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts
        //    .Where(x => x.StoreHouseReceiptId == reqFrm.StoreHouseReceiptId)
        //    .Select(p => new AllProductModelStoreHouseReceiptDto()
        //    {
        //        BuyPrice = p.BuyPrice,
        //        CarryPrice = p.CarryPrice,
        //        HasTaxAndToll = p.HasTaxAndToll,
        //        Off = p.Off,
        //        OffTypeName = p.OffType.Name,
        //        TaxValue = p.TaxValue,
        //        TollValue = p.TollValue,
        //        AllCountRelateUnitBase = p.AllCount,
        //    }).ToList();

        //var qryProductModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts
        //    .Where(x => x.StoreHouseReceiptId == reqFrm.StoreHouseReceiptId)
        //  .Select(p => new AllProductModelStoreHouseReceiptDto()
        //  {
        //      BuyPrice = p.BuyPrice,
        //      CarryPrice = p.CarryPrice,
        //      Off = p.Off,
        //      OffTypeName = p.OffType.Name,
        //      HasTaxAndToll = p.HasTaxAndToll,
        //      TaxValue = p.TaxValue == null ? 0 : p.TaxValue,
        //      TollValue = p.TollValue == null ? 0 : p.TollValue,
        //      TaxAndTollValueTypeName = p.TaxAndTollType == null ? "" : p.TaxAndTollType.Name,
        //      AllCountRelateUnitBase = p.AllCount,
        //  }).AsQueryable();
        //var ProductModelStoreHouseReceipt = qryProductModelStoreHouseReceipt.ToList();



        #region IsDoneCurrencyRound
        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        List<clsBaseInfo> lstBaseInfoAll = _context.BaseInfos.Include(x => x.BaseInfoType).Include(x => x.BaseInfoTranslates).ToList();

        clsBaseInfo BaseInfo1 = lstBaseInfoAll.First(x => x.ID == CurrentCurrencyId);
        string CurrentCurrencyName = BaseInfo1.Name;

        //در صورنی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
        bool blnIsDoneCurrencyRound = false;
        bool blnIsDoneCurrencyChange = false;
        if (CurrentCurrencyName.ToLower() == "rial")
        {
            blnIsDoneCurrencyRound = true;
        }

        Guid? FromCurrency = new Guid();
        Guid? ToCurrency = new Guid();

        if (reqFrm.OtherCurrencyTypeId != null)
        {
            string currentCurrencyName = lstBaseInfoAll.FirstOrDefault(x => x.ID == reqFrm.OtherCurrencyTypeId) != null ?
                lstBaseInfoAll.First(x => x.ID == reqFrm.OtherCurrencyTypeId).Name : "";

            if (currentCurrencyName.ToLower() != "rial")
            {
                blnIsDoneCurrencyRound = false;
            }
            else if (currentCurrencyName.ToLower() == "rial")
            {
                blnIsDoneCurrencyRound = true;
            }
        }
        #endregion

        decimal? AllFinalPrice = 0;
        decimal? AllFinalPriceWithOff = 0;

        decimal? AllFinalPriceCurrencyChange = 0;
        decimal? AllFinalPriceWithOffCurrencyChange = 0;

        long AllCount = 0;
        GetTwoTypeFinalPriceForStorehouseReceipt FinalPrice = clsGetFinalPriceForStorehouseReceipt.GetFinalPrice(_context, reqFrm.StoreHouseReceiptId, reqFrm, blnAnswerBool, blnIsDoneCurrencyRound);
        AllCount = FinalPrice.AllCount;
        AllFinalPrice = FinalPrice.FinalPriceWithoutFactorOff;
        AllFinalPriceWithOff = FinalPrice.FinalPriceWithFactorOff;
        //foreach (var item in ProductModelStoreHouseReceipt)
        //{
        //    item.finalPriceAndTaxAndTollValue = GetFinalPrice(new RequestForGetAllPriceDto
        //    {
        //        BuyPrice = item.BuyPrice,
        //        CarryPrice = item.CarryPrice,
        //        HasTaxAndToll = item.HasTaxAndToll,
        //        Off = item.Off,
        //        OffTypeName = item.OffTypeName,
        //        AllCountRelateUnitBase = item.AllCountRelateUnitBase,
        //        TaxValue = item.TaxValue,
        //        TollValue = item.TollValue,
        //        TaxAndTollValueTypeName = item.TaxAndTollValueTypeName
        //    });
        //    AllCount += item.AllCountRelateUnitBase;
        //    AllFinalPrice += item.finalPriceAndTaxAndTollValue.FinalPrice == null ? 0 : item.finalPriceAndTaxAndTollValue.FinalPrice;
        //}

        ///وقتی که نحوه پرداخت بستانکاری، نقدی، کارت به کارت، کارتخوان باشد نیازی به بررسی صحت مقادیر نمیباشد چون کل مقدار برای نوع پرداخت انتخابی ثبت میشود
        ///ولی هنگامی که نحوه پرداخت چک باشد، بایستی مقدار جمع برگه چک ها از مبلغ کل بیشتر نباشد
        ///هنگامی که نحوه پرداخت ترکیبی باشد، بایستی جمع مبالغ ترکیبی از مبلغ کل بیشتر نباشد
        ///همچنین جمع مبالغ برگه چک ها از کل مبلغ چک نیز بیشتر نباشد
        ///
        //var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
        string PayingType = lstBaseInfoAll.Where(x => x.ID == reqFrm.StoreHouseReceiptPayingTypeId).FirstOrDefault() != null ?
                            lstBaseInfoAll.Where(x => x.ID == reqFrm.StoreHouseReceiptPayingTypeId).First().Name : "";

        switch (PayingType)
        {
            case "cheque":
                {
                    if (reqFrm.lstStoreHouseReceiptChequePaper != null)
                    {
                        if (reqFrm.lstStoreHouseReceiptChequePaper.Count != 0)
                        {
                            decimal AllPriceCheque = 0;
                            foreach (var item in reqFrm.lstStoreHouseReceiptChequePaper)
                            {
                                AllPriceCheque += item.Value;
                            }

                            if (AllPriceCheque > AllFinalPrice)
                            {
                                return new ResultDto()
                                {
                                    IsSuccess = false,
                                    Message = "cheque prices greater than all factor price"
                                };
                            }
                        }
                        else
                        {
                            return new ResultDto()
                            {
                                IsSuccess = false,
                                Message = "please sending cheque paper"
                            };
                        }
                    }
                    else
                    {
                        return new ResultDto()
                        {
                            IsSuccess = false,
                            Message = "please sending cheque paper"
                        };
                    }
                    break;
                }
            case "mixed":
                {
                    if (reqFrm.lstPayingTypeMix != null)
                    {
                        decimal AllPriceMix = 0;
                        foreach (var item in reqFrm.lstPayingTypeMix)
                        {
                            AllPriceMix += item.ValuePrice;
                            decimal AllPriceChequePaper = 0;
                            PayingType = lstBaseInfoAll.Where(x => x.ID == item.PayingTypeId).FirstOrDefault() != null ?
                                         lstBaseInfoAll.Where(x => x.ID == item.PayingTypeId).First().Name.ToLower() : "";
                            if (PayingType.ToLower() == "cheque")
                            {
                                if (item.ValuePrice != 0)
                                {
                                    if (item.lstPayingTypeMixChequePaper != null)
                                    {
                                        if (item.lstPayingTypeMixChequePaper.Count != 0)
                                        {
                                            foreach (var ChequePaper in item.lstPayingTypeMixChequePaper)
                                            {
                                                AllPriceChequePaper += ChequePaper.Value;
                                            }
                                            if (AllPriceChequePaper > item.ValuePrice)
                                            {
                                                return new ResultDto()
                                                {
                                                    IsSuccess = false,
                                                    Message = "cheque paper prices greater than all cheque value"
                                                };
                                            }
                                        }
                                        else
                                        {
                                            return new ResultDto()
                                            {
                                                IsSuccess = false,
                                                Message = "please sending cheque paper"
                                            };
                                        }
                                    }
                                    else
                                    {
                                        return new ResultDto()
                                        {
                                            IsSuccess = false,
                                            Message = "please sending cheque paper"
                                        };
                                    }
                                }
                            }
                        }

                        if (AllPriceMix > AllFinalPrice)
                        {
                            return new ResultDto()
                            {
                                IsSuccess = false,
                                Message = "max prices greater than all factor price"
                            };
                        }
                    }
                    break;
                }
        }

        //bool HasUser = _context.Users.Any(x => x.Id == reqFrm.UserInfoId);
        clsUserInfo? userInfo = _context.Users.Where(x => x.Id == reqFrm.UserInfoId).FirstOrDefault();
        //if (!HasUser)
        if (userInfo == null)
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.SellerNotFound //"the seller can not be found"
            };
        }

        if (reqFrm.lstAccountingHeadForStoreHouseReceipt != null)
        {
            if (reqFrm.lstAccountingHeadForStoreHouseReceipt.Count != 0)
            {
                bool blnCheckAHIsNotNode = false;
                string strAHIsNotNodeName = "";
                foreach (var reqForm in reqFrm.lstAccountingHeadForStoreHouseReceipt)
                {
                    bool hasChild = _context.AccountingHeads.Any(x => x.ParentId == reqForm.AccountingHeadId);
                    if (hasChild)
                    {
                        blnCheckAHIsNotNode = true;
                        clsAccountingHead? AH = _context.AccountingHeads.Where(x => x.ID == reqForm.AccountingHeadId).FirstOrDefault();
                        strAHIsNotNodeName += AH != null ? AH.Name : "" + " , ";
                    }
                }

                if (blnCheckAHIsNotNode)
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "the selected AccountingHead is not Node , " + strAHIsNotNodeName
                    };
                }
            }
        }
        clsStoreHouseReceipt? result = _context.StoreHouseReceipts.FirstOrDefault(c => c.ID == reqFrm.StoreHouseReceiptId);
        if (result != null)
        {
            bool FixConfirm = result.Confirm == null ? false : result.Confirm.Value;
            if (FixConfirm)
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = ConstantKeys.RecordConfirmed
                };
            }

            long SRReview = result.review == 0 ? 1 : result.review + 1;

            bool RepeatCode = _context.StoreHouseReceipts.Any(x => x.Code == reqFrm.Code && x.ID != result.ID);
            if (RepeatCode)
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = ConstantKeys.CodeRepeated //"the entered code is repeated",
                };
            }



            clsStoreHouseReceiptOtherCurrency? OtherCurrency = _context.StoreHouseReceiptOtherCurrencies.FirstOrDefault(x => x.StoreHouseReceiptId == reqFrm.StoreHouseReceiptId);
            if (OtherCurrency != null)
            {
                //در صورتی که ارز ارسالی با ارزی که قبلا در سیستم درج شده است متفاوت باشد قبلی را حذف کن
                if (OtherCurrency.CurrencyTypeId != reqFrm.OtherCurrencyTypeId)
                {
                    OtherCurrency.RemoveDateTime = dateTimeNow;
                    OtherCurrency.IsDeleted = true;
                    OtherCurrency.DeleterId = gCurrentUserId;
                }
            }

            //if (reqFrm.OtherCurrencyTypeId != null)
            //{
            //var QuestionSetting = _context.QuestionSettings
            //    .Where(x => x.Abbreviation.ToUpper() == "CCCS")
            //    .Select(QS => new QuestionSettingCurrentCurrencyForInsertStoreHouseReceiptDto
            //    {
            //        CurrencyTypeId = QS.Settings.FirstOrDefault() != null ? QS.Settings.First().AnswerInBaseInfoId : new Guid(),
            //    }).FirstOrDefault();

            //در صورتی که ارز ارسالی با ارزی که قبلا در سیستم درج شده است متفاوت باشد و با ارز جاری سیستم یکی نباشد، ارز ارسالی را درج کن
            if (OtherCurrency != null)
            {
                //if (QuestionSetting != null)
                //{
                //if ((reqFrm.OtherCurrencyTypeId != QuestionSetting.CurrencyTypeId) && (OtherCurrency.CurrencyTypeId != reqFrm.OtherCurrencyTypeId))
                if (OtherCurrency.CurrencyTypeId != reqFrm.OtherCurrencyTypeId)
                {
                    if ((reqFrm.OtherCurrencyTypeId != CurrentCurrencyId))
                    {
                        blnIsDoneCurrencyChange = true;
                        //FromCurrency = QuestionSetting.CurrencyTypeId;
                        //ToCurrency = reqFrm.OtherCurrencyTypeId;

                        clsStoreHouseReceiptOtherCurrency productModelStoreHouseReceiptOtherCurrency
                            = new clsStoreHouseReceiptOtherCurrency
                            {
                                StoreHouseReceiptId = reqFrm.StoreHouseReceiptId,
                                CurrencyTypeId = reqFrm.OtherCurrencyTypeId,
                                CreatorId = gCurrentUserId,
                                InsertDateTime = dateTimeNow,
                                StoreHouseReceiptReviewNumber = SRReview
                            };
                        _context.StoreHouseReceiptOtherCurrencies.Add(productModelStoreHouseReceiptOtherCurrency);
                    }
                }
                else
                {
                    blnIsDoneCurrencyChange = true;
                }
                //}
            }
            else
            {
                //if (QuestionSetting != null)
                //{
                //if (reqFrm.OtherCurrencyTypeId != QuestionSetting.CurrencyTypeId)
                if (reqFrm.OtherCurrencyTypeId != CurrentCurrencyId)
                {
                    //FromCurrency = QuestionSetting.CurrencyTypeId;

                    blnIsDoneCurrencyChange = true;
                    clsStoreHouseReceiptOtherCurrency productModelStoreHouseReceiptOtherCurrency
                        = new clsStoreHouseReceiptOtherCurrency
                        {
                            StoreHouseReceiptId = reqFrm.StoreHouseReceiptId,
                            CurrencyTypeId = reqFrm.OtherCurrencyTypeId,
                            CreatorId = gCurrentUserId,
                            InsertDateTime = dateTimeNow,
                            StoreHouseReceiptReviewNumber = SRReview
                        };
                    _context.StoreHouseReceiptOtherCurrencies.Add(productModelStoreHouseReceiptOtherCurrency);
                }
                //}
            }
            //}

            clsCurrencyConversionRate? currencyConversionRate = null;
            if (blnIsDoneCurrencyChange)
            {
                FromCurrency = CurrentCurrencyId;
                ToCurrency = reqFrm.OtherCurrencyTypeId;
                CurrencyEnum enumFromCurrency = CurrencyEnum.Rial;
                clsBaseInfo? BIFromCurrency = lstBaseInfoAll.FirstOrDefault(x => x.ID == FromCurrency);
                if (BIFromCurrency != null)
                {
                    switch (BIFromCurrency.Name.ToLower())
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
                }

                /////
                CurrencyEnum enumToCurrency = CurrencyEnum.Rial;
                clsBaseInfo? BIToCurrency = lstBaseInfoAll.FirstOrDefault(x => x.ID == ToCurrency);
                if (BIToCurrency != null)
                {
                    switch (BIToCurrency.Name.ToLower())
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
                }

                currencyConversionRate = _context.CurrencyConversionRates.FirstOrDefault(x => x.IsActive == true && x.FromCurrency == enumFromCurrency && x.ToCurrency == enumToCurrency);
                //if (currencyConversionRate != null)
                //{
                //    AllFinalPriceCurrencyChange = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPrice);
                //    AllFinalPriceWithOffCurrencyChange = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPriceWithOff);
                //}
            }


            clsStoreHouseReceiptHistory storeHouseReceiptHistory = new clsStoreHouseReceiptHistory
            {
                AllPrice = result.AllPrice,
                AllPriceInBaseCurrency = result.AllPriceInBaseCurrency,
                CarryPrice = result.CarryPrice,
                CarryPriceInBaseCurrency = result.CarryPriceInBaseCurrency,
                CarryPriceTypeId = result.CarryPriceTypeId,
                Code = result.Code,
                Confirm = result.Confirm,
                CountOfProductModel = result.CountOfProductModel,
                CreatorId = gCurrentUserId,
                InsertDateTime = dateTimeNow,
                Description = result.Description,
                DocumentNumber = result.DocumentNumber,
                IsCarryPriceByOur = result.IsCarryPriceByOur,
                IsTemp = result.IsTemp,
                NumOfDoc = result.NumOfDoc,
                OffOnStoreHouseReceiptTypeId = result.OffOnStoreHouseReceiptTypeId,
                PayingDate = result.PayingDate,
                PayingStatus = result.PayingStatus,
                OffOnStoreHouseReceipt = result.OffOnStoreHouseReceipt,
                OffOnStoreHouseReceiptInBaseCurrency = result.OffOnStoreHouseReceiptInBaseCurrency,
                review = result.review,
                ReceiptDate = result.ReceiptDate,
                StoreHouseReceiptDate = result.StoreHouseReceiptDate,
                SupplierFactorCode = result.SupplierFactorCode,
                UserInfoId = result.UserInfoId,
                StoreHouseReceiptId = result.ID,
                StorehouseReceiptTypeId = result.StorehouseReceiptTypeId,
                StoreHouseReceiptPayingTypeId = result.StoreHouseReceiptPayingTypeId,
            };
            _context.StoreHouseReceiptHistories.Add(storeHouseReceiptHistory);

            //storeHouseReceiptHistory = _mapper.Map(result, storeHouseReceiptHistory);

            clsBaseInfo? OffType = lstBaseInfoAll.FirstOrDefault(x => x.ID == reqFrm.OffOnStoreHouseReceiptTypeId);
            string OffTypeName = "";
            if (OffType != null)
            {
                OffTypeName = OffType.Name;
            }

            decimal OffOnStoreHouseReceiptInBaseCurrency = 0;
            decimal CarryPriceInBaseCurrency = 0;
            if (currencyConversionRate != null)
            {
                AllFinalPriceCurrencyChange = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPrice);
                AllFinalPriceWithOffCurrencyChange = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPriceWithOff);

                ///در صورتی که نوع تخفیف درصد باشد دیگر نیازی به محاسبه بر حسب ارز جاری سیستم نمیباشد
                if (OffTypeName != "%")
                    OffOnStoreHouseReceiptInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, reqFrm.OffOnStoreHouseReceipt);
                else
                    OffOnStoreHouseReceiptInBaseCurrency = reqFrm.OffOnStoreHouseReceipt;

                CarryPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, reqFrm.CarryPrice);
            }


            //کد بایستی قابل تغییر باشد، موقتا غیر فعال شده است
            //result.Code = reqFrm.Code;
            result.StoreHouseReceiptDate = reqFrm.StoreHouseReceiptDate;
            result.SupplierFactorCode = reqFrm.SupplierFactorCode;
            result.ReceiptDate = reqFrm.ReceiptDate;
            result.StorehouseReceiptTypeId = reqFrm.StoreHouseReceiptTypeId;
            result.UserInfoId = reqFrm.UserInfoId;
            result.OffOnStoreHouseReceipt = reqFrm.OffOnStoreHouseReceipt;
            result.OffOnStoreHouseReceiptInBaseCurrency = OffOnStoreHouseReceiptInBaseCurrency;
            result.OffOnStoreHouseReceiptTypeId = reqFrm.OffOnStoreHouseReceiptTypeId;
            result.CarryPriceTypeId = reqFrm.CarryPriceTypeId;
            result.CarryPrice = reqFrm.CarryPrice;
            result.CarryPriceInBaseCurrency = CarryPriceInBaseCurrency;
            result.AllPrice = AllFinalPrice;
            result.AllPriceInBaseCurrency = AllFinalPriceCurrencyChange;
            result.AllPriceWithFactorOff = AllFinalPriceWithOff;
            result.AllPriceWithFactorOffInBaseCurrency = AllFinalPriceWithOffCurrencyChange;
            result.CountOfProductModel = AllCount;
            result.StoreHouseReceiptPayingTypeId = reqFrm.StoreHouseReceiptPayingTypeId;
            result.DocumentNumber = reqFrm.DocumentNumber;
            result.NumOfDoc = reqFrm.NumOfDoc;
            result.Description = reqFrm.Description;
            result.UpdateDateTime = dateTimeNow;
            result.IsCarryPriceByOur = reqFrm.IsCarryPriceByOur;
            result.IsUpdate = true;
            result.review = SRReview;
            result.IsTemp = false;
            result.UpdaterId = gCurrentUserId;
            result.TCFAD = blnAnswerBool;

            List<clsProductModelStoreHouseReceipt> lstPMSHR = _context.ProductModelStoreHouseReceipts.Include(x => x.ProductModelStoreHouseReceiptPropertySubProperties).Where(x => x.StoreHouseReceiptId == reqFrm.StoreHouseReceiptId).ToList();
            if (reqFrm.IsCarryPriceByOur != null)
            {
                if (reqFrm.IsCarryPriceByOur.Value)
                {
                    if (reqFrm.CarryPrice == 0)
                    {
                        //List<clsProductModelStoreHouseReceipt> lstPMSHR = _context.ProductModelStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == reqFrm.StoreHouseReceiptId).ToList();
                        foreach (var item in lstPMSHR)
                        {
                            item.CarryPrice = 0;
                        }
                    }
                    //var divideBetweenProducts = AllBaseInfo.Where(i => i.BaseInfoType.Name.ToLower() == "carrypricetype"
                    //                                                                            && i.Name.ToLower() == "divide between products").SingleOrDefault().ID;
                    //if (divideBetweenProducts == reqFrm.CarryPriceTypeId)
                    //{
                    //    var AllProductModel = _context.ProductModelStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == result.ID).ToList();
                    //    //foreach (var productModel in AllProductModel)
                    //    //{
                    //    //    //productModel.AllCount
                    //    //}
                    //}
                }
            }

            //کل محصولات جاری فاکتور بایستی ریویو آنها گرفته شود
            //و در جدول میانی تاریخچه فاکتور و محصولات فاکتور درج گردد
            //در این جدول درج میگردد
            //tblStoreHouseReceiptHistoryProductModelSHRReview
            foreach (var item in lstPMSHR)
            {
                clsStoreHouseReceiptHistoryProductModelSHRReview SHRHistoryPMReview = new clsStoreHouseReceiptHistoryProductModelSHRReview
                {
                    ProductModelStoreHouseReceiptId = item.ID,
                    StoreHouseReceiptHistoryId = storeHouseReceiptHistory.ID,
                    ProductModelStoreHouseReceiptReview = item.review,
                    InsertDateTime = dateTimeNow,
                    CreatorId = gCurrentUserId,
                };
                _context.StoreHouseReceiptHistoryProductModelSHRReviews.Add(SHRHistoryPMReview);
            }
            //List<clsStoreHouseReceiptDocs> StoreHouseReceiptDocs =
            //    _context.StoreHouseReceiptDocses.Where(x => x.StorehouseReceiptId == reqFrm.StoreHouseReceiptId).ToList();
            //if (reqFrm.lstSHRDocs != null)
            //{
            //    foreach (var item in reqFrm.lstSHRDocs)
            //    {
            //        clsStoreHouseReceiptDocs storeHouseReceiptDocs = new clsStoreHouseReceiptDocs
            //        {
            //            StorehouseReceiptId = reqFrm.StoreHouseReceiptId,
            //            DocDate = item.DocDate,
            //            DocName = item.DocName,
            //            DocNum = item.DocNum,
            //            DocTypeId = item.DocTypeId,
            //            Description = item.Description,
            //        };
            //        _context.StoreHouseReceiptDocses.Add(storeHouseReceiptDocs);
            //    }
            //}

            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefault =
                _context.AccountingHeadDefaultForRecieptses.Where(x => x.IsActive == true).ToList();

            List<clsStoreHouseReceiptPayingTypeMixed> lstPayingTypeMix = _context.StoreHouseReceiptPayingTypeMixeds
                                                                         .Include(x => x.PayingType).Where(x => x.StoreHouseReceiptId == reqFrm.StoreHouseReceiptId).ToList();
            Guid gPayingTypeChequeId = lstBaseInfoAll.Where(i => i.BaseInfoType.Name.ToLower() == "StorehouseReceiptPayingType".ToLower()
                                                                            && i.Name.ToLower() == "cheque").FirstOrDefault() != null ?
                                       lstBaseInfoAll.Where(i => i.BaseInfoType.Name.ToLower() == "StorehouseReceiptPayingType".ToLower()
                                                                            && i.Name.ToLower() == "cheque").First().ID : new Guid();

            //Guid gPayingTypeChequeId = new Guid();
            //decimal PayingTypeCheque = 0;
            long lngPayingTypeMixedChequePaperReview = 1;
            if (lstPayingTypeMix.Count != 0)
            {
                foreach (var item in lstPayingTypeMix)
                {
                    //var PayingType = item.PayingType.Name.ToLower();
                    //if (PayingType == "cheque")
                    //{
                    //    gPayingTypeChequeId = item.PayingTypeId;
                    //}
                    item.IsDeleted = true;
                    item.RemoveDateTime = dateTimeNow;
                    item.DeleterId = gCurrentUserId;
                    //List<clsStoreHouseReceiptPayingTypeMixedDocsMedia> StoreHouseReceiptPayingTypeMixedDocs
                    //    = _context.StoreHouseReceiptPayingTypeMixedDocses.Where(x => x.StoreHouseReceiptPayingTypeMixedId
                    //    == item.ID).ToList();
                    //foreach (var SHRPTMD in StoreHouseReceiptPayingTypeMixedDocs)
                    //{
                    //    SHRPTMD.IsDeleted = true;
                    //    SHRPTMD.RemoveDateTime = DateTime.Now;
                    //}
                    List<clsAccountingHeadStoreHouseReceiptPayingTypeMixed> AccountingHeadStoreHouseReceiptPayingTypeMixeds
                        = _context.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Where(x => x.StoreHouseReceiptPayingTypeMixedId
                            == item.ID).ToList();
                    foreach (var AHSHRPTM in AccountingHeadStoreHouseReceiptPayingTypeMixeds)
                    {
                        AHSHRPTM.IsDeleted = true;
                        AHSHRPTM.RemoveDateTime = dateTimeNow;
                        AHSHRPTM.DeleterId = gCurrentUserId;
                    }

                    ///ممکن است یکی از حالات پرداخت ترکیبی حالت چک باشد، در این صورت آن حالت را حذف میکند، و در پایین، چکهای جدید را درج مینماید
                    List<clsStoreHouseReceiptPayingTypeMixedChequePaper> StoreHouseReceiptPayingTypeMixedChequePapers
                        = _context.StoreHouseReceiptPayingTypeMixedChequePapers.Where(x => x.StorehouseReceiptPayingTypeMixedId
                            == item.ID).ToList();

                    if (StoreHouseReceiptPayingTypeMixedChequePapers.Count != 0)
                    {
                        ///ریویو چک جاری ذخیره نموده و در تاریخچه استفاده مینماید
                        lngPayingTypeMixedChequePaperReview = StoreHouseReceiptPayingTypeMixedChequePapers.First().review + 1;
                        foreach (var SHRPTMCP in StoreHouseReceiptPayingTypeMixedChequePapers)
                        {
                            clsStoreHouseReceiptHistoryPayingTypeMixedChequePaperReview storeHouseReceiptHistoryPayingTypeMixedChequePaperReview =
                                new clsStoreHouseReceiptHistoryPayingTypeMixedChequePaperReview
                                {
                                    ChequePaperStoreHouseReceiptReview = SHRPTMCP.review,
                                    StoreHouseReceiptHistoryId = storeHouseReceiptHistory.ID,
                                    StoreHouseReceiptPayingTypeMixedChequePaperId = SHRPTMCP.ID,
                                    CreatorId = gCurrentUserId,
                                    InsertDateTime = dateTimeNow,
                                };
                            _context.StoreHouseReceiptHistoryPayingTypeMixedChequePaperReviews.Add(storeHouseReceiptHistoryPayingTypeMixedChequePaperReview);

                            SHRPTMCP.IsDeleted = true;
                            SHRPTMCP.RemoveDateTime = dateTimeNow;
                            SHRPTMCP.DeleterId = gCurrentUserId;
                        }
                    }
                }
            }
            //decimal AllPriceTypeMix = 0;
            if (reqFrm.lstPayingTypeMix != null)
            {
                if (reqFrm.lstPayingTypeMix.Count != 0)
                {
                    foreach (var PayingTypeMix in reqFrm.lstPayingTypeMix)
                    {
                        ///مبلغ نحوه پرداخت چک را پیدا میکند
                        //if (PayingTypeMix.PayingTypeId == gPayingTypeChequeId)
                        //{
                        //    PayingTypeCheque = PayingTypeMix.ValuePrice;
                        //}

                        var StoreHouseReceiptPayingTypeMixedValue = clsChangeToCurrencyBase.Change(currencyConversionRate, PayingTypeMix.ValuePrice);

                        Guid StoreHouseReceiptPayingTypeMixedID = Guid.NewGuid();
                        clsStoreHouseReceiptPayingTypeMixed storeHouseReceiptPayingTypeMixed
                            = new clsStoreHouseReceiptPayingTypeMixed
                            {
                                ID = StoreHouseReceiptPayingTypeMixedID,
                                StoreHouseReceiptId = reqFrm.StoreHouseReceiptId,
                                PayingTypeId = PayingTypeMix.PayingTypeId,
                                ValuePrice = PayingTypeMix.ValuePrice,
                                ValuePriceInBaseCurrency = StoreHouseReceiptPayingTypeMixedValue,
                                NumOfDoc = PayingTypeMix.NumOfDoc,
                                InsertDateTime = dateTimeNow,
                                CreatorId = gCurrentUserId,
                                StoreHouseReceiptReviewNumber = SRReview
                            };
                        ///جمع کل مقادیر جهت بررسی اینکه از مقدار کل بیشتر نباشد
                        //AllPriceTypeMix += PayingTypeMix.ValuePrice;
                        _context.StoreHouseReceiptPayingTypeMixeds.Add(storeHouseReceiptPayingTypeMixed);
                        //if (PayingTypeMix.lstPTMDocs != null)
                        //{
                        //    foreach (var PTMDoc in PayingTypeMix.lstPTMDocs)
                        //    {
                        //        clsStoreHouseReceiptPayingTypeMixedDocsMedia storeHouseReceiptPayingTypeMixedDocs
                        //            = new clsStoreHouseReceiptPayingTypeMixedDocsMedia
                        //            {
                        //                StoreHouseReceiptPayingTypeMixedId = StoreHouseReceiptPayingTypeMixedID,
                        //                DocName = PTMDoc.DocName,
                        //                DocDate = PTMDoc.DocDate,
                        //                Description = PTMDoc.Description,
                        //                DocTypeId = PTMDoc.DocTypeId,
                        //            };
                        //        _context.StoreHouseReceiptPayingTypeMixedDocses.Add(storeHouseReceiptPayingTypeMixedDocs);
                        //    }
                        //}
                        if (PayingTypeMix.lstAHSHRPM != null)
                        {
                            foreach (var AHSHRPM in PayingTypeMix.lstAHSHRPM)
                            {
                                foreach (var item in lstAccountingHeadDefault)
                                {
                                    if (AHSHRPM.QuestionSettingId == item.QuestionSettingId)
                                    {
                                        if (AHSHRPM.AccountingHeadId != item.AccountingHeadId)//Default is Changes
                                        {
                                            clsAccountingHeadStoreHouseReceiptPayingTypeMixed accountingHeadStoreHouseReceiptPayingTypeMixed = new clsAccountingHeadStoreHouseReceiptPayingTypeMixed
                                            {
                                                QuestionSettingId = AHSHRPM.QuestionSettingId,
                                                AccountingHeadId = AHSHRPM.AccountingHeadId,
                                                StoreHouseReceiptPayingTypeMixedId = StoreHouseReceiptPayingTypeMixedID,
                                                InsertDateTime = dateTimeNow,
                                                CreatorId = gCurrentUserId,
                                                StoreHouseReceiptReviewNumber = SRReview
                                            };
                                            _context.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Add(accountingHeadStoreHouseReceiptPayingTypeMixed);
                                        }
                                    }
                                }
                            }
                        }
                        if (PayingTypeMix.lstPayingTypeMixChequePaper != null)
                        {
                            //decimal AllPriceOfChequePaper = 0;
                            foreach (var PTMChequePaper in PayingTypeMix.lstPayingTypeMixChequePaper)
                            {

                                var storeHouseReceiptPayingTypeMixedChequePaperValue = clsChangeToCurrencyBase.Change(currencyConversionRate, PTMChequePaper.Value);


                                clsStoreHouseReceiptPayingTypeMixedChequePaper storeHouseReceiptPayingTypeMixedChequePaper
                                    = new clsStoreHouseReceiptPayingTypeMixedChequePaper
                                    {
                                        ChequePaperId = PTMChequePaper.ChequePaperId,
                                        StorehouseReceiptPayingTypeMixedId = StoreHouseReceiptPayingTypeMixedID,
                                        IsChequeOfDay = PTMChequePaper.IsChequeOfDay,
                                        IssuanceDate = PTMChequePaper.IssuanceDate,
                                        DueDate = PTMChequePaper.DueDate,
                                        Value = PTMChequePaper.Value,
                                        ValueInBaseCurrency = storeHouseReceiptPayingTypeMixedChequePaperValue,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId,
                                        review = lngPayingTypeMixedChequePaperReview,
                                        //StoreHouseReceiptReviewNumber = SRReview
                                    };
                                ////جمع کل مقادیر برگه چک 
                                //AllPriceOfChequePaper += PTMChequePaper.Value;
                                _context.StoreHouseReceiptPayingTypeMixedChequePapers.Add(storeHouseReceiptPayingTypeMixedChequePaper);
                            }
                            ///در صورتی که مقدار برگه چک ها از مبلغ چک در حالت میکس بیشتر باشد
                            //if (AllPriceOfChequePaper > PayingTypeCheque)
                            //{
                            //    return new ResultDto()
                            //    {
                            //        IsSuccess = false,
                            //        Message = "price of all cheque paper is most of price cheque"
                            //    };
                            //}
                        }
                    }
                }
                ///در صورتی که کل مقادیر حالت ترکیبی از مبلغ کل بیشتر باشد
                //if (AllPriceTypeMix > AllFinalPrice)
                //{
                //    return new ResultDto()
                //    {
                //        IsSuccess = false,
                //        Message = "price of all payingtype Mix is most of final price"
                //    };
                //}
            }

            ///ممکن است حالات پرداخت چک باشد، در این صورت آن حالت را حذف میکند، و در پایین، چکهای جدید را درج مینماید
            //long lngStoreHouseReceiptChequePaperReview = 1;
            //if (reqFrm.lstStoreHouseReceiptChequePaper != null)
            //{
            //    decimal PayingTypeChequePaperValue = 0;
            //    List<clsStorehouseReceiptChequePaper> StoreHouseReceiptChequePapers
            //        = _context.StorehouseReceiptChequePapers.Where(x => x.StorehouseReceiptId
            //                                                            == reqFrm.StoreHouseReceiptId).ToList();

            //    if (StoreHouseReceiptChequePapers.Count != 0)
            //    {
            //        lngStoreHouseReceiptChequePaperReview = StoreHouseReceiptChequePapers.First().review;
            //    }
            //    foreach (var SHRCP in StoreHouseReceiptChequePapers)
            //    {
            //        clsStoreHouseReceiptHistoryChequePaperReview storeHouseReceiptHistoryChequePaperReview
            //           = new clsStoreHouseReceiptHistoryChequePaperReview
            //           {
            //               StoreHouseReceiptHistoryId = storeHouseReceiptHistory.ID,
            //               StorehouseReceiptChequePaperId = SHRCP.ID,
            //               ChequePaperStoreHouseReceiptReview = SHRCP.review,
            //               InsertDateTime = dateTimeNow,
            //               CreatorId = gCurrentUserId,
            //           };
            //        _context.StoreHouseReceiptHistoryChequePaperReviews.Add(storeHouseReceiptHistoryChequePaperReview);

            //        SHRCP.IsDeleted = true;
            //        SHRCP.RemoveDateTime = dateTimeNow;
            //        SHRCP.DeleterId = gCurrentUserId;
            //    }

            //    foreach (var SHRChequePaper in reqFrm.lstStoreHouseReceiptChequePaper)
            //    {

            //        var SHRChequePaperValue = clsChangeToCurrencyBase.Change(currencyConversionRate, SHRChequePaper.Value);

            //        clsStorehouseReceiptChequePaper storehouseReceiptChequePaper
            //            = new clsStorehouseReceiptChequePaper
            //            {
            //                ChequePaperId = SHRChequePaper.ChequePaperId,
            //                StorehouseReceiptId = reqFrm.StoreHouseReceiptId,
            //                IsChequeOfDay = SHRChequePaper.IsChequeOfDay,
            //                IssuanceDate = SHRChequePaper.IssuanceDate,
            //                DueDate = SHRChequePaper.DueDate,
            //                Value = SHRChequePaper.Value,
            //                ValueInBaseCurrency = SHRChequePaperValue,
            //                InsertDateTime = dateTimeNow,
            //                CreatorId = gCurrentUserId,
            //                review = lngStoreHouseReceiptChequePaperReview,
            //                //StoreHouseReceiptReviewNumber = SRReview
            //            };

            //        PayingTypeChequePaperValue += SHRChequePaper.Value;
            //        _context.StorehouseReceiptChequePapers.Add(storehouseReceiptChequePaper);
            //    }
            //    ///جمع کل برگه چک ها که از مبلغ کل بیشتر نباشد
            //    if (PayingTypeChequePaperValue > AllFinalPrice)
            //    {
            //        return new ResultDto()
            //        {
            //            IsSuccess = false,
            //            Message = "price of all cheque paper type is most of final price"
            //        };
            //    }
            //}


            List<clsAccountingHeadStoreHouseReceipt> lstAccountingHeadStoreHouseReceipt =
                _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == reqFrm.StoreHouseReceiptId).ToList();
            foreach (var item in lstAccountingHeadStoreHouseReceipt)
            {
                item.IsDeleted = true;
                item.RemoveDateTime = dateTimeNow;
                item.DeleterId = gCurrentUserId;
            }

            if (reqFrm.lstAccountingHeadForStoreHouseReceipt != null)
            {
                if (reqFrm.lstAccountingHeadForStoreHouseReceipt.Count != 0)
                {
                    foreach (var reqForm in reqFrm.lstAccountingHeadForStoreHouseReceipt)
                    {
                        foreach (var item in lstAccountingHeadDefault)
                        {
                            if (reqForm.QuestionSettingId == item.QuestionSettingId)
                            {
                                if (reqForm.AccountingHeadId != item.AccountingHeadId)//Default is Changes
                                {
                                    clsAccountingHeadStoreHouseReceipt accountingHeadStoreHouseReceipt = new clsAccountingHeadStoreHouseReceipt
                                    {
                                        QuestionSettingId = reqForm.QuestionSettingId,
                                        AccountingHeadId = reqForm.AccountingHeadId,
                                        StoreHouseReceiptId = reqFrm.StoreHouseReceiptId,
                                        UserId = reqForm.UserId,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId,
                                        StoreHouseReceiptReviewNumber = SRReview,
                                    };
                                    _context.AccountingHeadStoreHouseReceipts.Add(accountingHeadStoreHouseReceipt);

                                    //clsAccountingHead accountingHead = lstAccountingHead.FirstOrDefault(x => x.ID == reqForm.AccountingHeadId);
                                    //if (accountingHead != null)
                                    //{
                                    //    if (accountingHead.IsDetailed)
                                    //    {

                                    //        clsAccountingHeadRequiredDetailedValue accountingHeadRequiredDetailedValue = new clsAccountingHeadRequiredDetailedValue
                                    //        {

                                    //        };
                                    //    }
                                    //}
                                }
                                else if (reqForm.UserId != null)//Default is Changes
                                {
                                    clsAccountingHeadStoreHouseReceipt accountingHeadStoreHouseReceipt = new clsAccountingHeadStoreHouseReceipt
                                    {
                                        QuestionSettingId = reqForm.QuestionSettingId,
                                        AccountingHeadId = reqForm.AccountingHeadId,
                                        StoreHouseReceiptId = reqFrm.StoreHouseReceiptId,
                                        UserId = reqForm.UserId,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId,
                                        StoreHouseReceiptReviewNumber = SRReview
                                    };
                                    _context.AccountingHeadStoreHouseReceipts.Add(accountingHeadStoreHouseReceipt);
                                }
                            }
                        }
                    }
                }
            }

            //var lst = _context.WorkFollowLevels.Include(x => x.WorkFollow).ThenInclude(x => x.WorkFollowType)
            //                                                          .Include(x => x.WorkFollow).ThenInclude(x => x.WorkFollowActiveDeActiveDates)
            //    .Where(x => x.WorkFollow.WorkFollowType.Name.ToLower() == "buyfactor-storehousereceipt")
            //    .Select(item=> new
            //    {
            //       aa= item.WorkFollow.WorkFollowActiveDeActiveDates.Where(WAD=>WAD.Status==true).FirstOrDefault()
            //    }).ToList();

            if (!IsTemp)
            {
                var qryWorkFollows = _context.WorkFollows.Where(x => x.WorkFollowType.Name.ToLower() == "buyfactor-storehousereceipt").Select(item => new
                {
                    WFAD = item.WorkFollowActiveDeActiveDates.Where(x => x.Status == true).ToList()
                }).AsQueryable();
                var lstWorkFollows = qryWorkFollows.ToList();
                bool blnHasActiveWorkFlowForSHR = false;
                foreach (var item in lstWorkFollows)
                {
                    if (item.WFAD != null)
                    {
                        foreach (var wfad in item.WFAD)
                        {
                            if (wfad.Status == true)
                            {
                                blnHasActiveWorkFlowForSHR = true;
                                break;
                            }
                        }
                    }
                }
                ///گردش کار برای حواله انبار تعرف نشده است
                if (!blnHasActiveWorkFlowForSHR)
                {
                    ///فاکتور تایید میشود
                    result.Confirm = true;
                    List<Guid> lstProductModelIds = lstPMSHR.Select(x => x.ProductModelId).ToList();

                    List<clsProductModelStock> lstPMS = _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties).Where(x => lstProductModelIds.Contains(x.ProductModelId)).ToList();

                    foreach (var PMStoreHouseReceipt in lstPMSHR)
                    {
                        decimal dBuyPriceInBaseCurrency = 0;
                        decimal dMainSellPriceInBaseCurrency = 0;

                        if (blnIsDoneCurrencyChange)
                        {
                            dBuyPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, PMStoreHouseReceipt.BuyPrice);
                            dMainSellPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, PMStoreHouseReceipt.MainSellPrice);

                        }


                        bool blnFindProductInStock = false;
                        clsProductModelStock ProductModelStockFinded = new clsProductModelStock();
                        //بررسی اینکه قبلا این محصول در استوک درج شده است یا نه
                        if (lstPMS != null)
                        {
                            foreach (var ProductModelSTock in lstPMS)
                            {
                                if (PMStoreHouseReceipt.ProductModelId == ProductModelSTock.ProductModelId
                                     && PMStoreHouseReceipt.ProductionDate == ProductModelSTock.ProductDate
                                     && PMStoreHouseReceipt.ExpireDate == ProductModelSTock.ExpireDate
                                     && PMStoreHouseReceipt.StorehouseId == ProductModelSTock.StorehouseId
                                     && PMStoreHouseReceipt.BuyPrice == ProductModelSTock.BuyPrice
                                     && CheckPropertySubProperty.CheckProductModelPropertySubproperty(
                                         PMStoreHouseReceipt.ProductModelStoreHouseReceiptPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
                                         ProductModelSTock.ProductModelStockPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList()))
                                {
                                    blnFindProductInStock = true;

                                    ProductModelStockFinded = ProductModelSTock;

                                    List<clsProductModelStockHistory> lstPMSHistories = _context.ProductModelStockHistories.Where(x => x.ProductModelStockId == ProductModelSTock.ID).ToList();

                                    bool blnCheckIsPMInHistory = lstPMSHistories.Any(x => x.SourceId == PMStoreHouseReceipt.ID);
                                    //اگر قبلا درج شده باشد نیازی به درج مجدد تعداد در تاریخچه نمی باشد
                                    if (!blnCheckIsPMInHistory)
                                    {
                                        clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory()
                                        {
                                            ProductModelStockId = ProductModelSTock.ID,
                                            Count = PMStoreHouseReceipt.AllCount,
                                            Confirm = true,
                                            Type = ProductModelStockBuySellType.Buy,
                                            InsertDateTime = dateTimeNow,
                                            CreatorId = gCurrentUserId,
                                            SourceId = PMStoreHouseReceipt.ID,
                                            BuyPrice = PMStoreHouseReceipt.BuyPrice,
                                            BuyPriceInBaseCurrency = dBuyPriceInBaseCurrency
                                        };
                                        _context.ProductModelStockHistories.Add(productModelStockHistory);

                                        ProductModelSTock.MainSellPrice = PMStoreHouseReceipt.MainSellPrice;
                                        ProductModelSTock.MainSellPriceInBaseCurrency = dMainSellPriceInBaseCurrency;

                                        //لیفو آخرین قیمت خرید میباشد پس هر بار محصولی به استوک اضافه میشود، قیمت لیفو نیز تغییر میابد
                                        //ولی فیفو فقط اولین بار که محصولی به استوک اضافه میشود درج میگردد
                                        //میانگین هم هر بار محصولی اضافه میشود، بایستی دوباره میانگین آن محاسبه گردد
                                        ProductModelSTock.LIFOPrice = PMStoreHouseReceipt.BuyPrice;
                                        ProductModelSTock.LIFOPriceInBaseCurrency = dBuyPriceInBaseCurrency;
                                        ProductModelSTock.FIFOPrice = PMStoreHouseReceipt.BuyPrice;
                                        ProductModelSTock.FIFOPriceInBaseCurrency = dBuyPriceInBaseCurrency;
                                        ProductModelSTock.AVGPrice = clsCalculateAveragePrice.CalculateAveragePrice(_context, PMStoreHouseReceipt.BuyPrice);
                                        ProductModelSTock.AVGPriceInBaseCurrency = clsCalculateAveragePrice.CalculateAveragePrice(_context, dBuyPriceInBaseCurrency);
                                        ProductModelSTock.BuyPrice = PMStoreHouseReceipt.BuyPrice;
                                        ProductModelSTock.BuyPriceInBaseCurrency = dBuyPriceInBaseCurrency;

                                        ProductModelSTock.StockCount += PMStoreHouseReceipt.AllCount;
                                        ProductModelSTock.UpdaterId = gCurrentUserId;
                                        ProductModelSTock.UpdateDateTime = dateTimeNow;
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
                                InsertDateTime = dateTimeNow,
                                CreatorId = gCurrentUserId,
                                SourceId = PMStoreHouseReceipt.ID,
                                BuyPrice = PMStoreHouseReceipt.BuyPrice,
                                BuyPriceInBaseCurrency = dBuyPriceInBaseCurrency,
                            };
                            _context.ProductModelStockHistories.Add(productModelStockHistory);

                            clsProductModelStock productModelStock = new clsProductModelStock
                            {
                                ID = gPMSId,
                                ProductDate = PMStoreHouseReceipt.ProductionDate,
                                ExpireDate = PMStoreHouseReceipt.ExpireDate,
                                MainSellPrice = PMStoreHouseReceipt.MainSellPrice,
                                MainSellPriceInBaseCurrency = dMainSellPriceInBaseCurrency,
                                ProductModelId = PMStoreHouseReceipt.ProductModelId,
                                StorehouseId = PMStoreHouseReceipt.StorehouseId,
                                StockCount = PMStoreHouseReceipt.AllCount,
                                InsertDateTime = dateTimeNow,
                                CreatorId = gCurrentUserId,
                                //لیفو آخرین قیمت خرید میباشد پس هر بار محصولی به استوک اضافه میشود، قیمت لیفو نیز تغییر میابد
                                //ولی فیفو فقط اولین بار که محصولی به استوک اضافه میشود درج میگردد
                                //میانگین هم هر بار محصولی اضافه میشود، بایستی دوباره میانگین آن محاسبه گردد
                                //چون قبلا در استوک درج نشده است برای سه حالت یک قیمت درج میکنیم
                                LIFOPrice = PMStoreHouseReceipt.BuyPrice,
                                LIFOPriceInBaseCurrency = dBuyPriceInBaseCurrency,
                                FIFOPrice = PMStoreHouseReceipt.BuyPrice,
                                FIFOPriceInBaseCurrency = dBuyPriceInBaseCurrency,
                                AVGPrice = PMStoreHouseReceipt.BuyPrice,
                                AVGPriceInBaseCurrency = dBuyPriceInBaseCurrency,
                                BuyPrice = PMStoreHouseReceipt.BuyPrice,
                                BuyPriceInBaseCurrency = dBuyPriceInBaseCurrency,
                            };
                            _context.ProductModelStocks.Add(productModelStock);

                            List<Guid> lstProductModelStoreHouseReceiptPropertySubProperty =
                                        PMStoreHouseReceipt.ProductModelStoreHouseReceiptPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList();

                            foreach (var item in lstProductModelStoreHouseReceiptPropertySubProperty)
                            {
                                clsProductModelStockPropertySubProperty productModelStockPropertySubProperty = new clsProductModelStockPropertySubProperty
                                {
                                    ProductModelStockId = gPMSId,
                                    PropertySubPropertyId = item,
                                    InsertDateTime = dateTimeNow,
                                    CreatorId = gCurrentUserId,
                                };
                                _context.ProductModelStockPropertySubProperties.Add(productModelStockPropertySubProperty);
                            }
                        }
                        else
                        {
                            ProductModelStockFinded.MainSellPrice = PMStoreHouseReceipt.MainSellPrice;
                            ProductModelStockFinded.MainSellPriceInBaseCurrency = dMainSellPriceInBaseCurrency;
                        }
                    }

                    //var ss = _context.ChangeTracker.Entries(result).Navigations.First();
                    //var navigation = _context.ChangeTracker.Entries<clsStoreHouseReceipt>().FirstOrDefault(ent => ent.Entity == result).OriginalValues;
                    ///سند زدن
                    _context.SaveChanges();
                    string UserFullName = userInfo.FirstName + " " + userInfo.LastName;

                    long DocNumber = 0;

                    //چون کد فاکتور فروش و فاکتور خرید و سایر فاکتور هایی که سند میخورند، ممکن است مشابه باشند
                    //پس در نتیجه ممکن است فاکتور خریدی یا فروشی رو دیگری ثبت گردد
                    //پس بایستی در کویری زیر بررسی گردد که هر نوع فاکتور با همان نوع مقایسه گردد
                    clsDocument? currentDocument = _context.Documents.FirstOrDefault(x => x.FactorCode == result.Code && x.factorType == FactorType.StoreHouseReciept);
                    //در صورتی که قبلا برای این فاکتور سند درج شده باشد
                    if (currentDocument != null)
                    {
                        //در صورت پیدا نمودن فاکتور، بایستی 
                        //RecordID
                        //سند پیدا شده
                        //نیز آیدی فاکتور ارسالی باشد
                        if (currentDocument.RecordId == reqFrm.StoreHouseReceiptId)
                        {
                            clsDocumentHistory documentHistory = new clsDocumentHistory
                            {
                                DocumentId = currentDocument.ID,
                                Date = currentDocument.Date,
                                Comment = currentDocument.Comment,
                                Type = currentDocument.Type,
                                factorType = currentDocument.factorType,
                                RecordId = currentDocument.RecordId,
                                IsDeleted = false,
                                CreatorId = gCurrentUserId,
                                InsertDateTime = dateTimeNow,
                                review = currentDocument.review
                            };
                            _context.DocumentHistories.Add(documentHistory);

                            //List<clsDocumentDetails> lstDD = _context.DocumentDetailses.Where(x => x.DocumentId == currentDocument.ID).ToList();
                            //foreach (var item in lstDD)
                            //{
                            //    clsDocumentHistoryDocumentDetailsReview documentHistoryDocumentDetailsReview = new clsDocumentHistoryDocumentDetailsReview
                            //    {
                            //        DocumentDetailsId = item.ID,
                            //        DocumentHistoryId = documentHistory.ID,
                            //        DocumentDetailsReviewNumber = item.Review,
                            //        InsertDateTime = dateTimeNow,
                            //        CreatorId = gCurrentUserId,
                            //    };
                            //    _context.clsDocumentHistoryDocumentDetailsReviewes.Add(documentHistoryDocumentDetailsReview);
                            //}

                            //شماره سند تغییر نمی کند
                            currentDocument.Number = currentDocument.Number;
                            currentDocument.Comment = "سند حواله انبار به شماره " + currentDocument.FactorCode + " خرید از "
                                + UserFullName;
                            currentDocument.UpdateDateTime = dateTimeNow;
                            currentDocument.UpdaterId = gCurrentUserId;
                            currentDocument.IsUpdate = true;
                            //تاریخ سند جدید درج میگردد
                            currentDocument.Date = dateTimeNow;
                            currentDocument.factorType = currentDocument.factorType;
                            currentDocument.Type = currentDocument.Type;
                            currentDocument.RecordId = currentDocument.RecordId;
                            currentDocument.IsTemp = currentDocument.IsTemp;
                            currentDocument.review += 1;

                            DocNumber = currentDocument.Number;

                            List<clsDocumentDetails> lstDocumentDetails = _context.DocumentDetailses.Where(x => x.DocumentId == currentDocument.ID).ToList();
                            long lngDDReview = 1;
                            if (lstDocumentDetails.Count != 0)
                            {
                                lngDDReview = lstDocumentDetails.First().Review + 1;
                                foreach (var item in lstDocumentDetails)
                                {
                                    clsDocumentHistoryDocumentDetailsReview documentHistoryDocumentDetailsReview = new clsDocumentHistoryDocumentDetailsReview
                                    {
                                        DocumentDetailsId = item.ID,
                                        DocumentHistoryId = documentHistory.ID,
                                        DocumentDetailsReviewNumber = item.Review,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId,
                                    };
                                    _context.clsDocumentHistoryDocumentDetailsReviewes.Add(documentHistoryDocumentDetailsReview);

                                    item.IsDeleted = true;
                                    item.DeleterId = gCurrentUserId;
                                    item.RemoveDateTime = dateTimeNow;
                                }
                            }
                            StorehouseReceiptAutoDocumentingUpdateService.StorehouseReceiptAutoDocumenting(_context, result.ID, currentDocument, lngDDReview, UserFullName, gCurrentUserId, dateTimeNow, LanguageId);
                            _context.SaveChanges();
                        }
                        else
                        {
                            if (result.ProductModelStoreHouseReceipts != null)
                            {
                                if (result.ProductModelStoreHouseReceipts.Count != 0)
                                {
                                    //var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
                                    clsBaseInfo? BaseInfo = lstBaseInfoAll
                                        .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").FirstOrDefault();

                                    Guid DocumentTypeId = BaseInfo != null ? BaseInfo.ID : new Guid();

                                    bool blnCheck1 = true;
                                    long number = 0;
                                    if (DocNumber != 0)
                                    {
                                        number = DocNumber;
                                    }
                                    else
                                    {
                                        if (result.DocumentNumber != null && result.DocumentNumber != 0)
                                        {
                                            blnCheck1 = _context.Documents.Any(x => x.Number == result.DocumentNumber);
                                            number = result.DocumentNumber.Value;
                                        }
                                        if (blnCheck1)
                                        {
                                            clsDocument? lastDocument = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
                                            if (lastDocument != null)
                                                number = lastDocument.Number + 1;
                                            else
                                                number = 1;
                                        }
                                    }

                                    clsDocument document = new clsDocument
                                    {
                                        Comment = "سند حواله انبار به شماره " + result.Code + " خرید از " + UserFullName,
                                        factorType = FactorType.StoreHouseReciept,
                                        RecordId = result.ID,
                                        CreatorId = gCurrentUserId,
                                        Date = dateTimeNow,
                                        Type = DocumentTypeId,
                                        IsTemp = false,
                                        Number = number,
                                        FactorCode = result.Code,
                                        IsDeleted = false,
                                        InsertDateTime = dateTimeNow,
                                        review = 1
                                    };
                                    _context.Documents.Add(document);
                                    StorehouseReceiptAutoDocumentingUpdateService.StorehouseReceiptAutoDocumenting(_context, result.ID, document, 1, UserFullName, gCurrentUserId, dateTimeNow, LanguageId);


                                    //StorehouseReceiptAutoDocumentingServiceWithObjectService.StorehouseReceiptAutoDocumentingWithObject(_context, result, gCurrentUserId);
                                    //StorehouseReceiptAutoDocumentingService.StorehouseReceiptAutoDocumenting(_context, result.ID, DocNumber, gCurrentUserId, dateTimeNow);
                                    _context.SaveChanges();
                                }
                            }
                        }
                    }
                    else
                    {
                        if (result.ProductModelStoreHouseReceipts != null)
                        {
                            if (result.ProductModelStoreHouseReceipts.Count != 0)
                            {
                                //var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
                                clsBaseInfo? BaseInfo = lstBaseInfoAll
                                    .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").FirstOrDefault();

                                Guid DocumentTypeId = BaseInfo != null ? BaseInfo.ID : new Guid();

                                bool blnCheck1 = true;
                                long number = 0;
                                if (DocNumber != 0)
                                {
                                    number = DocNumber;
                                }
                                else
                                {
                                    if (result.DocumentNumber != null && result.DocumentNumber != 0)
                                    {
                                        blnCheck1 = _context.Documents.Any(x => x.Number == result.DocumentNumber);
                                        number = result.DocumentNumber.Value;
                                    }
                                    if (blnCheck1)
                                    {
                                        clsDocument? lastDocument = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
                                        if (lastDocument != null)
                                            number = lastDocument.Number + 1;
                                        else
                                            number = 1;
                                    }
                                }

                                clsDocument document = new clsDocument
                                {
                                    Comment = "سند حواله انبار به شماره " + result.Code + " خرید از " + UserFullName,
                                    factorType = FactorType.StoreHouseReciept,
                                    RecordId = result.ID,
                                    CreatorId = gCurrentUserId,
                                    Date = dateTimeNow,
                                    Type = DocumentTypeId,
                                    IsTemp = false,
                                    Number = number,
                                    FactorCode = result.Code,
                                    IsDeleted = false,
                                    InsertDateTime = dateTimeNow,
                                    review = 1
                                };
                                _context.Documents.Add(document);
                                StorehouseReceiptAutoDocumentingUpdateService.StorehouseReceiptAutoDocumenting(_context, result.ID, document, 1, UserFullName, gCurrentUserId, dateTimeNow, LanguageId);


                                //StorehouseReceiptAutoDocumentingServiceWithObjectService.StorehouseReceiptAutoDocumentingWithObject(_context, result, gCurrentUserId);
                                //StorehouseReceiptAutoDocumentingService.StorehouseReceiptAutoDocumenting(_context, result.ID, DocNumber, gCurrentUserId, dateTimeNow);
                                _context.SaveChanges();
                            }
                        }
                    }
                }
                //گردش کار برای حواله انبار تعریف شده است
                else
                {
                    //جهت بررسی اینکه یکبار رویداد برای هر فاکتور درج گردد
                    bool HasEventInserted = _context.WorkFollowEvents.Any(x => x.RecordId == reqFrm.StoreHouseReceiptId);
                    if (!HasEventInserted)
                    {
                        WorkFlowEventInsertService workFlowEventInsert = new WorkFlowEventInsertService();
                        clsUserInfo? currentUser = _context.Users.Where(x => x.Id == gCurrentUserId).FirstOrDefault();
                        workFlowEventInsert.InsertWorkFlowEvent(_context, "buyfactor-storehousereceipt", reqFrm.StoreHouseReceiptId, currentUser);
                    }
                    _context.SaveChanges();
                }
            }
            else
            {
                _context.SaveChanges();
            }
            string strMessage = ConstantKeys.UpdateDoneSuccessfully; //"Update was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound; //"The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}