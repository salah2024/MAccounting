using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Commands.UpdateSellFactor;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.Common.SellFactorAutoDocumentingUpdate;
using Accounting.Application.Services.Common.WorkFlowEvents;
using Accounting.Application.Services.SellFactorSection.SellFactor.Commands.Common;
using Accounting.Application.Services.SellFactorSection.SellFactor.Common;
using Accounting.Application.Services.SellFactorSection.SellFactor.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Commands.UpdateSellFactor;

public class UpdateSellFactorService(
    IDataBaseContext context,
    IHttpContextAccessor httpContextAccessor,
    IDateTimeService dateTimeService,
    IMapper mapper) : IUpdateSellFactorService
{
    private IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();
    private readonly Guid _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : new Guid();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly IDateTimeService _dateTimeService = dateTimeService;
    //private readonly List<clsAccountingHead> lstAccountingHead = context.AccountingHeads.ToList();
    private bool? blnAnswerBoolTCFAD = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    public async Task<ResultDto> ExecuteAsync(UpdateSellFactorFrm request, bool IsTemp)
    {
        var result = new ResultDto();

        // کاربر داخل سیستم
        var currentUser = await _context.Users.FirstOrDefaultAsync(x => x.Id == _userId);

        // خریدار
        var buyer = _context.Users.FirstOrDefault(x => x.Id == request.BuyerId);

        // آیا خریدار وجود دارد
        if (buyer is null)
        {
            result.Message = "the Buyer can not be fount";
            return result;
        }

        // فاکتور
        var sellFactor = await _context.SellFactors
            .Include(x => x.UserBuyer)
            .Include(x => x.OffOnSellFactorType)
            .Include(x => x.ProductModelSellFactors)
            .Where(x => x.ID == request.SellFactorId)
            .FirstOrDefaultAsync();
        // آیا فاکتور وجود دارد
        if (sellFactor is null)
        {
            result.Message = "Factor doesn't exist";
            return result;
        }

        // آیا فاکتور تایید شده است
        if (sellFactor.Confirm ?? false)
        {
            result.Message = ConstantKeys.RecordConfirmed;
            return result;
        }

        // آیا داخل این فاکتور محصول وجود دارد
        if (!sellFactor.ProductModelSellFactors.Any())
        {
            return result;
        }

        // تمامی تنظیمات پایه
        var allBaseInfo = await _context.BaseInfos.Include(x => x.BaseInfoType).ToListAsync();

        decimal? sumFactorPrice = 0;
        long AllCount = 0;

        var offOnSellFactorTypeName = allBaseInfo.FirstOrDefault(x => x.ID == request.OffOnSellFactorTypeId)?.Name;
        if (offOnSellFactorTypeName is null)
        {
            return result;
        }

        decimal OffSellFactorOnCircular = 0;
        string OffTypeSellFactorOnCircularName = "";


        #region IsDoneCurrencyRound
        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;


        List<clsBaseInfo> lstBaseInfoAll = _context.BaseInfos.Include(x => x.BaseInfoType).Include(x => x.BaseInfoTranslates).ToList();
        clsBaseInfo BaseInfo1 =
            lstBaseInfoAll.First(x => x.ID == CurrentCurrencyId);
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

        if (request.OtherCurrencyTypeId != null)
        {
            string currentCurrencyName = _context.BaseInfos.FirstOrDefault(x => x.ID == request.OtherCurrencyTypeId) != null ?
                _context.BaseInfos.First(x => x.ID == request.OtherCurrencyTypeId).Name : "";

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

        // مبلغ کل فاکتور
        sumFactorPrice = SellFactorOperations.GetFinalPrice(_context, request.SellFactorId, request.OffOnSellFactor,
            offOnSellFactorTypeName, OffSellFactorOnCircular, OffTypeSellFactorOnCircularName, blnAnswerBoolTCFAD, blnIsDoneCurrencyRound).FinalPriceWithOff;

        // تعداد کل آیتم های داخل فاکتور
        AllCount = SellFactorOperations.GetAllCount(_context, request.SellFactorId);

        //وقتی که نحوه پرداخت بدهکاری، نقدی، کارت به کارت، کارتخوان باشد نیازی به بررسی صحت مقادیر نمیباشد چون کل مقدار برای نوع پرداخت انتخابی ثبت میشود
        //ولی هنگامی که نحوه پرداخت چک باشد، بایستی مقدار جمع برگه چک ها از مبلغ کل بیشتر نباشد
        //هنگامی که نحوه پرداخت ترکیبی باشد، بایستی جمع مبالغ ترکیبی از مبلغ کل بیشتر نباشد
        //همچنین جمع مبالغ برگه چک ها از کل مبلغ چک نیز بیشتر نباشد
        var payingType = allBaseInfo.FirstOrDefault(x => x.ID == request.SellFactorPayingTypeId)?.Name;
        if (payingType is null)
        {
            return result;
        }
        switch (payingType.ToLower())
        {
            case "cheque":
                {
                    if (request.lstSellFactorChequePaper != null)
                    {
                        if (request.lstSellFactorChequePaper.Count != 0)
                        {
                            decimal AllPriceCheque = 0;
                            foreach (var item in request.lstSellFactorChequePaper)
                            {
                                AllPriceCheque += item.Value;
                            }

                            if (AllPriceCheque > sumFactorPrice)
                            {
                                return new ResultDto()
                                {
                                    Message = "cheque prices greater than all factor price"
                                };
                            }
                        }
                        else
                        {
                            return new ResultDto()
                            {
                                Message = "please sending cheque paper"
                            };
                        }
                    }
                    else
                    {
                        return new ResultDto()
                        {
                            Message = "please sending cheque paper"
                        };
                    }
                    break;
                }
            case "mixed":
                {
                    if (request.LstPayingTypeMixedForSellFactorInsert != null)
                    {
                        decimal AllPriceMix = 0;
                        foreach (var item in request.LstPayingTypeMixedForSellFactorInsert)
                        {
                            AllPriceMix += item.ValuePrice;
                            decimal AllPriceChequePaper = 0;
                            payingType = allBaseInfo.Where(x => x.ID == item.PayingTypeId).FirstOrDefault().Name.ToLower();
                            if (payingType.ToLower() == "cheque")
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
                                                    Message = "cheque paper prices greater than all cheque value"
                                                };
                                            }
                                        }
                                        else
                                        {
                                            return new ResultDto()
                                            {
                                                Message = "please sending cheque paper"
                                            };
                                        }
                                    }
                                    else
                                    {
                                        return new ResultDto()
                                        {
                                            Message = "please sending cheque paper"
                                        };
                                    }
                                }
                            }
                        }

                        if (AllPriceMix > sumFactorPrice)
                        {
                            return new ResultDto()
                            {
                                Message = "max prices greater than all factor price"
                            };
                        }
                    }
                    break;
                }
        }

        long lngcurrentReview = 1;

        var currentOtherCurrencyType = await _context.SellFactorOtherCurrencies.FirstOrDefaultAsync(x => x.SellFactorId == sellFactor.ID);
        //در صورتی که قبلا ارزی درج شده باشد
        if (currentOtherCurrencyType != null)
        {
            //اگر ارز درج شده قبلی با ارز ارسالی برابر نباشد
            if (currentOtherCurrencyType.CurrencyTypeId != request.OtherCurrencyTypeId)
            {
                currentOtherCurrencyType.IsDeleted = true;
                currentOtherCurrencyType.RemoveDateTime = _now;
                currentOtherCurrencyType.DeleterId = _userId;
            }
        }
        if (currentOtherCurrencyType != null)
        {
            //var QuestionSetting = _context.QuestionSettings
            //        .Where(q => q.Abbreviation.ToUpper() == "CCCS")// cccs => ارز جاری سیستم 
            //        .Select(item => new QuestionSettingCurrentCurrencyForSellFactorInsertDto()
            //        {
            //            CurrencyTypeId = item.Settings.FirstOrDefault().AnswerInBaseInfoId
            //        }).FirstOrDefault();

            //اگر ارز ارسالی با ارز جاری سیستم یکی نباشد
            if (currentOtherCurrencyType.CurrencyTypeId != request.OtherCurrencyTypeId) //QuestionSetting.CurrencyTypeId)
            {
                if (request.OtherCurrencyTypeId != CurrentCurrencyId)
                {
                    //FromCurrency = QuestionSetting.CurrencyTypeId;
                    //ToCurrency = request.OtherCurrencyTypeId;

                    blnIsDoneCurrencyChange = true;
                    clsSellFactorOtherCurrency sellFactorOtherCurrency = new clsSellFactorOtherCurrency()
                    {
                        SellFactorId = sellFactor.ID,
                        CurrencyTypeId = request.OtherCurrencyTypeId,
                        CreatorId = _userId,
                        InsertDateTime = _now,
                        SellFactorReviewNumber = lngcurrentReview
                    };
                    _context.SellFactorOtherCurrencies.Add(sellFactorOtherCurrency);
                }
            }
            else
            {
                blnIsDoneCurrencyChange = true;
            }
        }
        else
        {
            //var QuestionSetting = _context.QuestionSettings
            //    .Where(q => q.Abbreviation.ToUpper() == "CCCS")
            //    .Select(item => new QuestionSettingCurrentCurrencyForSellFactorInsertDto()
            //    {
            //        CurrencyTypeId = item.Settings.FirstOrDefault().AnswerInBaseInfoId
            //    }).FirstOrDefault();
            //اگر ارز ارسالی با ارز جاری سیستم یکی نباشد
            if (request.OtherCurrencyTypeId != CurrentCurrencyId)
            {
                //FromCurrency = QuestionSetting.CurrencyTypeId;
                //ToCurrency = request.OtherCurrencyTypeId;

                blnIsDoneCurrencyChange = true;
                clsSellFactorOtherCurrency sellFactorOtherCurrency = new clsSellFactorOtherCurrency()
                {
                    SellFactorId = sellFactor.ID,
                    CurrencyTypeId = request.OtherCurrencyTypeId,
                    CreatorId = _userId,
                    InsertDateTime = _now,
                    SellFactorReviewNumber = lngcurrentReview
                };
                _context.SellFactorOtherCurrencies.Add(sellFactorOtherCurrency);
            }
        }

        clsCurrencyConversionRate? currencyConversionRate = null;
        if (blnIsDoneCurrencyChange)
        {
            FromCurrency = CurrentCurrencyId;
            ToCurrency = request.OtherCurrencyTypeId;
            CurrencyEnum enumFromCurrency = CurrencyEnum.Rial;
            clsBaseInfo? BIFromCurrency = allBaseInfo.FirstOrDefault(x => x.ID == FromCurrency);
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
            clsBaseInfo? BIToCurrency = allBaseInfo.FirstOrDefault(x => x.ID == ToCurrency);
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
        }



        var sellFactorHistory = new clsSellFactorHistory
        {
            PayingStatus = sellFactor.PayingStatus,
            PayingDate = sellFactor.PayingDate,
            review = sellFactor.review,
            InsertDateTime = _now,
            CreatorId = _userId,
            IsCarryPriceByOur = sellFactor.IsCarryPriceByOur,
            AllCount = sellFactor.AllCount,
            AllPrice = sellFactor.AllPrice,
            AllPriceInBaseCurrency = sellFactor.AllPriceInBaseCurrency,
            BuyerId = sellFactor.BuyerId,
            CustomerPlaceInfoId = sellFactor.CustomerPlaceInfoId,
            CarryPrice = sellFactor.CarryPrice,
            CarryPriceInBaseCurrency = sellFactor.CarryPriceInBaseCurrency,
            CarryPriceTypeId = sellFactor.CarryPriceTypeId,
            Confirm = sellFactor.Confirm,
            Code = sellFactor.Code,
            Description = sellFactor.Description,
            NumOfDoc = sellFactor.NumOfDoc,
            DocumentNumber = sellFactor.DocumentNumber,
            IsTemp = sellFactor.IsTemp,
            RecieptDate = sellFactor.RecieptDate,
            OffOnSellFactor = sellFactor.OffOnSellFactor,
            OffOnSellFactorInBaseCurrency = sellFactor.OffOnSellFactorInBaseCurrency,
            OffOnSellFactorTypeId = sellFactor.OffOnSellFactorTypeId,
            OffSellFactorOnCircular = sellFactor.OffSellFactorOnCircular,
            OffSellFactorOnCircularInBaseCurrency = sellFactor.OffSellFactorOnCircularInBaseCurrency,
            OffTypeSellFactorOnCircularId = sellFactor.OffTypeSellFactorOnCircularId == null ? request.OffOnSellFactorTypeId : sellFactor.OffTypeSellFactorOnCircularId,
            SellFactorId = sellFactor.ID,
            SellFactorTypeId = sellFactor.SellFactorTypeId,
            SellFactorPayingTypeId = sellFactor.SellFactorPayingTypeId,
            UserBuyer = sellFactor.UserBuyer,
            VisitorId = sellFactor.VisitorId,
            SourceRequestId = sellFactor.SourceRequestId,
        };
        _context.SellFactorHistories.Add(sellFactorHistory);

        RequestSetSellFactorCircularDto requestSetSellFactorCircular = new RequestSetSellFactorCircularDto
        {
            SellFactorId = request.SellFactorId,
            FactorCount = AllCount,
            FactorPrice = sumFactorPrice,
        };
        SetSellFactorCircularDto setSellFactorCircular =
            await SetSellFactorCircularService.SetSellFactorCircular(requestSetSellFactorCircular, _context, _dateTimeService, _now, _userId);


        decimal dOffSellFactorOnCircular = setSellFactorCircular.OffOnCircular != null ? setSellFactorCircular.OffOnCircular.Value : 0;


        clsBaseInfo? OffType = lstBaseInfoAll.FirstOrDefault(x => x.ID == request.OffOnSellFactorTypeId);
        string OffTypeName = "";
        if (OffType != null)
        {
            OffTypeName = OffType.Name;
        }

        //clsBaseInfo? OffTypeInBaseCurrency = lstBaseInfoAll.FirstOrDefault(x => x.ID == request.OffOnSe);
        //string OffTypeNameInBaseCurrency = "";
        //if (OffTypeInBaseCurrency != null)
        //{
        //    OffTypeNameInBaseCurrency = OffTypeInBaseCurrency.Name;
        //}

        decimal AllFinalPriceCurrencyChange = 0;
        decimal OffOnSellFactorInBaseCurrency = 0;
        decimal CarryPriceInBaseCurrency = 0;
        decimal OffSellFactorOnCircularInBaseCurrency = 0;
        if (currencyConversionRate != null)
        {
            AllFinalPriceCurrencyChange = clsChangeToCurrencyBase.Change(currencyConversionRate, sumFactorPrice);
            ///در صورتی که نوع تخفیف درصد باشد دیگر نیازی به محاسبه بر حسب ارز جاری سیستم نمیباشد
            if (OffTypeName != "%")
                OffOnSellFactorInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.OffOnSellFactor);
            else
                OffOnSellFactorInBaseCurrency = request.OffOnSellFactor;

            CarryPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.CarryPrice);


            OffSellFactorOnCircularInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, request.OffSellFactorOnCircular);
        }

        sellFactor.AllPrice = sumFactorPrice;
        sellFactor.AllPriceInBaseCurrency = AllFinalPriceCurrencyChange;

        sellFactor.AllCount = AllCount;


        lngcurrentReview = sellFactor.review + 1;
        sellFactor.BuyerId = request.BuyerId;
        sellFactor.CustomerPlaceInfoId = request.CustomerPlaceInfoId;
        sellFactor.CarryPriceTypeId = request.CarryPriceTypeId;
        sellFactor.CarryPrice = request.CarryPrice;
        sellFactor.CarryPriceInBaseCurrency = CarryPriceInBaseCurrency;
        sellFactor.RecieptDate = request.ReceiptDate;
        sellFactor.OffOnSellFactor = request.OffOnSellFactor;
        sellFactor.OffOnSellFactorInBaseCurrency = OffOnSellFactorInBaseCurrency;
        sellFactor.OffSellFactorOnCircular = dOffSellFactorOnCircular;
        sellFactor.OffSellFactorOnCircularInBaseCurrency = OffSellFactorOnCircularInBaseCurrency;
        sellFactor.OffOnSellFactorTypeId = request.OffOnSellFactorTypeId;
        sellFactor.OffTypeSellFactorOnCircularId = setSellFactorCircular.OffTypeOnCircularId == null || setSellFactorCircular.OffTypeOnCircularId == new Guid() ? request.OffOnSellFactorTypeId : setSellFactorCircular.OffTypeOnCircularId;
        sellFactor.SellFactorPayingTypeId = request.SellFactorPayingTypeId;
        sellFactor.DocumentNumber = request.DocumentNumber;
        sellFactor.SellFactorTypeId = request.SellFactorTypeId;
        sellFactor.VisitorId = request.VisitorToSellFactorId;
        sellFactor.NumOfDoc = request.NumOfDoc;
        sellFactor.Description = request.Description;
        sellFactor.UpdateDateTime = _now;
        sellFactor.IsCarryPriceByOur = request.IsCarryPriceByOur;
        sellFactor.review = lngcurrentReview;
        sellFactor.IsTemp = false;
        sellFactor.UpdaterId = _userId;
        sellFactor.TCFAD = blnAnswerBoolTCFAD;


        var lstPMSF = _context.ProductModelStockSellFactors
            .Where(x => x.SellFactorId == request.SellFactorId)
            .ToList();

        //کل محصولات جاری فاکتور بایستی ریویو آنها گرفته شود
        //و در جدول میانی تاریخچه فاکتور و محصولات فاکتور درج گردد
        //در این جدول درج میگردد
        //tblSellFactorHistoryProductModelStockSellFactorReview
        foreach (var item in lstPMSF)
        {
            clsSellFactorHistoryProductModelStockSellFactorReview SFRHistoryPMReview = new clsSellFactorHistoryProductModelStockSellFactorReview
            {
                ProductModelStockSellFactorId = item.ID,
                SellFactorHistoryId = sellFactorHistory.ID,
                ProductModelStockSellFactorReview = item.review,
                InsertDateTime = _now,
                CreatorId = _userId,
            };
            _context.SellFactorHistoryProductModelStockSellFactorReviews.Add(SFRHistoryPMReview);
        }

        //var currentVisitorToSellFactor = _context.SellFactorVisitors.Where(x => x.SellFactorId == currentSellFactor.ID).FirstOrDefault();
        //if (currentVisitorToSellFactor != null)
        //{
        //    if (request.VisitorToSellFactorId != null)
        //    {
        //        if (currentVisitorToSellFactor.VisitorId != request.VisitorToSellFactorId)
        //        {
        //            currentVisitorToSellFactor.IsDeleted = true;
        //            currentVisitorToSellFactor.RemoveDateTime = DateTime.Now;
        //            clsSellFactorVisitor sellFactorVisitor = new clsSellFactorVisitor()
        //            {
        //                SellFactorId = currentSellFactor.ID,
        //                VisitorId = request.VisitorToSellFactorId,
        //                CreatorId = gCurrentUserId
        //            };
        //            _context.SellFactorVisitors.Add(sellFactorVisitor);
        //        }
        //    }
        //    else
        //    {
        //        currentVisitorToSellFactor.IsDeleted = true;
        //        currentVisitorToSellFactor.RemoveDateTime = DateTime.Now;
        //        currentVisitorToSellFactor.DeleterId = gCurrentUserId;
        //    }
        //}
        //else
        //{
        //    if (request.VisitorToSellFactorId != null)
        //    {
        //        clsSellFactorVisitor sellFactorVisitor = new clsSellFactorVisitor()
        //        {
        //            SellFactorId = currentSellFactor.ID,
        //            VisitorId = request.VisitorToSellFactorId,
        //            CreatorId = gCurrentUserId
        //        };
        //        _context.SellFactorVisitors.Add(sellFactorVisitor);
        //    }
        //}

        var currentAddRequesterAndReceiverToSellFactor = _context.SellFactorRequesterReceivers.Where(x => x.SellFactorId == sellFactor.ID).FirstOrDefault();
        if (currentAddRequesterAndReceiverToSellFactor != null)
        {
            if (request.AddRequesterAndReceiverToSellFactor != null)
            {
                if (currentAddRequesterAndReceiverToSellFactor.UserReceiverId != request.AddRequesterAndReceiverToSellFactor.UserReceiverId
                    || currentAddRequesterAndReceiverToSellFactor.UserRequesterId != request.AddRequesterAndReceiverToSellFactor.UserRequesterId)
                {
                    currentAddRequesterAndReceiverToSellFactor.IsDeleted = true;
                    currentAddRequesterAndReceiverToSellFactor.RemoveDateTime = _now;
                    currentAddRequesterAndReceiverToSellFactor.DeleterId = _userId;
                    clsSellFactorRequesterReceiver sellFactorRequesterReceiver =
                        new clsSellFactorRequesterReceiver()
                        {
                            SellFactorId = sellFactor.ID,
                            UserRequesterId = request.AddRequesterAndReceiverToSellFactor.UserRequesterId,
                            UserReceiverId = request.AddRequesterAndReceiverToSellFactor.UserReceiverId,
                            CreatorId = _userId,
                            InsertDateTime = _now,
                            SellFactorReviewNumber = lngcurrentReview
                        };
                    _context.SellFactorRequesterReceivers.Add(sellFactorRequesterReceiver);
                }
            }
            else
            {
                currentAddRequesterAndReceiverToSellFactor.IsDeleted = true;
                currentAddRequesterAndReceiverToSellFactor.RemoveDateTime = _now;
                currentAddRequesterAndReceiverToSellFactor.UpdaterId = _userId;
            }
        }
        else
        {
            if (request.AddRequesterAndReceiverToSellFactor != null)
            {
                clsSellFactorRequesterReceiver sellFactorRequesterReceiver =
                    new clsSellFactorRequesterReceiver()
                    {
                        SellFactorId = sellFactor.ID,
                        UserRequesterId = request.AddRequesterAndReceiverToSellFactor.UserRequesterId,
                        UserReceiverId = request.AddRequesterAndReceiverToSellFactor.UserReceiverId,
                        InsertDateTime = _now,
                        CreatorId = _userId,
                        SellFactorReviewNumber = lngcurrentReview
                    };
                _context.SellFactorRequesterReceivers.Add(sellFactorRequesterReceiver);
            }
        }


        var currentlstAccountingHeadForSellFactor = _context.AccountingHeadSellFactors.Where(x => x.SellFactorId == sellFactor.ID).ToList();
        foreach (var item in currentlstAccountingHeadForSellFactor)
        {
            item.IsDeleted = true;
            item.RemoveDateTime = _now;
            item.DeleterId = _userId;
        }
        if (request.lstAccountingHeadForSellFactor != null)
        {
            if (request.lstAccountingHeadForSellFactor.Count != 0)
            {
                bool blnCheckAHIsNotNode = false;
                string strAHIsNotNodeName = "";
                foreach (var reqForm in request.lstAccountingHeadForSellFactor)
                {
                    bool hasChild = _context.AccountingHeads.Any(x => x.ParentId == reqForm.AccountingHeadId);
                    if (hasChild)
                    {
                        blnCheckAHIsNotNode = true;
                        clsAccountingHead? AH = _context.AccountingHeads.Where(x => x.ID == reqForm.AccountingHeadId).FirstOrDefault();
                        strAHIsNotNodeName += AH.Name + " , ";
                    }
                }

                if (blnCheckAHIsNotNode)
                {
                    return new ResultDto
                    {
                        Message = "the selected AccountingHead is not Node , " + strAHIsNotNodeName,
                    };
                }

                List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefault =
                    _context.AccountingHeadDefaultForRecieptses.Where(x => x.IsActive == true).ToList();

                if (request.lstAccountingHeadForSellFactor.Count != 0)
                {
                    foreach (var reqForm in request.lstAccountingHeadForSellFactor)
                    {
                        foreach (var item in lstAccountingHeadDefault)
                        {
                            if (reqForm.QuestionSettingId == item.QuestionSettingId)
                            {
                                if (reqForm.AccountingHeadId != item.AccountingHeadId)//Default is Changes
                                {
                                    clsAccountingHeadSellFactor accountingHeadSellFactor = new clsAccountingHeadSellFactor
                                    {
                                        QuestionSettingId = reqForm.QuestionSettingId,
                                        AccountingHeadId = reqForm.AccountingHeadId,
                                        SellFactorId = sellFactor.ID,
                                        UserId = reqForm.UserId,
                                        CreatorId = _userId,
                                        InsertDateTime = _now,
                                        SellFactorReviewNumber = lngcurrentReview
                                    };
                                    _context.AccountingHeadSellFactors.Add(accountingHeadSellFactor);

                                    //clsAccountingHead accountingHead = lstAccountingHead.FirstOrDefault(x => x.ID == reqForm.AccountingHeadId);
                                    //if (accountingHead != null)
                                    //{
                                    //    if (accountingHead.IsDetailed)
                                    //    {
                                    //        clsAccountingHeadRequiredDetailedValue accountingHeadRequiredDetailedValue = new clsAccountingHeadRequiredDetailedValue
                                    //        {
                                    //            Color = "",
                                    //            Size = "",
                                    //            Properties = "",
                                    //            AccountingNumber = "",
                                    //            ProductModelStockCount = 0,
                                    //            Storehouse = "",
                                    //            Weight = "",
                                    //            InsertDateTime = dateTimeNow,
                                    //            CreatorId = gCurrentUserId,
                                    //            AccountingHeadId = reqForm.AccountingHeadId,
                                    //            SourceId = currentSellFactor.ID,
                                    //            Type = TypeOfSourceRequiredDetailed.SellFactor,
                                    //        };
                                    //        _context.AccountingHeadRequiredDetailedValues.Add(accountingHeadRequiredDetailedValue);
                                    //    }
                                    //}

                                }
                                else if (reqForm.UserId != null)//Default is Changes
                                {
                                    clsAccountingHeadSellFactor accountingHeadSellFactor = new clsAccountingHeadSellFactor
                                    {
                                        QuestionSettingId = reqForm.QuestionSettingId,
                                        AccountingHeadId = reqForm.AccountingHeadId,
                                        SellFactorId = sellFactor.ID,
                                        UserId = reqForm.UserId,
                                        CreatorId = _userId,
                                        InsertDateTime = _now,
                                        SellFactorReviewNumber = lngcurrentReview
                                    };
                                    _context.AccountingHeadSellFactors.Add(accountingHeadSellFactor);
                                }
                            }
                        }
                    }
                }
            }
        }

        var currentlstSellFactorChequePaper = _context.SellFactorChequePapers.Where(x => x.SellFactorId == sellFactor.ID).ToList();
        long SellFactorChequePaperReview = 1;
        if (currentlstSellFactorChequePaper.Count != 0)
        {
            SellFactorChequePaperReview = currentlstSellFactorChequePaper.First().review + 1;
            foreach (var item in currentlstSellFactorChequePaper)
            {
                clsSellFactorHistoryChequePaperReview sellFactorHistoryChequePaperReview = new clsSellFactorHistoryChequePaperReview
                {
                    SellFactorChequePaperId = item.ID,
                    SellFactorHistoryId = sellFactorHistory.ID,
                    ChequePaperSellFactorReview = item.review,
                    CreatorId = _userId,
                    InsertDateTime = _now,
                };
                _context.SellFactorHistoryChequePaperReviews.Add(sellFactorHistoryChequePaperReview);

                item.IsDeleted = true;
                item.RemoveDateTime = _now;
                item.CreatorId = _userId;
            }
        }
        if (request.lstSellFactorChequePaper is { Count: > 0 })
        {
            foreach (var chequePaper in request.lstSellFactorChequePaper)
            {
                var SellFactorChequePapersValue = clsChangeToCurrencyBase.Change(currencyConversionRate, chequePaper.Value);

                _context.SellFactorChequePapers.Add(new clsSellFactorChequePaper
                {
                    SellFactorId = sellFactor.ID,
                    BackNumber = chequePaper.BackNumber,
                    Value = chequePaper.Value,
                    ValueInBaseCurrency = SellFactorChequePapersValue,
                    SerialNumber = chequePaper.SerialNumber,
                    UserId = chequePaper.UserId,
                    OwnerCheque = chequePaper.OwnerCheque,
                    BankId = chequePaper.BankId,
                    BranchName = chequePaper.BranchName,
                    AccountNum = chequePaper.AccountNum,
                    IssuanceDate = chequePaper.IssuanceDate,
                    DueDate = chequePaper.DueDate,
                    Description = chequePaper.Description,
                    CreatorId = _userId,
                    InsertDateTime = _now,
                    review = SellFactorChequePaperReview,
                    //SellFactorReviewNumber = lngcurrentReview
                });
            }
        }

        var currentLstPayingTypeMixedForSellFactorInsert = _context.SellFactorPayingTypeMixeds.Where(x => x.SellFactorId == sellFactor.ID).ToList();
        if (currentLstPayingTypeMixedForSellFactorInsert != null)
        {
            foreach (var item in currentLstPayingTypeMixedForSellFactorInsert)
            {
                item.IsDeleted = true;
                item.RemoveDateTime = _now;
                item.DeleterId = _userId;
            }
        }
        long PayingTypeMixChequePaperReview = 1;
        if (request.LstPayingTypeMixedForSellFactorInsert != null)
        {
            //clsBaseInfo SellFactorPayingType = AllBaseInfo.FirstOrDefault(x => x.ID == request.SellFactorPayingTypeId);
            if (payingType == "Mixed")
            {
                foreach (var item in request.LstPayingTypeMixedForSellFactorInsert)
                {

                    List<clsSellFactorPayingTypeMixedChequePaper> PayingTypeMixChequePaper = new List<clsSellFactorPayingTypeMixedChequePaper>();
                    foreach (var PMCP in PayingTypeMixChequePaper)
                    {
                        var SellFactorPayingTypeMixedChequePaperValue = clsChangeToCurrencyBase.Change(currencyConversionRate, PMCP.Value);

                        clsSellFactorPayingTypeMixedChequePaper PTMCP = new clsSellFactorPayingTypeMixedChequePaper
                        {
                            AccountNum = PMCP.AccountNum,
                            BackNumber = PMCP.BackNumber,
                            BankId = PMCP.BankId,
                            BranchName = PMCP.BranchName,
                            CreatorId = _userId,
                            InsertDateTime = _now,
                            Description = PMCP.Description,
                            DueDate = PMCP.DueDate,
                            IssuanceDate = PMCP.IssuanceDate,
                            OwnerCheque = PMCP.OwnerCheque,
                            review = PMCP.review,
                            SellFactorPayingTypeMixedId = PMCP.SellFactorPayingTypeMixedId,
                            SerialNumber = PMCP.SerialNumber,
                            UserId = PMCP.UserId,
                            Value = PMCP.Value,
                            ValueInBaseCurrency = SellFactorPayingTypeMixedChequePaperValue,
                            //SellFactorReviewNumber=PMCP.SellFactorReviewNumber
                        };
                        PayingTypeMixChequePaper.Add(PMCP);
                    }

                    //List<clsSellFactorPayingTypeMixedChequePaper> PayingTypeMixChequePaper = _mapper.Map<List<clsSellFactorPayingTypeMixedChequePaper>>(item.lstPayingTypeMixChequePaper);
                    if (PayingTypeMixChequePaper.Count != 0)
                    {
                        PayingTypeMixChequePaperReview = PayingTypeMixChequePaper.First().review + 1;
                        foreach (var PTMChP in PayingTypeMixChequePaper)
                        {
                            clsSellFactorHistoryChequePaperReview sellFactorHistoryChequePaperReview = new clsSellFactorHistoryChequePaperReview
                            {
                                SellFactorChequePaperId = PTMChP.ID,
                                SellFactorHistoryId = sellFactorHistory.ID,
                                ChequePaperSellFactorReview = PTMChP.review,
                                CreatorId = _userId,
                                InsertDateTime = _now,
                            };
                            _context.SellFactorHistoryChequePaperReviews.Add(sellFactorHistoryChequePaperReview);

                            PTMChP.IsDeleted = true;
                            PTMChP.RemoveDateTime = _now;
                            PTMChP.CreatorId = _userId;
                        }
                    }
                    if (item.lstAHSFPM.Count != 0)
                    {
                        bool blnCheckAHIsNotNode = false;
                        string strAHIsNotNodeName = "";
                        foreach (var reqForm in item.lstAHSFPM)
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
                            return new ResultDto
                            {
                                Message = "the selected AccountingHead is not Node , " + strAHIsNotNodeName,
                            };
                        }
                    }
                }
            }

            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefault =
                _context.AccountingHeadDefaultForRecieptses.Where(x => x.IsActive == true).ToList();

            if (request.LstPayingTypeMixedForSellFactorInsert.Count != 0)
            {
                foreach (var PayingTypeMix in request.LstPayingTypeMixedForSellFactorInsert)
                {
                    Guid SellFactorPayingTypeMixedID = Guid.NewGuid();

                    var sellFactorPayingTypeMixedValuePrice = clsChangeToCurrencyBase.Change(currencyConversionRate, PayingTypeMix.ValuePrice);

                    clsSellFactorPayingTypeMixed sellFactorPayingTypeMixed = new clsSellFactorPayingTypeMixed
                    {
                        ID = SellFactorPayingTypeMixedID,
                        SellFactorId = sellFactor.ID,
                        PayingTypeId = PayingTypeMix.PayingTypeId,
                        ValuePrice = PayingTypeMix.ValuePrice,
                        ValuePriceInBaseCurrency = sellFactorPayingTypeMixedValuePrice,
                        NumOfDoc = PayingTypeMix.NumOfDoc,
                        CreatorId = _userId,
                        InsertDateTime = _now,
                        SellFactorReviewNumber = lngcurrentReview
                    };
                    _context.SellFactorPayingTypeMixeds.Add(sellFactorPayingTypeMixed);
                    foreach (var AHSHRPM in PayingTypeMix.lstAHSFPM)
                    {
                        foreach (var item in lstAccountingHeadDefault)
                        {
                            if (AHSHRPM.QuestionSettingId == item.QuestionSettingId)
                            {
                                if (AHSHRPM.AccountingHeadId != item.AccountingHeadId)//Default is Changes
                                {
                                    clsAccountingHeadSellFactorPayingTypeMixed accountingHeadSellFactorPayingTypeMixed = new clsAccountingHeadSellFactorPayingTypeMixed
                                    {
                                        QuestionSettingId = AHSHRPM.QuestionSettingId,
                                        AccountingHeadId = AHSHRPM.AccountingHeadId,
                                        //UserId= AHSHRPM.user
                                        SellFactorPayingTypeMixedId = SellFactorPayingTypeMixedID,
                                        CreatorId = _userId,
                                        InsertDateTime = _now,
                                        SellFactorReviewNumber = lngcurrentReview
                                    };
                                    _context.AccountingHeadSellFactorPayingTypeMixeds.Add(accountingHeadSellFactorPayingTypeMixed);
                                }
                            }
                        }
                    }
                    if (PayingTypeMix.lstPayingTypeMixChequePaper != null)
                    {
                        foreach (var PTMChequePaper in PayingTypeMix.lstPayingTypeMixChequePaper)
                        {
                            var sellFactorPayingTypeMixedChequePaperValue = clsChangeToCurrencyBase.Change(currencyConversionRate, PTMChequePaper.Value);

                            clsSellFactorPayingTypeMixedChequePaper sellFactorPayingTypeMixedChequePaper
                                = new clsSellFactorPayingTypeMixedChequePaper
                                {
                                    SellFactorPayingTypeMixedId = SellFactorPayingTypeMixedID,
                                    BackNumber = PTMChequePaper.BackNumber,
                                    Value = PTMChequePaper.Value,
                                    ValueInBaseCurrency = sellFactorPayingTypeMixedChequePaperValue,
                                    SerialNumber = PTMChequePaper.SerialNumber,
                                    UserId = PTMChequePaper.UserId,
                                    OwnerCheque = PTMChequePaper.OwnerCheque,
                                    BankId = PTMChequePaper.BankId,
                                    BranchName = PTMChequePaper.BranchName,
                                    AccountNum = PTMChequePaper.AccountNum,
                                    IssuanceDate = PTMChequePaper.IssuanceDate,
                                    DueDate = PTMChequePaper.DueDate,
                                    Description = PTMChequePaper.Description,
                                    CreatorId = _userId,
                                    InsertDateTime = _now,
                                    review = PayingTypeMixChequePaperReview,
                                    //SellFactorReviewNumber = lngcurrentReview
                                };
                            _context.SellFactorPayingTypeMixedChequePapers.Add(sellFactorPayingTypeMixedChequePaper);
                        }
                    }
                }
            }
        }

        //bool blnHasWorkFlowLevelForSHR = _context.WorkFollowLevels.Include(x => x.WorkFollow).ThenInclude(x => x.WorkFollowType)
        //        .Any(x => x.WorkFollow.WorkFollowType.Name.ToLower() == "sellfactor");

        if (!IsTemp)
        {
            var qryWorkFollows = _context.WorkFollows.Where(x => x.WorkFollowType.Name.ToLower() == "sellfactor").Select(item => new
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
            // گردش کار برای فاکتور فروش تعریف نشده است
            if (!blnHasActiveWorkFlowForSHR)
            {
                // تایید کردن فاکتور
                sellFactor.Confirm = true;

                List<clsProductModelStockSellFactor> lstPMStockSF = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == request.SellFactorId).ToList();
                List<Guid> lstPMStockSFStockIds = lstPMStockSF.Select(x => x.ProductModelStockId).ToList();
                ///چون محصول قبلا در فاکتور خرید درج و تایید شده است در نتیجه نیازی به بررسی استوک نمیباشد، چون قطعا محصول مد نظر در استوک درج شده است
                List<clsProductModelStock> lstPMStocks = _context.ProductModelStocks.Where(x => lstPMStockSFStockIds.Contains(x.ID)).ToList();

                //List<Guid> lstProductModelIds = lstPMStockSF.Select(x => x.ProductModelStockId).ToList();

                //List<clsProductModelStock> lstPMS = _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties).Where(x => lstProductModelIds.Contains(x.ProductModelId)).ToList();

                //List<clsProductModelStockSellFactor> lstProductModelStockSellFactor = _context.ProductModelStockSellFactors.Where(x => lstPMStocks.Select(x => x.ID).Contains(x.ProductModelStockId)).ToList();

                decimal SumProfit = 0;
                decimal SumProfitInBaseCurrency = 0;
                foreach (var PMStock in lstPMStocks)
                {
                    List<clsProductModelStockHistory> lstPMStockHistory = _context.ProductModelStockHistories.Where(x => x.ProductModelStockId == PMStock.ID && x.Confirm == true).ToList();
                    long lngBuy = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Buy).Sum(x => x.Count);
                    long lngSell = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Sell).Sum(x => x.Count);
                    foreach (var PMStockSF in lstPMStockSF)
                    {
                        //List<clsProductModelStockSellFactor> currentPMSSF =
                        //lstProductModelStockSellFactor.Where(x => x.ProductModelStockId == PMStockSF.ProductModelStockId).ToList();
                        //long lngSumOpenFactor = currentPMSSF.Sum(x => x.Count);
                        if (PMStock.ID == PMStockSF.ProductModelStockId)
                        {
                            SumProfit += PMStockSF.Profit;
                            SumProfitInBaseCurrency += PMStockSF.ProfitInBaseCurrency;
                            PMStockSF.Confirm = true;
                            lngSell += PMStockSF.Count;
                            clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
                            {
                                ProductModelStockId = PMStock.ID,
                                Type = ProductModelStockBuySellType.Sell,
                                Count = PMStockSF.Count,
                                Confirm = true,
                                SellPrice = PMStockSF.SellPrice,
                                SellPriceInBaseCurrency = PMStockSF.SellPriceInBaseCurrency,
                                SourceId = PMStockSF.ID,
                                InsertDateTime = _now,
                                CreatorId = _userId
                            };
                            _context.ProductModelStockHistories.Add(productModelStockHistory);
                        }
                        //clsProductModelStockHistory PMStockHistory = lstPMStockHistory.Where(x => x.SourceId == PMStockSF.ID).FirstOrDefault();
                        //if (PMStockHistory != null)
                        //{
                        //    if (PMStockHistory.Count == 0)
                        //    {
                        //        lngSell += PMStockSF.Count;
                        //        clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
                        //        {
                        //            ProductModelStockId = PMStock.ID,
                        //            Type = 2,
                        //            Count = PMStockSF.Count,
                        //            Confirm = true,
                        //            SourceId = PMStockSF.ID,
                        //            InsertDateTime = dateTimeNow,
                        //            CreatorId = gCurrentUserId
                        //        };
                        //        _context.ProductModelStockHistories.Add(productModelStockHistory);
                        //    }
                        //    ///در صورتی که فاکتور تایید شده قابل ویرایش باشد این قسمت فعال میشود
                        //    else
                        //    {
                        //        //قبلا در تاریخجه ثبت شده ولی مقدار آن تغییر یافته است، بایستی تاریخجه تغییر یابد و مقدار کل نیز از مقدار تاریخجه کم شده و مقدار جدید به آن اضافه گردد
                        //        if (PMStockHistory.Count != PMStockSF.Count)
                        //        {
                        //            PMStockHistory.Count = PMStockSF.Count;
                        //            PMStockHistory.UpdaterId = gCurrentUserId;
                        //            PMStockHistory.UpdateDateTime = dateTimeNow;
                        //            lngSell = lngSell - PMStockHistory.Count + PMStockSF.Count;
                        //        }
                        //    }
                        //}


                        //if (PMStock.ID == PMStockSF.ProductModelStockId)
                        //{
                        //PMStock.StockCount -= PMStockSF.Count;
                        ////در تاریخچه نیز بایستی ثبت گردد
                        ///
                        //clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
                        //{
                        //    ProductModelStockId = PMStock.ID,
                        //    Type = 2,
                        //    Count = PMStockSF.Count,
                        //    Confirm = true,
                        //    SourceId = PMStockSF.ID,
                        //};
                        //_context.ProductModelStockHistories.Add(productModelStockHistory);
                        //}
                    }


                    long AllExistCount = lngBuy - lngSell;

                    PMStock.StockCount = AllExistCount;
                    PMStock.UpdateDateTime = _now;
                    PMStock.UpdaterId = _userId;


                    ////تعداد موجودی انبار کمتر از تعداد درخواستی می باشد
                    if (AllExistCount < 0)
                    {
                        //بررسی اینکه امکان فروش منفی وجود دارد یا خیر؟
                        //در صورت امکان وجود فروش منفی فاکتور با تعداد منفی ثبت میشود،
                        //تعداد محصولات ناموجود در پیش فاکتوری برای بعد بایستی ثبت گردد
                        bool? blnAnswerValue = null;
                        clsSetting? setting = _context.Settings.SingleOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "NegativeSell".ToUpper());
                        if (setting != null)
                        {
                            blnAnswerValue = setting.AnswerBool;
                        }
                        bool blnAnswerValue1 = blnAnswerValue ?? false;
                        if (!blnAnswerValue1)
                        {
                            return new ResultDto
                            {
                                Message = ConstantKeys.CountGreaterThanExist //"Count of request product greater than exist in Storehouse"
                            };
                        }
                    }
                }

                sellFactor.AllProfit = SumProfit;
                sellFactor.AllProfitInBaseCurrency = SumProfitInBaseCurrency;
                //var ss = _context.ChangeTracker.Entries(result).Navigations.First();
                //var navigation = _context.ChangeTracker.Entries<clsStoreHouseReceipt>().FirstOrDefault(ent => ent.Entity == result).OriginalValues;
                ///سند زدن
                await _context.SaveChangesAsync();

                long DocNumber = 0;
                //چون کد فاکتور فروش و فاکتور خرید و سایر فاکتور هایی که سند میخورند، ممکن است مشابه باشند
                //پس در نتیجه ممکن است فاکتور خریدی یا فروشی رو دیگری ثبت گردد
                //پس بایستی در کویری زیر بررسی گردد که هر نوع فاکتور با همان نوع مقایسه گردد
                clsDocument? currentDocument = _context.Documents.FirstOrDefault(x => x.FactorCode == sellFactor.Code && x.factorType == FactorType.SellFactor);
                //در صورتی که قبلا برای این فاکتور سند درج شده باشد

                if (currentDocument != null)
                {
                    //در صورت پیدا نمودن فاکتور، بایستی 
                    //RecordID
                    //سند پیدا شده
                    //نیز آیدی فاکتور ارسالی باشد
                    if (currentDocument.RecordId == request.SellFactorId)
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
                            CreatorId = _userId,
                            InsertDateTime = _now,
                            review = currentDocument.review
                        };
                        _context.DocumentHistories.Add(documentHistory);

                        //DocNumber = currentDocument.Number;
                        //currentDocument.IsDeleted = true;
                        //currentDocument.DeleterId = gCurrentUserId;
                        //currentDocument.RemoveDateTime = dateTimeNow;


                        string UserFullName = sellFactor.UserBuyer != null ? sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName : "";
                        //شماره سند تغییر نمی کند
                        currentDocument.Number = currentDocument.Number;
                        currentDocument.Comment = "سند فاکتور فروش به شماره " + currentDocument.FactorCode + " فروش به "
                            + UserFullName;
                        currentDocument.UpdateDateTime = _now;
                        currentDocument.UpdaterId = _userId;
                        currentDocument.IsUpdate = true;
                        //تاریخ سند جدید درج میگردد
                        currentDocument.Date = _now;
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
                                    InsertDateTime = _now,
                                    CreatorId = _userId,
                                };
                                _context.clsDocumentHistoryDocumentDetailsReviewes.Add(documentHistoryDocumentDetailsReview);

                                item.IsDeleted = true;
                                item.DeleterId = _userId;
                                item.RemoveDateTime = _now;
                            }
                        }
                        SellFactorAutoDocumentingUpdateService.SellFactorAutoDocumenting(_context, sellFactor.ID, currentDocument, lngDDReview, UserFullName, _userId, _now, LanguageId, blnAnswerBoolTCFAD);
                        await _context.SaveChangesAsync();
                    }
                    //سند پیدا شده مربوط به فاکتور ارسالی نمیباشد،
                    //در نتیجه بایستی سندی جدید درج گردد
                    else
                    {
                        if (sellFactor.ProductModelSellFactors != null)
                        {
                            if (sellFactor.ProductModelSellFactors.Count != 0)
                            {
                                long lngDDReview = 1;
                                string UserFullName = buyer.FirstName + " " + buyer.LastName;

                                Guid DocumentTypeId = allBaseInfo
                                    .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").Select(x => x.ID).FirstOrDefault();
                                Guid SFId = Guid.NewGuid();

                                bool blnCheck = true;
                                long number = 0;

                                if (DocNumber != 0)
                                {
                                    number = DocNumber;
                                }
                                else
                                {
                                    if (sellFactor.DocumentNumber != null && sellFactor.DocumentNumber != 0)
                                    {
                                        blnCheck = _context.Documents.Any(x => x.Number == sellFactor.DocumentNumber);
                                        number = sellFactor.DocumentNumber.Value;
                                    }
                                    if (blnCheck)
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
                                    Comment = "سند فاکتور فروش به شماره " + sellFactor.Code + " فروش به " + UserFullName,
                                    ID = SFId,
                                    factorType = FactorType.SellFactor,
                                    RecordId = sellFactor.ID,
                                    CreatorId = _userId,
                                    Date = _now,
                                    Type = DocumentTypeId,
                                    IsTemp = false,
                                    Number = number,
                                    FactorCode = sellFactor.Code,
                                    InsertDateTime = _now
                                };
                                _context.Documents.Add(document);

                                SellFactorAutoDocumentingUpdateService.SellFactorAutoDocumenting(_context, sellFactor.ID, document, lngDDReview, UserFullName, _userId, _now, LanguageId, blnAnswerBoolTCFAD);

                                //SellFactorAutoDocumentingService.SellFactorAutoDocumenting(_context, currentSellFactor.ID, DocNumber, gCurrentUserId, dateTimeNow,LanguageId);
                                await _context.SaveChangesAsync();
                            }
                        }
                    }
                }
                else
                {
                    if (sellFactor.ProductModelSellFactors != null)
                    {
                        if (sellFactor.ProductModelSellFactors.Count != 0)
                        {
                            long lngDDReview = 1;
                            string UserFullName = buyer.FirstName + " " + buyer.LastName;

                            Guid DocumentTypeId = allBaseInfo
                                .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").Select(x => x.ID).FirstOrDefault();
                            Guid SFId = Guid.NewGuid();

                            bool blnCheck = true;
                            long number = 0;

                            if (DocNumber != 0)
                            {
                                number = DocNumber;
                            }
                            else
                            {
                                if (sellFactor.DocumentNumber != null && sellFactor.DocumentNumber != 0)
                                {
                                    blnCheck = _context.Documents.Any(x => x.Number == sellFactor.DocumentNumber);
                                    number = sellFactor.DocumentNumber.Value;
                                }
                                if (blnCheck)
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
                                Comment = "سند فاکتور فروش به شماره " + sellFactor.Code + " فروش به " + UserFullName,
                                ID = SFId,
                                factorType = FactorType.SellFactor,
                                RecordId = sellFactor.ID,
                                CreatorId = _userId,
                                Date = _now,
                                Type = DocumentTypeId,
                                IsTemp = false,
                                Number = number,
                                FactorCode = sellFactor.Code,
                                InsertDateTime = _now
                            };
                            _context.Documents.Add(document);

                            SellFactorAutoDocumentingUpdateService.SellFactorAutoDocumenting(_context, sellFactor.ID, document, lngDDReview, UserFullName, _userId, _now, LanguageId, blnAnswerBoolTCFAD);

                            //SellFactorAutoDocumentingService.SellFactorAutoDocumenting(_context, currentSellFactor.ID, DocNumber, gCurrentUserId, dateTimeNow,LanguageId);
                            await _context.SaveChangesAsync();
                        }
                    }
                }
            }
            else
            {
                // جهت بررسی اینکه یکبار رویداد برای هر فاکتور درج گردد
                bool HasEventInserted = _context.WorkFollowEvents.Any(x => x.RecordId == request.SellFactorId);
                if (!HasEventInserted)
                {
                    WorkFlowEventInsertService workFlowEventInsert = new WorkFlowEventInsertService();
                    workFlowEventInsert.InsertWorkFlowEvent(_context, "sellfactor", request.SellFactorId, currentUser);
                }
                await _context.SaveChangesAsync();
            }
        }
        else
        {
            await _context.SaveChangesAsync();
        }
        result.IsSuccess = true;
        result.Message = ConstantKeys.InsertDoneSuccessfully;
        return result;
    }
}