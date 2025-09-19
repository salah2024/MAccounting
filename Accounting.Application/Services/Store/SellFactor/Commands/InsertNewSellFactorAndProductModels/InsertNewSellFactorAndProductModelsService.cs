using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;
using Accounting.Application.Services.Common.SellFactorAutoDocumentingUpdate;
using Accounting.Application.Services.Common.WorkFlowEvents;
using Accounting.Application.Services.SellFactorSection.SellFactor.Common;
using Accounting.Application.Services.Store.SellFactor.Forms;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Commands.InsertNewStoreHouseReceiptTemp;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.RouteManagement;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.Store.BascketFavorite;
using Accounting.Domain.Entities.Store.UserOrderAddress;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;

public class InsertNewSellFactorAndProductModelsService(IDataBaseContext context, IDateTimeService dateTimeService, IHttpContextAccessor httpContextAccessor) : IInsertNewSellFactorAndProductModelsService
{
    private readonly IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid? LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : null;
    private bool? blnAnswerBoolTCFAD = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    public ResultDto<ResultGetGenerateCodeForStoreInsertSellFactorDto> GetGenerateCodeForSellFactorInsert()
    {
        var getLastCode1 = _context.SellFactors.Select(item => new
        {
            code = item.Code,
            dcode = long.Parse(item.Code)
        }).ToList();
        var getLastCode = getLastCode1.OrderByDescending(c => c.dcode).FirstOrDefault();
        if (getLastCode == null)
        {
            return new ResultDto<ResultGetGenerateCodeForStoreInsertSellFactorDto>()
            {
                IsSuccess = true,
                Message = "the code was return correctly",
                Data = new ResultGetGenerateCodeForStoreInsertSellFactorDto()
                {
                    code = "000001"
                }
            };
        }
        else
        {
            int intLengthCode = getLastCode.code.Length;
            if (intLengthCode > 0)
            {
                string strZero = "";
                for (int i = 0; i < intLengthCode; i++)
                {
                    strZero += "0";
                }
                string strNewCode = long.Parse((getLastCode.dcode + 1).ToString()).ToString(strZero);
                return new ResultDto<ResultGetGenerateCodeForStoreInsertSellFactorDto>()
                {
                    IsSuccess = true,
                    Message = "the code was return correctly",
                    Data = new ResultGetGenerateCodeForStoreInsertSellFactorDto()
                    {
                        code = strNewCode
                    }
                };
            }
            else
            {
                return new ResultDto<ResultGetGenerateCodeForStoreInsertSellFactorDto>()
                {
                    IsSuccess = false,
                    Message = "The code format is messed up",//فرمت کد بهم ریخته است
                    Data = new ResultGetGenerateCodeForStoreInsertSellFactorDto()

                };
            }
        }
    }

    private string GetCityName(string CoPrCi, Guid? ProvinceCityId)
    {
        clsProvinceCity? ProvinceCity = _context.ProvinceCities.Where(x => x.ID == ProvinceCityId).FirstOrDefault();
        if (ProvinceCity != null)
        {
            if (ProvinceCity.ParentId != null)
            {
                CoPrCi += ProvinceCity.Name + ",";
                CoPrCi = GetCityName(CoPrCi, ProvinceCity.ParentId);
            }
            else
                CoPrCi += ProvinceCity.Name + ",";
        }
        return CoPrCi;
    }

    public ResultDto<ResultStoreInsertNewSellFactorAndProductModelsDto>
        InsertNewSellFactorAndProductModels(StoreInsertNewSellFactorAndProductModelsFrm request)
    {
        clsUserInfo? currentUser = _context.Users.FirstOrDefault(x => x.Id == request.UserId);

        bool HasBuyer = _context.Users.Any(x => x.Id == request.BuyerId);
        if (!HasBuyer)
        {
            return new ResultDto<ResultStoreInsertNewSellFactorAndProductModelsDto>()
            {
                IsSuccess = false,
                Message = "the Buyer can not be fount",
                Data = null
            };
        }

        Guid? gCurrencyTypeId = null;
        var QuestionSetting = _context.QuestionSettings
            .Where(x => x.Abbreviation.ToUpper() == "CCCS") //"Choose the current currency of the system")
            .Select(QS => new QuestionSettingCurrentCurrencyForInsertStoreHouseReceiptDto
            {
                CurrencyTypeId = QS.Settings.FirstOrDefault().AnswerInBaseInfoId,
            }).FirstOrDefault();
        if (QuestionSetting.CurrencyTypeId != null)
        {
            gCurrencyTypeId = QuestionSetting.CurrencyTypeId;
        }

        ResultDto<ResultGetGenerateCodeForStoreInsertSellFactorDto> resultDto = GetGenerateCodeForSellFactorInsert();

        string strCode = "";
        if (resultDto.IsSuccess == false)
        {
            return new ResultDto<ResultStoreInsertNewSellFactorAndProductModelsDto>()
            {
                IsSuccess = false,
                Message = resultDto.Message,
                Data = null
            };
        }
        else
            strCode = resultDto.Data.code;

        ResultGetAllOffTypeForStoreOrderDto? resultOffType = _context.BaseInfos.Include(b => b.BaseInfoType)
            .Where(i => i.BaseInfoType.Name.ToLower() == "valuetype" && i.Name == "%").Select(item =>
                new ResultGetAllOffTypeForStoreOrderDto()
                {
                    OffOnSellFactorTypeId = item.ID,
                    Name = item.Name,
                }).FirstOrDefault();

        ResultGetAllSellFactorPayingTypeForStoreOrderDto? SellFactorPayingType = _context.BaseInfos.Include(b => b.BaseInfoType)
            .Where(i => i.BaseInfoType.Name.ToLower() == "sellfactorpayingtype" && i.Name == "online").Select(item =>
                new ResultGetAllSellFactorPayingTypeForStoreOrderDto()
                {
                    SellFactorPayingTypeId = item.ID,
                    Name = item.Name,
                }).FirstOrDefault();

        ResultGetAllSellFactorTypeForStoreOrderDto? SellFactorType = _context.BaseInfos.Include(b => b.BaseInfoType)
            .Where(i => i.BaseInfoType.Name.ToLower() == "sellfactortype" && i.Name == "normal").Select(item =>
                new ResultGetAllSellFactorTypeForStoreOrderDto()
                {
                    SellFactorTypeId = item.ID,
                    Name = item.Name,
                }).FirstOrDefault();

        Guid sellFactorId = Guid.NewGuid();
        clsBaseInfo? SourceRequest = _context.BaseInfos.Where(x => x.Name.ToLower() == "storewebsite").FirstOrDefault();
        clsSellFactor sellFactor = new clsSellFactor()
        {
            ID = sellFactorId,
            BuyerId = request.BuyerId,
            Code = strCode,
            RecieptDate = _now,
            OffOnSellFactor = 0,
            OffOnSellFactorTypeId = resultOffType.OffOnSellFactorTypeId,
            SellFactorPayingTypeId = SellFactorPayingType.SellFactorPayingTypeId,
            DocumentNumber = 0,
            SellFactorTypeId = SellFactorType.SellFactorTypeId,
            SourceRequestId = SourceRequest.ID,
            Confirm = false
        };
        _context.SellFactors.Add(sellFactor);

        bool blnCheckNotExistProductModel = false;
        string strCheckNotExistProductModelMessage = "";
        foreach (var item in request.lstPMFSSOrder)
        {
            var count = item.Count;//ConvertRequestCountToCount(getAllProductUnitId, item.LstCount);

            List<ProductModelStockForStoreSaveOrderDto> CurrentProductModel =
                _context.ProductModelStocks.Include(x => x.ProductModel).Include(x => x.ProductModelStockStoreSellPriceHistories).Include(x => x.ProductModelStockPropertySubProperties)
                    .Where(x => x.ID == item.ProductModelStockId)
                    .Select(PMS => new ProductModelStockForStoreSaveOrderDto
                    {
                        ProductDate = PMS.ProductDate,
                        ExpireDate = PMS.ExpireDate,
                        ProductModelName = PMS.ProductModel.Name,
                        ProductModelId = PMS.ProductModelId,
                        StorehouseId = PMS.StorehouseId,
                        StockCount = PMS.StockCount,
                        StoreSellPrice = PMS.ProductModelStockStoreSellPriceHistories.FirstOrDefault() != null ? PMS.ProductModelStockStoreSellPriceHistories.FirstOrDefault().StoreSellPrice : 0,
                        lstPMSPSIds = PMS.ProductModelStockPropertySubProperties != null ? PMS.ProductModelStockPropertySubProperties.OrderBy(x => x.InsertDateTime).Select(x => x.PropertySubPropertyId).ToList() : new List<Guid>()
                    }).ToList();


            if (CurrentProductModel.Count != 0)
            {
                if (CurrentProductModel.FirstOrDefault().StockCount > count)
                {
                    ResultOffAndOffTypeProductModelForInsertDto ResultOffAndOffTypeProductModel =
                        GetOffAndOffTypeProductModel(CurrentProductModel.FirstOrDefault().ProductModelId, count);
                    Guid productModelSellFactorId = Guid.NewGuid();
                    clsProductModelStockSellFactor productModelSellFactor = new clsProductModelStockSellFactor
                    {
                        ID = productModelSellFactorId,
                        SellFactorId = sellFactorId,
                        //StorehouseId = CurrentProductModel.FirstOrDefault().StorehouseId,
                        ProductModelStockId = item.ProductModelStockId,
                        //CurrentProductModel.FirstOrDefault().ProductModelId,
                        Off = ResultOffAndOffTypeProductModel.OffValue,
                        OffTypeId = ResultOffAndOffTypeProductModel.OffValue != 0 ? ResultOffAndOffTypeProductModel.OffTypeId : resultOffType.OffOnSellFactorTypeId,
                        SellPrice = CurrentProductModel.FirstOrDefault().StoreSellPrice,
                        VisitorPoorsant = 0,
                        VisitorPoorsantTypeId = resultOffType.OffOnSellFactorTypeId,
                        Count = count,
                        //ProductionDate = CurrentProductModel.FirstOrDefault().ProductDate,
                        //ExpireDate = CurrentProductModel.FirstOrDefault().ExpireDate,
                    };
                    _context.ProductModelStockSellFactors.Add(productModelSellFactor);
                }
                else
                {
                    blnCheckNotExistProductModel = true;
                    strCheckNotExistProductModelMessage = CurrentProductModel.FirstOrDefault().ProductModelName + " , ";
                }
            }
        }
        UserAddressForInsertUserOrderDto? Address = new UserAddressForInsertUserOrderDto();
        if (request.AddressType.ToLower() == "self")
            Address = _context.UserAddresses.Where(x => x.ID == request.AddressId).Select(item => new UserAddressForInsertUserOrderDto
            {
                PrCi = item.ProvinceCityId,
                AreaId = item.AreaId,
                RouteId = item.RouteId,
                Area = item.Area.Name,
                Route = item.Route.Name,
                Address = item.Address,
                PostalCode = item.PostalCode,
                TelePhone = item.PhoneNumber
            }).FirstOrDefault();
        else
            Address = _context.CustomerPlaceInfo.Where(x => x.ID == request.AddressId).Select(item => new UserAddressForInsertUserOrderDto
            {
                PrCi = item.Route.Area.ProvinceCityId,
                AreaId = item.Route.AreaId,
                RouteId = item.RouteId,
                Area = item.Route.Area.Name,
                Route = item.Route.Name,
                Address = item.Address,
                PostalCode = item.PostalCode,
                TelePhone = item.Phone
            }).FirstOrDefault();

        string str = GetCityName("", Address.PrCi);
        string[] strSplit = str.Split(',');
        string newStr = "";
        if (strSplit.Length != 2)
        {
            for (int i = strSplit.Length - 1; i >= 0; i--)
            {
                newStr += strSplit[i] + ",";
            }
        }
        Address.PrCiName = newStr + Address.Route != null ? " - " + Address.Route : "" + Address.Area != null ? " - " + Address.Area : "" + Address.Address;

        clsUserOrderAddress userOrderAddress = new clsUserOrderAddress
        {
            SellFactorId = sellFactorId,
            Address = Address.PrCiName,
            PhoneNumber = Address.TelePhone,
            PostalCode = Address.PostalCode,
        };
        _context.UserOrderAddresss.Add(userOrderAddress);

        if (blnCheckNotExistProductModel)
        {
            return new ResultDto<ResultStoreInsertNewSellFactorAndProductModelsDto>()
            {
                IsSuccess = false,
                Message = "sorry below products is not exist " + strCheckNotExistProductModelMessage,
                Data = null
            };
        }
        else
        {
            var UserBascketFavoriteStore = new clsUserBascketFavoriteStore
            {
                ID = request.BasketFavoriteId,
                Confirm = true
            };

            _context.UserBascketFavoriteStores.Attach(UserBascketFavoriteStore);
            _context.Entry(UserBascketFavoriteStore).Property("Confirm").IsModified = true;


            var qryWorkFlows = _context.WorkFollows.Where(x => x.WorkFollowType.Name.ToLower() == "sellfactorstore").Select(item => new
            {
                WFAD = item.WorkFollowActiveDeActiveDates.Where(x => x.Status == true).ToList()
            }).AsQueryable();
            var lstWorkFlows = qryWorkFlows.ToList();
            bool blnHasActiveWorkFlowForSHR = false;
            foreach (var item in lstWorkFlows)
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
            ///گردش کار برای فاکتور فروش تعریف نشده است
            if (!blnHasActiveWorkFlowForSHR)
            {
                ///فاکتور تایید میشود
                sellFactor.Confirm = true;
                _context.SaveChanges();

                List<clsProductModelStockSellFactor> lstPMStockSF = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == sellFactorId).ToList();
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
                            InsertDateTime = _now,
                            CreatorId = request.UserId
                        };
                        _context.ProductModelStockHistories.Add(productModelStockHistory);
                    }


                    long AllExistCount = lngBuy - lngSell;
                    PMStock.StockCount = AllExistCount;
                    PMStock.UpdateDateTime = _now;
                    PMStock.UpdaterId = request.UserId;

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
                            return new ResultDto<ResultStoreInsertNewSellFactorAndProductModelsDto>()
                            {
                                IsSuccess = true,
                                Message = ConstantKeys.CountGreaterThanExist,
                                Data = new ResultStoreInsertNewSellFactorAndProductModelsDto()
                                {
                                    SellFactorId = sellFactorId
                                }
                            };
                        }
                    }
                }

                decimal? AllFinalPrice = 0;
                long AllCount = 0;
                string OffOnSellFactorTypeName = _context.BaseInfos.Include(x => x.BaseInfoType).Single(x => x.BaseInfoType.Name.ToLower() == "currencyorpercenttype" && x.Name == "%").Name;

                #region IsDoneCurrencyRound

                Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
                clsBaseInfo BaseInfo1 =
                    _context.BaseInfos.Include(x => x.BaseInfoTranslates).Single(x => x.ID == CurrentCurrencyId);
                string CurrentCurrencyName = BaseInfo1.Name;

                //در صورنی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
                bool blnIsDoneCurrencyRound = false;
                if (CurrentCurrencyName.ToLower() == "rial")
                {
                    blnIsDoneCurrencyRound = true;
                }

                string currentCurrencyName = sellFactor.SellFactorOtherCurrencies.FirstOrDefault() != null ?
                   sellFactor.SellFactorOtherCurrencies.First().CurrencyType.Name : "";

                if (currentCurrencyName.ToLower() != "rial")
                {
                    blnIsDoneCurrencyRound = false;
                }
                else if (currentCurrencyName.ToLower() == "rial")
                {
                    blnIsDoneCurrencyRound = true;
                }

                #endregion


                AllFinalPrice = SellFactorOperations.GetFinalPrice(_context, sellFactor.ID, 0, OffOnSellFactorTypeName, 0, OffOnSellFactorTypeName, blnAnswerBoolTCFAD, blnIsDoneCurrencyRound).FinalPriceWithOff;
                AllCount = SellFactorOperations.GetAllCount(_context, sellFactor.ID);

                sellFactor.AllPrice = AllFinalPrice;
                sellFactor.AllCount = AllCount;

                ///سند زدن
                _context.SaveChanges();

                //long DocNumber = 0;
                //clsDocument currentDocument = _context.Documents.FirstOrDefault(x => x.FactorCode == sellFactor.Code);
                ////در صورتی که قبلا برای این فاکتور سند درج شده باشد

                //if (currentDocument != null)
                //{
                //    clsDocumentHistory documentHistory = new clsDocumentHistory
                //    {
                //        DocumentId = currentDocument.ID,
                //        Date = currentDocument.Date,
                //        Comment = currentDocument.Comment,
                //        Type = currentDocument.Type,
                //        factorType = currentDocument.factorType,
                //        RecordId = currentDocument.RecordId,
                //        IsDeleted = false,
                //        CreatorId = request.UserId,
                //        InsertDateTime = _now,
                //        review = currentDocument.review
                //    };
                //    _context.DocumentHistories.Add(documentHistory);


                //    string UserFullName = currentUser.FirstName + " " + currentUser.LastName;
                //    //شماره سند تغییر نمی کند
                //    currentDocument.Number = currentDocument.Number;
                //    currentDocument.Comment = "سند فاکتور فروش به شماره " + currentDocument.Number + " فروش به "
                //        + UserFullName;
                //    currentDocument.UpdateDateTime = _now;
                //    currentDocument.UpdaterId = request.UserId;
                //    currentDocument.IsUpdate = true;
                //    //تاریخ سند جدید درج میگردد
                //    currentDocument.Date = _now;
                //    currentDocument.factorType = currentDocument.factorType;
                //    currentDocument.Type = currentDocument.Type;
                //    currentDocument.RecordId = currentDocument.RecordId;
                //    currentDocument.IsTemp = currentDocument.IsTemp;
                //    currentDocument.review += 1;

                //    DocNumber = currentDocument.Number;

                //    List<clsDocumentDetails> lstDocumentDetails = _context.DocumentDetailses.Where(x => x.DocumentId == currentDocument.ID).ToList();
                //    long lngDDReview = 1;
                //    if (lstDocumentDetails.Count != 0)
                //    {
                //        lngDDReview = lstDocumentDetails.First().Review + 1;
                //        foreach (var item in lstDocumentDetails)
                //        {
                //            clsDocumentHistoryDocumentDetailsReview documentHistoryDocumentDetailsReview = new clsDocumentHistoryDocumentDetailsReview
                //            {
                //                DocumentDetailsId = item.ID,
                //                DocumentHistoryId = documentHistory.ID,
                //                DocumentDetailsReviewNumber = item.Review,
                //                InsertDateTime = _now,
                //                CreatorId = request.UserId,
                //            };
                //            _context.clsDocumentHistoryDocumentDetailsReviewes.Add(documentHistoryDocumentDetailsReview);

                //            item.IsDeleted = true;
                //            item.DeleterId = request.UserId;
                //            item.RemoveDateTime = _now;
                //        }
                //    }
                //    SellFactorAutoDocumentingUpdateService.SellFactorAutoDocumenting(_context, sellFactor.ID, currentDocument, lngDDReview, UserFullName, request.UserId, _now);
                //    _context.SaveChanges();

                //}
                //else
                //{
                if (sellFactor.ProductModelSellFactors != null)
                {
                    if (sellFactor.ProductModelSellFactors.Count != 0)
                    {
                        var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
                        Guid DocumentTypeId = AllBaseInfo
                            .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").Select(x => x.ID).FirstOrDefault();

                        long number = 0;
                        clsDocument? lastDocument = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
                        if (lastDocument != null)
                            number = lastDocument.Number + 1;
                        else
                            number = 1;

                        string UserFullName = currentUser.FirstName + " " + currentUser.LastName;
                        long lngDDReview = 1;
                        clsDocument currentDocument = new clsDocument
                        {
                            Comment = "سند فاکتور فروش به شماره " + sellFactor.Code + " فروش به "
                                + (sellFactor.UserBuyer != null ? sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName : ""),
                            factorType = FactorType.SellFactor,
                            RecordId = sellFactor.ID,
                            CreatorId = currentUser.Id,
                            Date = _now,
                            Type = DocumentTypeId,
                            IsTemp = false,
                            Number = number,
                            FactorCode = sellFactor.Code,
                            InsertDateTime = _now
                        };
                        _context.Documents.Add(currentDocument);
                        clsBaseInfo? BaseInfoPayingTypeOnline = _context.BaseInfos.Include(x => x.BaseInfoType).FirstOrDefault(x => x.BaseInfoType.Name.ToLower() == "sellfactorpayingtype" && x.Name.ToLower() == "online");

                        Guid PayingTypeOnlineId = BaseInfoPayingTypeOnline != null ? BaseInfoPayingTypeOnline.ID : new Guid();
                        sellFactor.SellFactorPayingTypeId = PayingTypeOnlineId;
                        //StorehouseReceiptAutoDocumentingServiceWithObjectService.StorehouseReceiptAutoDocumentingWithObject(_context, result, gCurrentUserId);
                        //SellFactorAutoDocumentingService.SellFactorAutoDocumenting(_context, sellFactor.ID, DocNumber, request.UserId, _now);
                        SellFactorAutoDocumentingUpdateService.SellFactorAutoDocumenting(_context, sellFactor.ID, currentDocument, lngDDReview, UserFullName, request.UserId, _now, LanguageId.Value, blnAnswerBoolTCFAD);
                        //_context.SaveChanges();
                    }
                }
                //}
            }
            else
            {
                //جهت بررسی اینکه یکبار رویداد برای هر فاکتور درج گردد
                bool HasEventInserted = _context.WorkFollowEvents.Any(x => x.RecordId == sellFactorId);
                if (!HasEventInserted)
                {
                    WorkFlowEventInsertService workFlowEventInsert = new WorkFlowEventInsertService();
                    workFlowEventInsert.InsertWorkFlowEvent(_context, "sellfactorstore", sellFactorId, currentUser);
                }
                //_context.SaveChanges();
            }


            _context.SaveChanges();

            return new ResultDto<ResultStoreInsertNewSellFactorAndProductModelsDto>()
            {
                IsSuccess = true,
                Message = ConstantKeys.InsertDoneSuccessfully, //"insert was done correctly",
                Data = new ResultStoreInsertNewSellFactorAndProductModelsDto()
                {
                    SellFactorId = sellFactorId
                }
            };
        }
    }

    private ResultOffAndOffTypeProductModelForInsertDto GetOffAndOffTypeProductModel(Guid productModelId, long lngCount)
    {
        ProductModelOffForStoreInsertNewSellFactorDto? PMO = _context.ProductModelOffInDates.Where(x => x.ProductModelId == productModelId && (x.FromDate <= DateTime.Now && x.ToDate > DateTime.Now)
                && (x.UseFor.Name.ToLower() == "store" || x.UseFor.Name.ToLower() == "allsystem"))
            .Include(x => x.ProductModelOffInDateDetailsOffs).Select(PMOD => new ProductModelOffForStoreInsertNewSellFactorDto
            {
                UnitName = PMOD.Unit.Name,
                lstOffs = PMOD.ProductModelOffInDateDetailsOffs.Select(PMOffs => new PMOffDetailsForStoreInsertNewSellFactorDto
                {
                    Value = PMOffs.Value,
                    OffValue = PMOffs.OffValue,
                    OffTypeId = PMOffs.OffTypeId
                }).OrderBy(x => x.Value).ToList(),
            }).FirstOrDefault();

        List<long> lstUnitCount = new List<long>();
        var lstPMUs = _context.ProductModelUnits.Where(x => x.ProductModelId == productModelId && x.IsActive == true).ToList();
        if (lstPMUs.Count > 1)
        {
            for (int j = lstPMUs.Count - 1; j >= 0; j--)
            {
                long UnitCount = 1;
                for (int i = j; i >= 1; i--)
                {
                    UnitCount *= lstPMUs[i].Count == 0 ? 1 : lstPMUs[i].Count;
                }
                lstUnitCount.Add(UnitCount);
            }
        }

        decimal CountInOff = 0;
        decimal CurrentOff = 0;
        Guid? gTypeOffId = null;
        if (PMO != null)
        {
            if (PMO.lstOffs != null)
            {
                var lstPMUOffs = PMO.lstOffs;
                List<string> lstOffs = new List<string>();
                var LastLevelUnitCount = lstUnitCount.FirstOrDefault();
                int counter = 0;
                do
                {
                    gTypeOffId = lstPMUOffs[counter].OffTypeId;
                    CurrentOff = lstPMUOffs[counter].OffValue;
                    CountInOff = lstPMUOffs[counter++].OffValue * LastLevelUnitCount;
                } while ((CountInOff < lngCount) && (counter < lstPMUOffs.Count));
            }
        }
        return new ResultOffAndOffTypeProductModelForInsertDto
        {
            OffTypeId = gTypeOffId,
            OffValue = CurrentOff,
        };
    }

    private bool CheckList(List<Guid> lstFirst, List<Guid> lstSecond)
    {
        if (lstFirst.Count != lstSecond.Count) return false;
        List<bool> lstBln = new List<bool>();
        foreach (var item in lstFirst)
        {
            bool blnCheck = false;
            foreach (var item1 in lstSecond)
            {
                if (item == item1)
                {
                    blnCheck = true;
                    break;
                }
            }
            lstBln.Add(blnCheck);
        }
        foreach (var item in lstBln)
        {
            if (!item) return false;
        }
        return true;
    }
}