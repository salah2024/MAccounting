using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowEventConfirmReject;
using Accounting.Application.Services.Common.CalculateAveragePrice;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.Common.CheckPropertySubProperty;
using Accounting.Application.Services.Common.SellFactorAutoDocumentingUpdate;
using Accounting.Application.Services.Common.SellFactorReturnAutoDocumenting;
using Accounting.Application.Services.Common.StorehouseReceiptAutoDocumenting;
using Accounting.Application.Services.Common.StorehouseReceiptReturnAutoDocumenting;
using Accounting.Application.Services.WorkFollowSection.WorkFlow.Commands.WorkFlowConfirmReject;
using Accounting.Application.Services.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowEventConfirmReject;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Accounting.Domain.Entities.WorkFollow;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowConfirmReject;

public class WorkFlowEventConfirmRejectService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService, IMapper mapper) : IWorkFlowEventConfirmRejectService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid gCurrentUserId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly Guid LanguageId = httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
    private readonly DateTime dateTimeNow = dateTimeService.GetDateTimeNow();
    private readonly IMapper _mapper = mapper;
    private bool? blnAnswerBoolTCFAD = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    public ResultDto WorkFlowEventConfirmReject(WorkFlowEventConfirmRejectDto reqFrm)
    {
        clsUserInfo? currentUser = _context.Users.Where(x => x.Id == gCurrentUserId).FirstOrDefault();
        string UserFullName = currentUser.FirstName + " " + currentUser.LastName;

        WorkFollowEventStateForConfirmRejectDto? WFESCR = _context.WorkFollowEventStates.Include(x => x.WorkFollowEvent).Where(x => x.ID == reqFrm.workFlowEventStateId)
            .Select(item => new WorkFollowEventStateForConfirmRejectDto
            {
                RecordId = item.WorkFollowEvent.RecordId,
                WorkFlowId = item.WorkFollowEvent.WorkFollowId
            }).FirstOrDefault();

        if (WFESCR == null)
        {
            return new ResultDto
            {
                IsSuccess = false,
                Message = ConstantKeys.EventConfirm //"this event has been confirmed"
            };
        }
        var WorkFollow = _context.WorkFollows.Include(x => x.WorkFollowType).Where(x => x.ID == WFESCR.WorkFlowId)
            .Select(item => new WorkFlowEventForConfirmRejectDto
            {
                WorkFollowTypeName = item.WorkFollowType.Name
            }).FirstOrDefault();

        switch (WorkFollow.WorkFollowTypeName.ToLower())
        {
            case "buyfactor-storehousereceipt":
                {
                    List<clsWorkFollowLevel> lstWorkFollowLevels = _context.WorkFollowLevels.Where(x => x.WorkFollowId == WFESCR.WorkFlowId).OrderBy(x => x.Order).ToList();
                    clsWorkFollowEventState? currentWorkFollowEventState = _context.WorkFollowEventStates.Where(x => x.ID == reqFrm.workFlowEventStateId).FirstOrDefault();
                    currentWorkFollowEventState.Confirm = reqFrm.confirm;
                    currentWorkFollowEventState.UpdateDateTime = dateTimeNow;
                    currentWorkFollowEventState.UserConfirmRejectId = gCurrentUserId;
                    bool blnCheck = false;

                    if (reqFrm.confirm)
                    {
                        foreach (var item in lstWorkFollowLevels)
                        {
                            if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
                            {
                                if (currentWorkFollowEventState.WorkFollowLevelNum + 1 <= lstWorkFollowLevels.Count - 1)
                                {
                                    //clsWorkFollowEvent workFollowEvent = new clsWorkFollowEvent
                                    //{
                                    //    WorkFollowId = reqFrm.workFollowId,
                                    //    RecordId = reqFrm.recordId,
                                    //};
                                    //_context.WorkFollowEvents.Add(workFollowEvent);

                                    clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                                    {
                                        Title = "New StoreHouseReceipt",
                                        Description = "confirm from " + currentUser.FirstName + " " + currentUser.LastName + " , "//کاربر جاری اینجا درج گردد
                                                      + reqFrm.description,
                                        Confirm = null,
                                        WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
                                        WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum + 1,
                                        UserConfirmRejectId = null,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId,
                                    };
                                    _context.WorkFollowEventStates.Add(workFollowEventState);
                                    break;
                                }
                                else
                                {
                                    blnCheck = true;
                                    break;
                                }
                            }
                        }
                        if (blnCheck)
                        {
                            ///یک پیغام مبنی بر تایید حواله به کاربر سازنده ارسال میگردد

                            ///فاکتور تایید میشود
                            clsStoreHouseReceipt? storeHouseReceipt = _context.StoreHouseReceipts.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
                            storeHouseReceipt.Confirm = true;

                            List<clsProductModelStoreHouseReceipt> lstPMSHR = _context.ProductModelStoreHouseReceipts.Include(x => x.ProductModelStoreHouseReceiptPropertySubProperties).Where(x => x.StoreHouseReceiptId == WFESCR.RecordId).ToList();
                            List<Guid> lstProductModelIds = lstPMSHR.Select(x => x.ProductModelId).ToList();

                            List<clsProductModelStock> lstPMS = _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties).Where(x => lstProductModelIds.Contains(x.ProductModelId)).ToList();

                            foreach (var PMStoreHouseReceipt in lstPMSHR)
                            {
                                decimal dBuyPriceInBaseCurrency = 0;
                                decimal dMainSellPriceInBaseCurrency = 0;

                                //if (blnIsDoneCurrencyChange)
                                //{
                                //    dBuyPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, PMStoreHouseReceipt.BuyPrice);
                                //    dMainSellPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, PMStoreHouseReceipt.MainSellPrice);

                                //}

                                bool blnFindProductInStock = false;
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
                                        SourceId = PMStoreHouseReceipt.ID
                                    };
                                    _context.ProductModelStockHistories.Add(productModelStockHistory);

                                    clsProductModelStock productModelStock = new clsProductModelStock
                                    {
                                        ID = gPMSId,
                                        ProductDate = PMStoreHouseReceipt.ProductionDate,
                                        ExpireDate = PMStoreHouseReceipt.ExpireDate,
                                        MainSellPrice = PMStoreHouseReceipt.MainSellPrice,
                                        ProductModelId = PMStoreHouseReceipt.ProductModelId,
                                        StorehouseId = PMStoreHouseReceipt.StorehouseId,
                                        StockCount = PMStoreHouseReceipt.AllCount,
                                        BuyPrice = PMStoreHouseReceipt.BuyPrice,
                                        BuyPriceInBaseCurrency = dBuyPriceInBaseCurrency,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId,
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
                            }
                            ///اینجا سند زده میشود
                            ///
                            long DocNumber = 0;
                            //چون کد فاکتور فروش و فاکتور خرید و سایر فاکتور هایی که سند میخورند، ممکن است مشابه باشند
                            //پس در نتیجه ممکن است فاکتور خریدی یا فروشی رو دیگری ثبت گردد
                            //پس بایستی در کویری زیر بررسی گردد که هر نوع فاکتور با همان نوع مقایسه گردد
                            clsDocument? currentDocument = _context.Documents.FirstOrDefault(x => x.FactorCode == storeHouseReceipt.Code && x.factorType == FactorType.StoreHouseReciept);
                            //در صورتی که قبلا برای این فاکتور سند درج شده باشد
                            if (currentDocument != null)
                            {
                                //در صورت پیدا نمودن فاکتور، بایستی 
                                //RecordID
                                //سند پیدا شده
                                //نیز آیدی فاکتور ارسالی باشد
                                if (currentDocument.RecordId == storeHouseReceipt.ID)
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

                                    //شماره سند تغییر نمی کند
                                    currentDocument.Number = currentDocument.Number;
                                    currentDocument.Comment = "سند حواله انبار به شماره " + currentDocument.Number + " خرید از "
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
                                    StorehouseReceiptAutoDocumentingUpdateService.StorehouseReceiptAutoDocumenting(_context, storeHouseReceipt.ID, currentDocument, lngDDReview, UserFullName, gCurrentUserId, dateTimeNow, LanguageId);
                                    _context.SaveChanges();
                                }
                                else
                                {
                                    if (storeHouseReceipt.ProductModelStoreHouseReceipts != null)
                                    {
                                        if (storeHouseReceipt.ProductModelStoreHouseReceipts.Count != 0)
                                        {
                                            var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
                                            clsBaseInfo? BaseInfo = AllBaseInfo
                                                .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").FirstOrDefault();

                                            Guid DocumentTypeId = BaseInfo.ID;

                                            bool blnCheck1 = true;
                                            long number = 0;
                                            if (DocNumber != 0)
                                            {
                                                number = DocNumber;
                                            }
                                            else
                                            {
                                                if (storeHouseReceipt.DocumentNumber != null && storeHouseReceipt.DocumentNumber != 0)
                                                {
                                                    blnCheck1 = _context.Documents.Any(x => x.Number == storeHouseReceipt.DocumentNumber);
                                                    number = storeHouseReceipt.DocumentNumber.Value;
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
                                                Comment = "سند حواله انبار به شماره " + storeHouseReceipt.Code + " خرید از " + UserFullName,
                                                factorType = FactorType.StoreHouseReciept,
                                                RecordId = storeHouseReceipt.ID,
                                                CreatorId = gCurrentUserId,
                                                Date = dateTimeNow,
                                                Type = DocumentTypeId,
                                                IsTemp = false,
                                                Number = number,
                                                FactorCode = storeHouseReceipt.Code,
                                                IsDeleted = false,
                                                InsertDateTime = dateTimeNow,
                                                review = 1
                                            };
                                            _context.Documents.Add(document);
                                            StorehouseReceiptAutoDocumentingUpdateService.StorehouseReceiptAutoDocumenting(_context, storeHouseReceipt.ID, document, 1, UserFullName, gCurrentUserId, dateTimeNow, LanguageId);

                                            //StorehouseReceiptAutoDocumentingServiceWithObjectService.StorehouseReceiptAutoDocumentingWithObject(_context, result, gCurrentUserId);
                                            //StorehouseReceiptAutoDocumentingService.StorehouseReceiptAutoDocumenting(_context, storeHouseReceipt.ID, DocNumber, gCurrentUserId, dateTimeNow);
                                            _context.SaveChanges();
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (storeHouseReceipt.ProductModelStoreHouseReceipts != null)
                                {
                                    if (storeHouseReceipt.ProductModelStoreHouseReceipts.Count != 0)
                                    {
                                        var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
                                        clsBaseInfo? BaseInfo = AllBaseInfo
                                            .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").FirstOrDefault();

                                        Guid DocumentTypeId = BaseInfo.ID;

                                        bool blnCheck1 = true;
                                        long number = 0;
                                        if (DocNumber != 0)
                                        {
                                            number = DocNumber;
                                        }
                                        else
                                        {
                                            if (storeHouseReceipt.DocumentNumber != null && storeHouseReceipt.DocumentNumber != 0)
                                            {
                                                blnCheck1 = _context.Documents.Any(x => x.Number == storeHouseReceipt.DocumentNumber);
                                                number = storeHouseReceipt.DocumentNumber.Value;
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
                                            Comment = "سند حواله انبار به شماره " + storeHouseReceipt.Code + " خرید از " + UserFullName,
                                            factorType = FactorType.StoreHouseReciept,
                                            RecordId = storeHouseReceipt.ID,
                                            CreatorId = gCurrentUserId,
                                            Date = dateTimeNow,
                                            Type = DocumentTypeId,
                                            IsTemp = false,
                                            Number = number,
                                            FactorCode = storeHouseReceipt.Code,
                                            IsDeleted = false,
                                            InsertDateTime = dateTimeNow,
                                            review = 1
                                        };
                                        _context.Documents.Add(document);
                                        StorehouseReceiptAutoDocumentingUpdateService.StorehouseReceiptAutoDocumenting(_context, storeHouseReceipt.ID, document, 1, UserFullName, gCurrentUserId, dateTimeNow, LanguageId);

                                        //StorehouseReceiptAutoDocumentingServiceWithObjectService.StorehouseReceiptAutoDocumentingWithObject(_context, result, gCurrentUserId);
                                        //StorehouseReceiptAutoDocumentingService.StorehouseReceiptAutoDocumenting(_context, storeHouseReceipt.ID, DocNumber, gCurrentUserId, dateTimeNow);
                                        _context.SaveChanges();
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (var item in lstWorkFollowLevels)
                        {
                            if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
                            {
                                if (currentWorkFollowEventState.WorkFollowLevelNum - 1 < 0)
                                {
                                    //فاکتور تایید نمیشود
                                    clsStoreHouseReceipt? storeHouseReceipt = _context.StoreHouseReceipts.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
                                    storeHouseReceipt.Confirm = false;
                                    ///یک پیغام مبنی بر عدم تایید حواله به کاربر سازنده ارسال میگردد
                                }
                                if (currentWorkFollowEventState.WorkFollowLevelNum - 1 >= 0)
                                {
                                    //clsWorkFollowEvent workFollowEvent = new clsWorkFollowEvent
                                    //{
                                    //    WorkFollowId = reqFrm.workFollowId,
                                    //    RecordId = reqFrm.recordId,
                                    //};
                                    //_context.WorkFollowEvents.Add(workFollowEvent);

                                    clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                                    {
                                        Title = "New StoreHouseReceipt",
                                        Description = " reject by " + UserFullName + ", because " + reqFrm.description,
                                        Confirm = null,
                                        WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
                                        WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum - 1,
                                        UserConfirmRejectId = null,
                                        CreatorId = gCurrentUserId,
                                        InsertDateTime = dateTimeNow
                                    };
                                    _context.WorkFollowEventStates.Add(workFollowEventState);
                                    break;
                                }
                            }
                        }
                    }
                    break;
                }

            case "sellfactor":
                {
                    List<clsWorkFollowLevel> lstWorkFollowLevels = _context.WorkFollowLevels.Where(x => x.WorkFollowId == WFESCR.WorkFlowId).OrderBy(x => x.Order).ToList();
                    clsWorkFollowEventState? currentWorkFollowEventState = _context.WorkFollowEventStates.Where(x => x.ID == reqFrm.workFlowEventStateId).FirstOrDefault();
                    currentWorkFollowEventState.Confirm = reqFrm.confirm;
                    currentWorkFollowEventState.UpdateDateTime = dateTimeNow;
                    currentWorkFollowEventState.UserConfirmRejectId = gCurrentUserId;
                    bool blnCheck = false;

                    if (reqFrm.confirm)
                    {
                        foreach (var item in lstWorkFollowLevels)
                        {
                            if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
                            {
                                if (currentWorkFollowEventState.WorkFollowLevelNum + 1 <= lstWorkFollowLevels.Count - 1)
                                {
                                    //clsWorkFollowEvent workFollowEvent = new clsWorkFollowEvent
                                    //{
                                    //    WorkFollowId = reqFrm.workFollowId,
                                    //    RecordId = reqFrm.recordId,
                                    //};
                                    //_context.WorkFollowEvents.Add(workFollowEvent);

                                    clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                                    {
                                        Title = "New SellFactor",
                                        Description = "confirm from " + currentUser.FirstName + " " + currentUser.LastName + " , "//کاربر جاری اینجا درج گردد
                                                      + reqFrm.description,
                                        Confirm = null,
                                        WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
                                        WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum + 1,
                                        UserConfirmRejectId = null,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId,
                                    };
                                    _context.WorkFollowEventStates.Add(workFollowEventState);
                                    break;
                                }
                                else
                                {
                                    blnCheck = true;
                                    break;
                                }
                            }
                        }
                        if (blnCheck)
                        {
                            ///یک پیغام مبنی بر تایید فاکتور فروش به کاربر سازنده ارسال میگردد

                            ///فاکتور تایید میشود
                            clsSellFactor? sellFactor = _context.SellFactors.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
                            sellFactor.Confirm = true;

                            List<clsProductModelStockSellFactor> lstPMStockSF = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == WFESCR.RecordId).ToList();
                            List<Guid> lstPMStockSFStockIds = lstPMStockSF.Select(x => x.ProductModelStockId).ToList();

                            ///چون محصول قبلا در فاکتور خرید درج و تایید شده است در نتیجه نیازی به بررسی استوک نمیباشد، چون قطعا محصول مد نظر در استوک درج شده است
                            List<clsProductModelStock> lstPMStocks = _context.ProductModelStocks.Where(x => lstPMStockSFStockIds.Contains(x.ID)).ToList();

                            foreach (var PMStock in lstPMStocks)
                            {
                                List<clsProductModelStockHistory> lstPMStockHistory = _context.ProductModelStockHistories.Where(x => x.ProductModelStockId == PMStock.ID && x.Confirm == true).ToList();
                                long lngBuy = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Buy).Sum(x => x.Count);
                                long lngSell = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Sell).Sum(x => x.Count);

                                foreach (var PMStockSF in lstPMStockSF)
                                {

                                    PMStockSF.Confirm = true;
                                    lngSell += PMStockSF.Count;
                                    clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
                                    {
                                        ProductModelStockId = PMStock.ID,
                                        Type = ProductModelStockBuySellType.Sell,
                                        Count = PMStockSF.Count,
                                        SellPrice = PMStockSF.SellPrice,
                                        SellPriceInBaseCurrency = PMStockSF.SellPriceInBaseCurrency,
                                        Confirm = true,
                                        SourceId = PMStockSF.ID,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId
                                    };
                                    _context.ProductModelStockHistories.Add(productModelStockHistory);
                                }


                                long AllExistCount = lngBuy - lngSell;
                                PMStock.StockCount = AllExistCount;
                                PMStock.UpdateDateTime = dateTimeNow;
                                PMStock.UpdaterId = gCurrentUserId;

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
                                    bool blnAnswerValue1 = blnAnswerValue != null ? blnAnswerValue.Value : false;
                                    if (!blnAnswerValue1)
                                    {
                                        return new ResultDto
                                        {
                                            IsSuccess = false,
                                            Message = ConstantKeys.CountGreaterThanExist //"Count of request product greater than exist in Storehouse"
                                        };
                                    }
                                }
                            }


                            ///اینجا سند زده میشود
                            ///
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
                                if (currentDocument.RecordId == sellFactor.ID)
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

                                    //DocNumber = currentDocument.Number;
                                    //currentDocument.IsDeleted = true;
                                    //currentDocument.DeleterId = gCurrentUserId;
                                    //currentDocument.RemoveDateTime = dateTimeNow;


                                    //string UserFullName = currentUser.FirstName + " " + currentUser.LastName;
                                    //شماره سند تغییر نمی کند
                                    currentDocument.Number = currentDocument.Number;
                                    currentDocument.Comment = "سند فاکتور فروش به شماره " + currentDocument.Number + " فروش به "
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
                                    SellFactorAutoDocumentingUpdateService.SellFactorAutoDocumenting(_context, sellFactor.ID, currentDocument, lngDDReview, UserFullName, gCurrentUserId, dateTimeNow, LanguageId, blnAnswerBoolTCFAD);
                                    _context.SaveChanges();
                                }
                                //سند پیدا شده مربوط به فاکتور ارسالی نمیباشد،
                                //در نتیجه بایستی سندی جدید درج گردد
                                else
                                {
                                    if (sellFactor.ProductModelSellFactors != null)
                                    {
                                        if (sellFactor.ProductModelSellFactors.Count != 0)
                                        {
                                            var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();

                                            long lngDDReview = 1;
                                            string UserFullName1 = sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName;

                                            Guid DocumentTypeId = AllBaseInfo
                                                .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").Select(x => x.ID).FirstOrDefault();
                                            Guid SFId = Guid.NewGuid();

                                            bool blnCheck1 = true;
                                            long number = 0;

                                            if (DocNumber != 0)
                                            {
                                                number = DocNumber;
                                            }
                                            else
                                            {
                                                if (sellFactor.DocumentNumber != null && sellFactor.DocumentNumber != 0)
                                                {
                                                    blnCheck1 = _context.Documents.Any(x => x.Number == sellFactor.DocumentNumber);
                                                    number = sellFactor.DocumentNumber.Value;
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
                                                Comment = "سند فاکتور فروش به شماره " + sellFactor.Code + " فروش به " + UserFullName1,
                                                ID = SFId,
                                                factorType = FactorType.SellFactor,
                                                RecordId = sellFactor.ID,
                                                CreatorId = gCurrentUserId,
                                                Date = dateTimeNow,
                                                Type = DocumentTypeId,
                                                IsTemp = false,
                                                Number = number,
                                                FactorCode = sellFactor.Code,
                                                InsertDateTime = dateTimeNow
                                            };
                                            _context.Documents.Add(document);

                                            SellFactorAutoDocumentingUpdateService.SellFactorAutoDocumenting(_context, sellFactor.ID, currentDocument, lngDDReview, UserFullName1, gCurrentUserId, dateTimeNow, LanguageId, blnAnswerBoolTCFAD);

                                            //SellFactorAutoDocumentingService.SellFactorAutoDocumenting(_context, sellFactor.ID, DocNumber, gCurrentUserId, dateTimeNow,LanguageId);
                                            _context.SaveChanges();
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

                                        var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();

                                        long lngDDReview = 1;
                                        string UserFullName1 = sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName;

                                        Guid DocumentTypeId = AllBaseInfo
                                            .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").Select(x => x.ID).FirstOrDefault();
                                        Guid SFId = Guid.NewGuid();

                                        bool blnCheck1 = true;
                                        long number = 0;

                                        if (DocNumber != 0)
                                        {
                                            number = DocNumber;
                                        }
                                        else
                                        {
                                            if (sellFactor.DocumentNumber != null && sellFactor.DocumentNumber != 0)
                                            {
                                                blnCheck1 = _context.Documents.Any(x => x.Number == sellFactor.DocumentNumber);
                                                number = sellFactor.DocumentNumber.Value;
                                            }
                                            if (blnCheck1)
                                            {
                                                clsDocument lastDocument = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
                                                if (lastDocument != null)
                                                    number = lastDocument.Number + 1;
                                                else
                                                    number = 1;
                                            }
                                        }
                                        clsDocument document = new clsDocument
                                        {
                                            Comment = "سند فاکتور فروش به شماره " + sellFactor.Code + " فروش به " + UserFullName1,
                                            ID = SFId,
                                            factorType = FactorType.SellFactor,
                                            RecordId = sellFactor.ID,
                                            CreatorId = gCurrentUserId,
                                            Date = dateTimeNow,
                                            Type = DocumentTypeId,
                                            IsTemp = false,
                                            Number = number,
                                            FactorCode = sellFactor.Code,
                                            InsertDateTime = dateTimeNow
                                        };
                                        _context.Documents.Add(document);

                                        SellFactorAutoDocumentingUpdateService.SellFactorAutoDocumenting(_context, sellFactor.ID, currentDocument, lngDDReview, UserFullName1, gCurrentUserId, dateTimeNow, LanguageId, blnAnswerBoolTCFAD);

                                        //SellFactorAutoDocumentingService.SellFactorAutoDocumenting(_context, sellFactor.ID, DocNumber, gCurrentUserId, dateTimeNow,LanguageId);
                                        _context.SaveChanges();
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (var item in lstWorkFollowLevels)
                        {
                            if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
                            {
                                if (currentWorkFollowEventState.WorkFollowLevelNum - 1 < 0)
                                {
                                    //فاکتور تایید نمیشود
                                    clsSellFactor? sellFactor = _context.SellFactors.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
                                    sellFactor.Confirm = false;
                                    ///یک پیغام مبنی بر عدم تایید حواله به کاربر سازنده ارسال میگردد
                                }
                                if (currentWorkFollowEventState.WorkFollowLevelNum - 1 >= 0)
                                {
                                    //clsWorkFollowEvent workFollowEvent = new clsWorkFollowEvent
                                    //{
                                    //    WorkFollowId = reqFrm.workFollowId,
                                    //    RecordId = reqFrm.recordId,
                                    //};
                                    //_context.WorkFollowEvents.Add(workFollowEvent);

                                    clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                                    {
                                        Title = "New SellFactor",
                                        Description = " reject by " + UserFullName + ", because " + reqFrm.description,
                                        Confirm = null,
                                        WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
                                        WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum - 1,
                                        UserConfirmRejectId = null,
                                        CreatorId = gCurrentUserId,
                                        InsertDateTime = dateTimeNow
                                    };
                                    _context.WorkFollowEventStates.Add(workFollowEventState);
                                    break;
                                }
                            }
                        }
                    }
                    break;
                }

            case "returnback-sellfactor":
                {
                    List<clsWorkFollowLevel> lstWorkFollowLevels = _context.WorkFollowLevels.Where(x => x.WorkFollowId == WFESCR.WorkFlowId).OrderBy(x => x.Order).ToList();
                    clsWorkFollowEventState? currentWorkFollowEventState = _context.WorkFollowEventStates.Where(x => x.ID == reqFrm.workFlowEventStateId).FirstOrDefault();
                    currentWorkFollowEventState.Confirm = reqFrm.confirm;
                    currentWorkFollowEventState.UpdateDateTime = dateTimeNow;
                    currentWorkFollowEventState.UserConfirmRejectId = gCurrentUserId;
                    bool blnCheck = false;

                    if (reqFrm.confirm)
                    {
                        foreach (var item in lstWorkFollowLevels)
                        {
                            if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
                            {
                                if (currentWorkFollowEventState.WorkFollowLevelNum + 1 <= lstWorkFollowLevels.Count - 1)
                                {
                                    clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                                    {
                                        Title = "New SellFactorReturn",
                                        Description = "confirm from " + currentUser.FirstName + " " + currentUser.LastName + " , "//کاربر جاری اینجا درج گردد
                                                      + reqFrm.description,
                                        Confirm = null,
                                        WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
                                        WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum + 1,
                                        UserConfirmRejectId = null,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId,
                                    };
                                    _context.WorkFollowEventStates.Add(workFollowEventState);
                                    break;
                                }
                                else
                                {
                                    blnCheck = true;
                                    break;
                                }
                            }
                        }
                        if (blnCheck)
                        {
                            ///یک پیغام مبنی بر تایید برگشت از فروش به کاربر سازنده ارسال میگردد

                            ///برگشت از فروش تایید میشود
                            clsSellFactorReturn? sellFactorReturn = _context.SellFactorReturns.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
                            sellFactorReturn.Confirm = true;

                            ///سند زده میشود
                            SellFactorReturnAutoDocumentingService2.SellFactorAutoDocumenting(_context, sellFactorReturn.ID, gCurrentUserId, dateTimeNow);
                        }
                    }
                    else
                    {
                        foreach (var item in lstWorkFollowLevels)
                        {
                            if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
                            {
                                if (currentWorkFollowEventState.WorkFollowLevelNum - 1 < 0)
                                {
                                    //فاکتور تایید نمیشود
                                    clsSellFactorReturn? sellFactorReturn = _context.SellFactorReturns.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
                                    sellFactorReturn.Confirm = false;
                                    ///یک پیغام مبنی بر عدم تایید حواله به کاربر سازنده ارسال میگردد
                                }
                                if (currentWorkFollowEventState.WorkFollowLevelNum - 1 >= 0)
                                {
                                    clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                                    {
                                        Title = "New SellFactorReturn",
                                        Description = " reject by " + UserFullName + ", because " + reqFrm.description,
                                        Confirm = null,
                                        WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
                                        WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum - 1,
                                        UserConfirmRejectId = null,
                                        CreatorId = gCurrentUserId,
                                        InsertDateTime = dateTimeNow
                                    };
                                    _context.WorkFollowEventStates.Add(workFollowEventState);
                                    break;
                                }
                            }
                        }
                    }
                    break;
                }

            case "returnback-storehousereceipt":
                {
                    List<clsWorkFollowLevel> lstWorkFollowLevels = _context.WorkFollowLevels.Where(x => x.WorkFollowId == WFESCR.WorkFlowId).OrderBy(x => x.Order).ToList();
                    clsWorkFollowEventState? currentWorkFollowEventState = _context.WorkFollowEventStates.Where(x => x.ID == reqFrm.workFlowEventStateId).FirstOrDefault();
                    currentWorkFollowEventState.Confirm = reqFrm.confirm;
                    currentWorkFollowEventState.UpdateDateTime = dateTimeNow;
                    currentWorkFollowEventState.UserConfirmRejectId = gCurrentUserId;
                    bool blnCheck = false;

                    if (reqFrm.confirm)
                    {
                        foreach (var item in lstWorkFollowLevels)
                        {
                            if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
                            {
                                if (currentWorkFollowEventState.WorkFollowLevelNum + 1 <= lstWorkFollowLevels.Count - 1)
                                {
                                    clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                                    {
                                        Title = "New StoreHouseReceiptReturn",
                                        Description = "confirm from " + currentUser.FirstName + " " + currentUser.LastName + " , "//کاربر جاری اینجا درج گردد
                                                      + reqFrm.description,
                                        Confirm = null,
                                        WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
                                        WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum + 1,
                                        UserConfirmRejectId = null,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId,
                                    };
                                    _context.WorkFollowEventStates.Add(workFollowEventState);
                                    break;
                                }
                                else
                                {
                                    blnCheck = true;
                                    break;
                                }
                            }
                        }
                        if (blnCheck)
                        {
                            ///یک پیغام مبنی بر تایید برگشت از خرید به کاربر سازنده ارسال میگردد

                            ///برگشت از خرید تایید میشود
                            clsStoreHouseReceiptReturn StoreHouseReceiptReturn = _context.StoreHouseReceiptReturns.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
                            StoreHouseReceiptReturn.Confirm = true;

                            ///سند زده میشود
                            StorehouseReceiptReturnAutoDocumentingService2.StorehouseReceiptReturnAutoDocumenting(_context, _mapper, StoreHouseReceiptReturn.ID, gCurrentUserId, dateTimeNow);
                        }
                    }
                    else
                    {
                        foreach (var item in lstWorkFollowLevels)
                        {
                            if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
                            {
                                if (currentWorkFollowEventState.WorkFollowLevelNum - 1 < 0)
                                {
                                    //فاکتور تایید نمیشود
                                    clsStoreHouseReceiptReturn? StoreHouseReceiptReturn = _context.StoreHouseReceiptReturns.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
                                    StoreHouseReceiptReturn.Confirm = false;
                                    ///یک پیغام مبنی بر عدم تایید حواله به کاربر سازنده ارسال میگردد
                                }
                                if (currentWorkFollowEventState.WorkFollowLevelNum - 1 >= 0)
                                {
                                    clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                                    {
                                        Title = "New StoreHouseReceiptReturn",
                                        Description = " reject by " + UserFullName + ", because " + reqFrm.description,
                                        Confirm = null,
                                        WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
                                        WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum - 1,
                                        UserConfirmRejectId = null,
                                        CreatorId = gCurrentUserId,
                                        InsertDateTime = dateTimeNow
                                    };
                                    _context.WorkFollowEventStates.Add(workFollowEventState);
                                    break;
                                }
                            }
                        }
                    }
                    break;
                }

            case "sellfactorstore":
                {
                    List<clsWorkFollowLevel> lstWorkFollowLevels = _context.WorkFollowLevels.Where(x => x.WorkFollowId == WFESCR.WorkFlowId).OrderBy(x => x.Order).ToList();
                    clsWorkFollowEventState? currentWorkFollowEventState = _context.WorkFollowEventStates.Where(x => x.ID == reqFrm.workFlowEventStateId).FirstOrDefault();
                    currentWorkFollowEventState.Confirm = reqFrm.confirm;
                    currentWorkFollowEventState.UpdateDateTime = dateTimeNow;
                    currentWorkFollowEventState.UserConfirmRejectId = gCurrentUserId;
                    bool blnCheck = false;

                    if (reqFrm.confirm)
                    {
                        foreach (var item in lstWorkFollowLevels)
                        {
                            if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
                            {
                                if (currentWorkFollowEventState.WorkFollowLevelNum + 1 <= lstWorkFollowLevels.Count - 1)
                                {
                                    clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                                    {
                                        Title = "New SellFactorStore",
                                        Description = "confirm from " + currentUser.FirstName + " " + currentUser.LastName + " , "//کاربر جاری اینجا درج گردد
                                                      + reqFrm.description,
                                        Confirm = null,
                                        WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
                                        WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum + 1,
                                        UserConfirmRejectId = null,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId,
                                    };
                                    _context.WorkFollowEventStates.Add(workFollowEventState);
                                    break;
                                }
                                else
                                {
                                    blnCheck = true;
                                    break;
                                }
                            }
                        }
                        if (blnCheck)
                        {
                            ///یک پیغام مبنی بر تایید فاکتور فروش به کاربر سازنده ارسال میگردد

                            ///فاکتور تایید میشود
                            clsSellFactor? sellFactor = _context.SellFactors.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
                            sellFactor.Confirm = true;

                            List<clsProductModelStockSellFactor> lstPMStockSF = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == WFESCR.RecordId).ToList();
                            List<Guid> lstPMStockSFStockIds = lstPMStockSF.Select(x => x.ProductModelStockId).ToList();

                            ///چون محصول قبلا در فاکتور خرید درج و تایید شده است در نتیجه نیازی به بررسی استوک نمیباشد، چون قطعا محصول مد نظر در استوک درج شده است
                            List<clsProductModelStock> lstPMStocks = _context.ProductModelStocks.Where(x => lstPMStockSFStockIds.Contains(x.ID)).ToList();

                            foreach (var PMStock in lstPMStocks)
                            {
                                List<clsProductModelStockHistory> lstPMStockHistory = _context.ProductModelStockHistories.Where(x => x.ProductModelStockId == PMStock.ID && x.Confirm == true).ToList();
                                long lngBuy = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Buy).Sum(x => x.Count);
                                long lngSell = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Sell).Sum(x => x.Count);

                                foreach (var PMStockSF in lstPMStockSF)
                                {

                                    PMStockSF.Confirm = true;
                                    lngSell += PMStockSF.Count;
                                    clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
                                    {
                                        ProductModelStockId = PMStock.ID,
                                        Type = ProductModelStockBuySellType.Sell,
                                        Count = PMStockSF.Count,
                                        Confirm = true,
                                        SourceId = PMStockSF.ID,
                                        InsertDateTime = dateTimeNow,
                                        CreatorId = gCurrentUserId
                                    };
                                    _context.ProductModelStockHistories.Add(productModelStockHistory);
                                }


                                long AllExistCount = lngBuy - lngSell;
                                PMStock.StockCount = AllExistCount;
                                PMStock.UpdateDateTime = dateTimeNow;
                                PMStock.UpdaterId = gCurrentUserId;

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
                                    bool blnAnswerValue1 = blnAnswerValue != null ? blnAnswerValue.Value : false;
                                    if (!blnAnswerValue1)
                                    {
                                        return new ResultDto
                                        {
                                            IsSuccess = false,
                                            Message = ConstantKeys.CountGreaterThanExist //"Count of request product greater than exist in Storehouse"
                                        };
                                    }
                                }
                            }


                            ///اینجا سند زده میشود
                            ///
                            long DocNumber = 0;
                            clsDocument? currentDocument = _context.Documents.FirstOrDefault(x => x.FactorCode == sellFactor.Code);
                            //در صورتی که قبلا برای این فاکتور سند درج شده باشد

                            if (currentDocument != null)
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

                                //شماره سند تغییر نمی کند
                                currentDocument.Number = currentDocument.Number;
                                currentDocument.Comment = "سند فاکتور فروش فروشگاه به شماره " + currentDocument.Number + " فروش به "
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
                                SellFactorAutoDocumentingUpdateService.SellFactorAutoDocumenting(_context, sellFactor.ID, currentDocument, lngDDReview, UserFullName, gCurrentUserId, dateTimeNow, LanguageId, blnAnswerBoolTCFAD);
                                _context.SaveChanges();

                            }
                            else
                            {
                                if (sellFactor.ProductModelSellFactors != null)
                                {
                                    if (sellFactor.ProductModelSellFactors.Count != 0)
                                    {

                                        var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();

                                        long lngDDReview = 1;
                                        string UserFullName1 = sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName;

                                        Guid DocumentTypeId = AllBaseInfo
                                            .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").Select(x => x.ID).FirstOrDefault();
                                        Guid SFId = Guid.NewGuid();

                                        bool blnCheck1 = true;
                                        long number = 0;

                                        if (DocNumber != 0)
                                        {
                                            number = DocNumber;
                                        }
                                        else
                                        {
                                            if (sellFactor.DocumentNumber != null && sellFactor.DocumentNumber != 0)
                                            {
                                                blnCheck1 = _context.Documents.Any(x => x.Number == sellFactor.DocumentNumber);
                                                number = sellFactor.DocumentNumber.Value;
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
                                            Comment = "سند فاکتور فروش به شماره " + sellFactor.Code + " فروش به " + UserFullName1,
                                            ID = SFId,
                                            factorType = FactorType.SellFactor,
                                            RecordId = sellFactor.ID,
                                            CreatorId = gCurrentUserId,
                                            Date = dateTimeNow,
                                            Type = DocumentTypeId,
                                            IsTemp = false,
                                            Number = number,
                                            FactorCode = sellFactor.Code,
                                            InsertDateTime = dateTimeNow
                                        };
                                        _context.Documents.Add(document);

                                        SellFactorAutoDocumentingUpdateService.SellFactorAutoDocumenting(_context, sellFactor.ID, currentDocument, lngDDReview, UserFullName1, gCurrentUserId, dateTimeNow, LanguageId, blnAnswerBoolTCFAD);

                                        //SellFactorAutoDocumentingService.SellFactorAutoDocumenting(_context, sellFactor.ID, DocNumber, gCurrentUserId, dateTimeNow,LanguageId);
                                        _context.SaveChanges();
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (var item in lstWorkFollowLevels)
                        {
                            if (currentWorkFollowEventState.WorkFollowLevelNum == item.Order)
                            {
                                if (currentWorkFollowEventState.WorkFollowLevelNum - 1 < 0)
                                {
                                    //فاکتور تایید نمیشود
                                    clsSellFactor? sellFactor = _context.SellFactors.Where(x => x.ID == WFESCR.RecordId).FirstOrDefault();
                                    sellFactor.Confirm = false;
                                    ///یک پیغام مبنی بر عدم تایید حواله به کاربر سازنده ارسال میگردد
                                }
                                if (currentWorkFollowEventState.WorkFollowLevelNum - 1 >= 0)
                                {
                                    clsWorkFollowEventState workFollowEventState = new clsWorkFollowEventState
                                    {
                                        Title = "New SellFactorStore",
                                        Description = " reject by " + UserFullName + ", because " + reqFrm.description,
                                        Confirm = null,
                                        WorkFollowEventId = currentWorkFollowEventState.WorkFollowEventId,
                                        WorkFollowLevelNum = currentWorkFollowEventState.WorkFollowLevelNum - 1,
                                        UserConfirmRejectId = null,
                                        CreatorId = gCurrentUserId,
                                        InsertDateTime = dateTimeNow
                                    };
                                    _context.WorkFollowEventStates.Add(workFollowEventState);
                                    break;
                                }
                            }
                        }
                    }
                    break;
                }
            default:
                break;
        }
        _context.SaveChanges();
        return new ResultDto
        {
            IsSuccess = true,
            Message = reqFrm.confirm ? "Confirm" : "Reject" + " was done correctly"
        };
    }
}
