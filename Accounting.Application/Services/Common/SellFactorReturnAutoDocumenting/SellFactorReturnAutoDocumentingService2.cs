using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.Common.SellFactorReturnAutoDocumenting;

public class SellFactorReturnAutoDocumentingService2
{
    public static void SellFactorAutoDocumenting(IDataBaseContext _context, Guid SellFactorReturnId, Guid gCurrentId, DateTime dateTimeNow)
    {
        List<clsAccountingHead> lstAccountingHead = _context.AccountingHeads.ToList();

        var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
        var AllQuestionSetting = _context.QuestionSettings.ToList();
        clsSetting Setting = _context.Settings.Include(x => x.QuestionSetting).FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CPPM");
        Guid? CPPMId = new Guid();
        if (Setting != null)
        {
            CPPMId = Setting.AnswerInBaseInfoId;
        }

        Guid DocumentTypeId = AllBaseInfo
            .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").Select(x => x.ID).FirstOrDefault();
        Guid SellFactorId = new Guid();
        clsSellFactorReturn SellFactorReturn = _context.SellFactorReturns.FirstOrDefault(x => x.ID == SellFactorReturnId);
        if (SellFactorReturn != null)
        {
            SellFactorId = SellFactorReturn.SellFactorId;

            var qry = _context.SellFactors.Include(x => x.ProductModelSellFactors).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
                    .Include(x => x.UserBuyer)
                .Where(x => x.ID == SellFactorId)
                .Select(x => new SellFactorForSFReturnClass
                {
                    ID = x.ID,
                    Code = x.Code,
                    UserBuyerId = x.BuyerId,
                    UserBuyer = x.UserBuyer,
                    OffOnSellFactor = x.OffOnSellFactor,
                    OffOnSellFactorTypeId = x.OffOnSellFactorTypeId,
                    OffOnSellFactorType = x.OffOnSellFactorType,
                    OffOnSellFactorTypeName = x.OffOnSellFactorType.Name,
                    IsCarryPriceByOur = x.IsCarryPriceByOur,
                    carryPriceType = x.carryPriceType,
                    CarryPrice = x.CarryPrice,
                    SellFactorType = x.SellFactorType,
                    SellFactorPayingTypeId = x.SellFactorPayingTypeId,
                    SellFactorPayingType = x.SellFactorPayingType,
                    DocumentNumber = x.DocumentNumber,
                    NumOfDoc = x.NumOfDoc,
                    VisitorId = x.VisitorId,
                    ProductModelSellFactors = x.ProductModelSellFactors,
                    AccountingHeadSellFactors = x.AccountingHeadSellFactors.ToList(),
                    SellFactorPayingTypeMixeds = x.SellFactorPayingTypeMixeds.Select(PT => new clsSellFactorPayingTypeMixed
                    {
                        PayingType = PT.PayingType,
                        ValuePrice = PT.ValuePrice,
                        NumOfDoc = PT.NumOfDoc,
                        AccountingHeadSellFactorPayingTypeMixeds = PT.AccountingHeadSellFactorPayingTypeMixeds.ToList(),
                        SellFactorPayingTypeMixedChequePapers = PT.SellFactorPayingTypeMixedChequePapers.ToList()
                    }).ToList(),
                    SellFactorOtherCurrencies = x.SellFactorOtherCurrencies.ToList(),
                    SellFactorChequePapers = x.SellFactorChequePapers.ToList()
                }).AsQueryable();

            SellFactorForSFReturnClass sellFactorForSFReturn = qry.FirstOrDefault();
            string UserBuyerFullName = sellFactorForSFReturn.UserBuyer != null ? sellFactorForSFReturn.UserBuyer.FirstName + " " + sellFactorForSFReturn.UserBuyer.LastName : "";
            Guid? VisitorId = sellFactorForSFReturn.VisitorId;

            #region NewFactor
            var qrySFReturn = _context.SellFactorReturns.Include(x => x.productModelStockSellFactorReturns).ThenInclude(x => x.ProductModelStockSellFactor).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
            .Where(x => x.ID == SellFactorReturnId)
            .Select(x => new SellFactorReturnClass
            {
                ID = x.ID,
                Code = x.sellFactor.Code,
                UserBuyerId = x.sellFactor.BuyerId,
                UserBuyer = x.sellFactor.UserBuyer,
                OffOnSellFactor = x.sellFactor.OffOnSellFactor,
                OffOnSellFactorTypeId = x.sellFactor.OffOnSellFactorTypeId,
                OffOnSellFactorType = x.sellFactor.OffOnSellFactorType,
                OffOnSellFactorTypeName = x.sellFactor.OffOnSellFactorType.Name,
                IsCarryPriceByOur = x.sellFactor.IsCarryPriceByOur,
                carryPriceType = x.sellFactor.carryPriceType,
                CarryPrice = x.sellFactor.CarryPrice,
                SellFactorType = x.sellFactor.SellFactorType,
                SellFactorPayingTypeId = x.sellFactor.SellFactorPayingTypeId,
                SellFactorPayingType = x.sellFactor.SellFactorPayingType,
                DocumentNumber = x.sellFactor.DocumentNumber,
                NumOfDoc = x.sellFactor.NumOfDoc,
                ProductModelSellFactorReturns = x.productModelStockSellFactorReturns,
                AccountingHeadSellFactors = x.sellFactor.AccountingHeadSellFactors.ToList(),
                SellFactorPayingTypeMixeds = x.sellFactor.SellFactorPayingTypeMixeds.Select(PT => new clsSellFactorPayingTypeMixed
                {
                    PayingType = PT.PayingType,
                    ValuePrice = PT.ValuePrice,
                    NumOfDoc = PT.NumOfDoc,
                    AccountingHeadSellFactorPayingTypeMixeds = PT.AccountingHeadSellFactorPayingTypeMixeds.ToList(),
                    SellFactorPayingTypeMixedChequePapers = PT.SellFactorPayingTypeMixedChequePapers.ToList()
                }).ToList(),
                SellFactorOtherCurrencies = x.sellFactor.SellFactorOtherCurrencies.ToList(),
                SellFactorChequePapers = x.sellFactor.SellFactorChequePapers.ToList()
            }).AsQueryable();

            SellFactorReturnClass sellFactorReturn = qrySFReturn.FirstOrDefault();
            if (sellFactorReturn != null)
            {
                string PricingTypeName = AllBaseInfo.FirstOrDefault(x => x.ID == CPPMId).Name;
                string PayingType = sellFactorReturn.SellFactorPayingType.Name.ToLower();
                //برای محصولات داخل فاکتور برگشت خورده فاکتور معکوس زده میشود
                SellFactorForSFReturnClass NewSellFactorForSFReturn = new SellFactorForSFReturnClass();
                Guid documentId = Guid.NewGuid();

                List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefaultForRecieptses = _context.AccountingHeadDefaultForRecieptses.ToList();
                Guid currentAccountingHeadId = new Guid();
                decimal dAllPriceOfProductModel = 0;
                decimal dAllBuyPriceOfEverProductModel = 0;
                //موجودی انبار، بستانکار
                Guid currentAccountingHeadBuyPriceId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCTPSI").AccountingHeadId;
                //موجودی انبار، بدهکار
                Guid currentAccountingHeadBuyPriceIdDebtor = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDTPSI").AccountingHeadId;
                //انبار ضایعات
                Guid currentAccountingHeadWasteStorehouseId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDWSH").AccountingHeadId;

                clsDocument lastDocument = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
                long number = 0;
                if (lastDocument != null)
                    number = lastDocument.Number + 1;
                else
                    number = 1;

                long lngDDReview = 1;

                clsDocument Document = new clsDocument
                {
                    Comment = " سند برگشت از فروش به شماره فاکتور فروش " + sellFactorForSFReturn.Code + " فروش به ",
                    //+ sellFactorForSFReturn.UserBuyer.FirstName + " " + sellFactorForSFReturn.UserBuyer.LastName,
                    ID = documentId,
                    factorType = FactorType.ReturnBack_SellFactor,
                    RecordId = SellFactorReturnId,
                    CreatorId = gCurrentId,
                    Date = dateTimeNow,
                    Type = DocumentTypeId,
                    IsTemp = false,
                    Number = number,
                    FactorCode = sellFactorForSFReturn.Code,
                    InsertDateTime = dateTimeNow
                };
                _context.Documents.Add(Document);

                decimal dSumPoorsantVisitor = 0;
                decimal dSumOffOnEverProductModel = 0;
                string strProductFullName = "";

                int OrderDebtor = 1;
                int OrderCreditor = 1000;
                int OrderAllCreditor = 2000;
                int OrderAllDebtor = 3000;
                int OrderCarryPriceD = 4000;
                int OrderCarryPriceC = 5000;
                int OrderOffOnEverPMD = 6000;
                int OrderOffOnEverPMC = 7000;
                int OrderPoorsantVisitor = 8000;
                Guid? AccountingHeadUserId = null;

                switch (PayingType)
                {
                    ///بدهکار
                    case "debtor":
                        {
                            ///
                            ///طرف بدهکار
                            ///کل اقلام موجود در فاکتور برگشتی بایستی بدهکار شوند
                            //long order = 2;
                            NewSellFactorForSFReturn = sellFactorForSFReturn;
                            List<clsProductModelStockSellFactor> lstProductModelStockSellFactor = new List<clsProductModelStockSellFactor>();
                            foreach (var item in sellFactorForSFReturn.ProductModelSellFactors)
                            {
                                lstProductModelStockSellFactor.Add(item);
                            }

                            NewSellFactorForSFReturn.ProductModelSellFactors = new List<clsProductModelStockSellFactor>();
                            foreach (var _PMInSFForSFReturn in lstProductModelStockSellFactor)
                            {
                                //bool blnCheckFindPMInSellFactorReturn = false;
                                foreach (var PMInSellFactorReturn in sellFactorReturn.ProductModelSellFactorReturns)
                                {
                                    if (_PMInSFForSFReturn.ID == PMInSellFactorReturn.ProductModelStockSellFactorId)
                                    {
                                        clsProductModelStockSellFactor PMSF = new clsProductModelStockSellFactor
                                        {
                                            SellFactorId = _PMInSFForSFReturn.SellFactorId,
                                            ProductModelStockId = _PMInSFForSFReturn.ProductModelStockId,
                                            Off = _PMInSFForSFReturn.Off,
                                            OffTypeId = _PMInSFForSFReturn.OffTypeId,
                                            SellFactor = _PMInSFForSFReturn.SellFactor,
                                            VisitorPoorsantTypeId = _PMInSFForSFReturn.VisitorPoorsantTypeId,
                                            Count = PMInSellFactorReturn.ReturnCount,
                                            IsWaste = PMInSellFactorReturn.IsWaste,
                                            HasTaxAndToll = _PMInSFForSFReturn.HasTaxAndToll,
                                            ProductModelStock = _PMInSFForSFReturn.ProductModelStock,
                                            OffType = _PMInSFForSFReturn.OffType,
                                            SellPrice = _PMInSFForSFReturn.SellPrice,
                                        };
                                        //PMSF.Count = PMInSellFactorReturn.ReturnCount;
                                        //PMSF.IsWaste = PMInSellFactorReturn.IsWaste;
                                        NewSellFactorForSFReturn.ProductModelSellFactors.Add(PMSF);
                                        break;
                                        //blnCheckFindPMInSellFactorReturn = true;
                                    }

                                    //long remainCount = 0;
                                    //if (PMInSellFactorReturn.ReturnCount != _PMInSFForSFReturn.Count)
                                    //{
                                    //remainCount = _PMInSFForSFReturn.Count - PMInSellFactorReturn.ReturnCount;

                                    //}
                                }

                                //if (!blnCheckFindPMInSellFactorReturn)
                                //{
                                //    clsProductModelStockSellFactor PMSF = _PMInSFForSFReturn;
                                //    NewSellFactorForSFReturn.ProductModelSellFactors.Add(PMSF);
                                //}
                            }

                            foreach (var item in NewSellFactorForSFReturn.ProductModelSellFactors)
                            {
                                strProductFullName = item.ProductModelStock.ProductModel.Product.Name + " - " + item.ProductModelStock.ProductModel.Name;

                                #region DocForAllBuyPrice

                                if (item.ProductModelStock.ProductModel.PricingTypeId != null)
                                {
                                    PricingTypeName = item.ProductModelStock.ProductModel.PricingType.Name;
                                }

                                decimal dBuyPriceOnEverProductModel = 0;
                                switch (PricingTypeName.ToUpper())
                                {
                                    case "FIFO":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.FIFOPrice * item.Count;
                                            break;
                                        }
                                    case "LIFO":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.LIFOPrice * item.Count;
                                            break;
                                        }
                                    case "MANUAL":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.ManualPrice * item.Count;
                                            break;
                                        }
                                    case "AVERAGE":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.AVGPrice * item.Count;
                                            break;
                                        }
                                    default:
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.FIFOPrice * item.Count;
                                            break;
                                        }
                                }


                                clsDocumentDetails documentDetailsBuyPrice2 = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow
                                };
                                documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                                //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;

                                documentDetailsBuyPrice2.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                    "<div><span> بهای تمام شده کالای فروش رفته محصول " + strProductFullName + "</span></div>";
                                documentDetailsBuyPrice2.DebtorAmount = 0;
                                documentDetailsBuyPrice2.CreditorAmount = dBuyPriceOnEverProductModel;
                                documentDetailsBuyPrice2.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsBuyPrice2);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetails1 = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsBuyPrice2.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetails1);

                                ////////
                                /////تفصیلی
                                ///////
                                //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadBuyPriceId);
                                //AddDetailed(_context, CurrentAH, documentDetailsBuyPrice2, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dAllBuyPriceOfEverProductModel += dBuyPriceOnEverProductModel;

                                #endregion

                                #region WasteStorehouse
                                if (item.IsWaste != null)
                                {
                                    if (item.IsWaste.Value)
                                    {
                                        //سند انبار ضایعات
                                        //ابتدا انبار اصلی بستانکار میشود
                                        //سپس انبار ضایعات بدهکار میشود

                                        clsDocumentDetails documentDetailsBuyPriceCreditor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow
                                        };
                                        documentDetailsBuyPriceCreditor.AccountingHeadId = currentAccountingHeadBuyPriceIdDebtor;
                                        //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                                        //AccountingHeadUserId = null;

                                        documentDetailsBuyPriceCreditor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                            "<div><span> بهای تمام شده کالای فروش رفته محصول " + strProductFullName + "</span></div>";
                                        documentDetailsBuyPriceCreditor.DebtorAmount = 0;
                                        documentDetailsBuyPriceCreditor.CreditorAmount = dBuyPriceOnEverProductModel;
                                        documentDetailsBuyPriceCreditor.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsBuyPriceCreditor);

                                        clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsWasteCreditor = new clsSellFactorReturnDocumentDetails
                                        {
                                            DocumentDetailsId = documentDetailsBuyPriceCreditor.ID,
                                            SellFactorReturnId = SellFactorReturnId
                                        };
                                        _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsWasteCreditor);

                                        ///سپس انبار ضایعات بدهکار میشود
                                        ///
                                        clsDocumentDetails documentDetailsWasteDebtor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow
                                        };
                                        documentDetailsWasteDebtor.AccountingHeadId = currentAccountingHeadWasteStorehouseId;
                                        //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                                        //AccountingHeadUserId = null;

                                        documentDetailsWasteDebtor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                            "<div><span> انبار ضایعات " + strProductFullName + "</span></div>";
                                        documentDetailsWasteDebtor.DebtorAmount = dBuyPriceOnEverProductModel;
                                        documentDetailsWasteDebtor.CreditorAmount = 0;
                                        documentDetailsWasteDebtor.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsWasteDebtor);

                                        clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsWasteDebtor = new clsSellFactorReturnDocumentDetails
                                        {
                                            DocumentDetailsId = documentDetailsWasteDebtor.ID,
                                            SellFactorReturnId = SellFactorReturnId
                                        };
                                        _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsWasteDebtor);

                                    }
                                }
                                #endregion

                                #region Off
                                //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر نشود
                                decimal dPriceOnEverProductModel = item.SellPrice * item.Count;
                                decimal dOffEverProductModel = 0;
                                //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                                //سند تخفیف بستانکاری زده میشود
                                if (item.Off != 0)
                                {
                                    if (item.OffType.Name == "%")
                                    {
                                        //dPriceOnEverProductModel -= dPriceOnEverProductModel * (item.Off / 100);
                                        //dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                                        dOffEverProductModel = dPriceOnEverProductModel * (item.Off / 100);
                                    }
                                    else if (item.OffType.Name.ToLower() == "currency")
                                    {
                                        //dPriceOnEverProductModel -= item.Off;
                                        dOffEverProductModel = item.Off;
                                    }
                                    dOffEverProductModel = Math.Round(dOffEverProductModel);
                                    #region DocForOff
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;

                                    clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    documentDetailsOffOnEverPM.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> فروش " + strProductFullName + "</span></div>" +
                                        "<div><span> بابت تخفیف فروش " + item.Count + " " + strProductFullName + " به " + UserBuyerFullName + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsOffOnEverPM.DebtorAmount = 0;
                                    documentDetailsOffOnEverPM.CreditorAmount = dOffEverProductModel;
                                    documentDetailsOffOnEverPM.Order = OrderOffOnEverPMC++;
                                    _context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                                    clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsOffOnEverPM = new clsSellFactorReturnDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                                        SellFactorReturnId = SellFactorReturnId
                                    };
                                    _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsOffOnEverPM);


                                    //////
                                    ///تفصیلی روی تخفیف
                                    /////
                                    //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                    //AddDetailed(_context, CurrentAH, documentDetailsOffOnEverPM, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                    dSumOffOnEverProductModel += dOffEverProductModel;
                                    #endregion

                                }
                                #endregion

                                #region PoorsantVisitor
                                ////پورسانت ویزیتور برایش سند جداگانه ثبت میگردد
                                ////بستانکاری
                                ///
                                decimal dPriceOfPoorsantVisitor = 0;
                                if (item.VisitorPoorsant != 0)
                                {
                                    if (item.VisitorPoorsantType.Name == "%")
                                    {
                                        dPriceOfPoorsantVisitor = dPriceOnEverProductModel * (item.VisitorPoorsant / 100);
                                        dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                    }
                                    else if (item.VisitorPoorsantType.Name.ToLower() == "currency")
                                    {
                                        dPriceOfPoorsantVisitor = item.VisitorPoorsant;
                                    }

                                    dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                    dSumPoorsantVisitor += dPriceOfPoorsantVisitor;


                                    //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP"))
                                    //{
                                    //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP");
                                    //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    //    AccountingHeadUserId = currentAccountingHead.UserId;
                                    //}
                                    //else
                                    //{
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP").AccountingHeadId;
                                    //}

                                    clsDocumentDetails documentDetailsPoorsantVisitor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //UserInfoId = VisitorId,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetailsPoorsantVisitor.AccountingHeadId = currentAccountingHeadId;
                                    //documentDetailsPoorsantVisitor.UserInfoId = AccountingHeadUserId;
                                    //AccountingHeadUserId = null;
                                    documentDetailsPoorsantVisitor.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span>" + UserBuyerFullName + "</span></div>" +
                                    "<div><span> بابت پورسانت ویزیتور روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsPoorsantVisitor.DebtorAmount = 0;
                                    documentDetailsPoorsantVisitor.CreditorAmount = dPriceOfPoorsantVisitor;
                                    documentDetailsPoorsantVisitor.Order = OrderPoorsantVisitor++;
                                    _context.DocumentDetailses.Add(documentDetailsPoorsantVisitor);

                                    clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsPoorsantVisitor = new clsSellFactorReturnDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsPoorsantVisitor.ID,
                                        SellFactorReturnId = SellFactorReturnId
                                    };
                                    _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsPoorsantVisitor);

                                    //////
                                    ///تفصیلی
                                    /////
                                    //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                    //AddDetailed(_context, CurrentAH, documentDetailsPoorsantVisitor, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                }
                                #endregion
                                //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                                //if (checkDivideCarryPriceBetweenProducts)
                                //{
                                //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                                //}

                                ///انتخاب سرفصل حسابها - فاکتور برگشت از فروش - طرف بدهکار - پرداخت نشده
                                ///
                                if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRD"))///Choose the AccountingHead - SellFactor Return - Debtor - No Paid
                                {
                                    clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRD");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRD").AccountingHeadId;
                                }

                                //currentAccountingHeadId =
                                //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?
                                //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId :
                                //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;

                                //سند بدهکاری
                                clsDocumentDetails documentDetailsdebtor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsdebtor.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsdebtor.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                //var aaa = lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault();
                                documentDetailsdebtor.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> فروش " + strProductFullName + "</span></div>" +
                                    "<div><span> بابت فروش " + item.Count + " " + strProductFullName + " به " + UserBuyerFullName + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsdebtor.DebtorAmount = dPriceOnEverProductModel;
                                documentDetailsdebtor.CreditorAmount = 0;
                                documentDetailsdebtor.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsdebtor);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsDebtor = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsdebtor.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsDebtor);

                                //////
                                ///تفصیلی
                                ///
                                //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                //AddDetailed(_context, CurrentAH, documentDetailsdebtor, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dAllPriceOfProductModel += dPriceOnEverProductModel;
                                ///بدهکاری
                                ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                                if (item.HasTaxAndToll)
                                {
                                    decimal dTaxAndToll = 0;
                                    string AnswerValueTypeName = _context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper()).Answer.Name;
                                    decimal? dToll = _context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                    decimal? dTax = _context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                                    if (AnswerValueTypeName == "%")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dPriceOnEverProductModel * (dToll.Value / 100);
                                        if (dTax != null)
                                            dTaxAndToll += dPriceOnEverProductModel * (dTax.Value / 100);
                                    }
                                    else if (AnswerValueTypeName.ToLower() == "currency")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dToll.Value;
                                        if (dTax != null)
                                            dTaxAndToll += dTax.Value;
                                    }
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;
                                    dTaxAndToll = Math.Round(dTaxAndToll);
                                    documentDetailsdebtor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsdebtor.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsdebtor.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> فروش به " + UserBuyerFullName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + strProductFullName + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsdebtor.DebtorAmount = dTaxAndToll;
                                    documentDetailsdebtor.CreditorAmount = 0;
                                    documentDetailsdebtor.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsdebtor);

                                    clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsDebtor1 = new clsSellFactorReturnDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsdebtor.ID,
                                        SellFactorReturnId = SellFactorReturnId
                                    };
                                    _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsDebtor1);

                                    //////
                                    ///تفصیلی
                                    /////
                                    //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                    //AddDetailed(_context, CurrentAH, documentDetailsdebtor, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                    dAllPriceOfProductModel += dTaxAndToll;
                                }
                            }


                            ////AllPoorsantVisitor
                            #region PoorsantVisitor

                            if (dSumPoorsantVisitor != 0)
                            {
                                //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP"))
                                //{
                                //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP");
                                //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                //    AccountingHeadUserId = currentAccountingHead.UserId;
                                //}
                                //else
                                //{
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP").AccountingHeadId;
                                //}

                                clsDocumentDetails documentDetailsVisitorPoorsant = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = VisitorId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsVisitorPoorsant.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsVisitorPoorsant.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;
                                documentDetailsVisitorPoorsant.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> جمع کل پورسانت ویزیتور روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsVisitorPoorsant.DebtorAmount = dSumPoorsantVisitor;
                                documentDetailsVisitorPoorsant.CreditorAmount = 0;
                                documentDetailsVisitorPoorsant.Order = OrderPoorsantVisitor++;
                                _context.DocumentDetailses.Add(documentDetailsVisitorPoorsant);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsVisitorPoorsant = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsVisitorPoorsant.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsVisitorPoorsant);

                            }
                            #endregion
                            #region AllBuyPrice
                            /////
                            ///طرف بدهکار
                            //////جمع کل بهای تمام شده بدهکار میشود
                            ///
                            Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDTPSI").AccountingHeadId;
                            clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                            //documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsBuyPrice.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).Single().Name + "</span></div>" +
                                "<div><span> بهای تمام شده کالاها، برای فاکتور شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetailsBuyPrice.CreditorAmount = 0;
                            documentDetailsBuyPrice.DebtorAmount = dAllBuyPriceOfEverProductModel;
                            documentDetailsBuyPrice.Order = OrderAllDebtor++;
                            _context.DocumentDetailses.Add(documentDetailsBuyPrice);

                            clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsBuyPrice = new clsSellFactorReturnDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsBuyPrice.ID,
                                SellFactorReturnId = SellFactorReturnId
                            };
                            _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsBuyPrice);

                            #endregion

                            ////بستانکار
                            ///
                            #region SumOffOnEverPM
                            ///جمع کل تخفیفات بدهکار میشود
                            ///
                            if (dSumOffOnEverProductModel != 0)
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;
                                clsDocumentDetails documentDetailsAllOffOnEverPM = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsAllOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsAllOffOnEverPM.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت جمع تخفیفات فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsAllOffOnEverPM.DebtorAmount = dSumOffOnEverProductModel;
                                documentDetailsAllOffOnEverPM.CreditorAmount = 0;
                                documentDetailsAllOffOnEverPM.Order = OrderOffOnEverPMD++;
                                _context.DocumentDetailses.Add(documentDetailsAllOffOnEverPM);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsOffOnSellFactor = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsAllOffOnEverPM.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsOffOnSellFactor);
                            }
                            #endregion

                            ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                            ///بستانکاری
                            decimal dOffOnSellFactor = 0;
                            if (NewSellFactorForSFReturn.OffOnSellFactor != 0)
                            {
                                string offOnStoreHouseReceiptTypeName = NewSellFactorForSFReturn.OffOnSellFactorType.Name;
                                if (offOnStoreHouseReceiptTypeName == "%")
                                {
                                    dOffOnSellFactor = dAllPriceOfProductModel * (NewSellFactorForSFReturn.OffOnSellFactor / 100);
                                    dOffOnSellFactor = Math.Round(dOffOnSellFactor);
                                }
                                else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                    dOffOnSellFactor = NewSellFactorForSFReturn.OffOnSellFactor;

                                if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC"))
                                {
                                    clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                                }


                                //currentAccountingHeadId =
                                //        sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND") ?
                                //        sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId :
                                //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;
                                clsDocumentDetails documentDetailsOffOnSellFactor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsOffOnSellFactor.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsOffOnSellFactor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsOffOnSellFactor.DebtorAmount = 0;
                                documentDetailsOffOnSellFactor.CreditorAmount = dOffOnSellFactor;
                                documentDetailsOffOnSellFactor.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnSellFactor);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsOffOnSellFactor = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsOffOnSellFactor.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsOffOnSellFactor);

                                ///تخفیف روی فاکتور بدهکار میشود
                                ///
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;
                                clsDocumentDetails documentDetailsAllOffCreditor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsAllOffCreditor.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsAllOffCreditor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsAllOffCreditor.DebtorAmount = dOffOnSellFactor;
                                documentDetailsAllOffCreditor.CreditorAmount = 0;
                                documentDetailsAllOffCreditor.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsAllOffCreditor);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsOffOnSellFactorCreditor = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsAllOffCreditor.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsOffOnSellFactorCreditor);
                            }
                            //if (sellFactor.IsCarryPriceByOur)
                            //{
                            //    if (sellFactor.CarryPrice != 0)
                            //    {
                            //        ///بستانکار
                            //        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                            //        if (CarryPriceType.ToLower() == "be calculated separately")
                            //        {
                            //            //هزینه حمل بستانکار میشود

                            //            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC"))
                            //            {
                            //                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC");
                            //                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //                AccountingHeadUserId = currentAccountingHead.UserId;
                            //            }
                            //            else
                            //            {
                            //                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                            //            }

                            //            //currentAccountingHeadId =
                            //            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                            //            //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                            //            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;

                            //            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            //            {
                            //                DocumentId = Document.ID,
                            //                CreatorId = gCurrentId,
                            //                UserInfoId = null,
                            //                InsertDateTime = dateTimeNow,
                            //                Review = lngDDReview,
                            //                //DocumentReviewNumber = Document.review

                            //            };
                            //            documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            //            documentDetails1.UserInfoId = AccountingHeadUserId;
                            //            AccountingHeadUserId = null;
                            //            documentDetails1.Description =
                            //                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //                "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            //                "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                            //            documentDetails1.DebtorAmount = 0;
                            //            documentDetails1.CreditorAmount = sellFactor.CarryPrice;
                            //            documentDetails1.Order = OrderCarryPriceC++;
                            //            _context.DocumentDetailses.Add(documentDetails1);

                            //            clsSellFactorDocumentDetails SellFactorDocumentDetails2 = new clsSellFactorDocumentDetails
                            //            {
                            //                DocumentDetailsId = documentDetails1.ID,
                            //                SellFactorId = SellFactorId
                            //            };
                            //            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails2);

                            //            //هزینه حمل بدهکار میشود

                            //            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD"))
                            //            {
                            //                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD");
                            //                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //                AccountingHeadUserId = currentAccountingHead.UserId;
                            //            }
                            //            else
                            //            {
                            //                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                            //            }
                            //            //currentAccountingHeadId =
                            //            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                            //            //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                            //            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;

                            //            clsDocumentDetails documentDetails2 = new clsDocumentDetails
                            //            {
                            //                DocumentId = Document.ID,
                            //                CreatorId = gCurrentId,
                            //                UserInfoId = null,
                            //                InsertDateTime = dateTimeNow,
                            //                Review = lngDDReview,
                            //                //DocumentReviewNumber = Document.review

                            //            };
                            //            documentDetails2.AccountingHeadId = currentAccountingHeadId;
                            //            documentDetails2.UserInfoId = AccountingHeadUserId;
                            //            AccountingHeadUserId = null;
                            //            documentDetails2.Description =
                            //                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //                "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            //                "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                            //            documentDetails2.DebtorAmount = sellFactor.CarryPrice;
                            //            documentDetails2.CreditorAmount = 0;
                            //            documentDetails2.Order = OrderCarryPriceD++;
                            //            _context.DocumentDetailses.Add(documentDetails2);

                            //            clsSellFactorDocumentDetails SellFactorDocumentDetails3 = new clsSellFactorDocumentDetails
                            //            {
                            //                DocumentDetailsId = documentDetails2.ID,
                            //                SellFactorId = SellFactorId
                            //            };
                            //            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails3);

                            //            //dAllPriceOfProductModel += sellFactor.CarryPrice;
                            //        }
                            //    }
                            //}
                            /////
                            ///طرف بستانکار
                            //////جمع کل فاکتور بستانکار میشود

                            if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRC"))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRC");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRC").AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                            //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;

                            clsDocumentDetails documentDetails = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetails.AccountingHeadId = currentAccountingHeadId;
                            documentDetails.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetails.CreditorAmount = dAllPriceOfProductModel;
                            documentDetails.DebtorAmount = 0; //- dOffOnSellFactor;
                            documentDetails.Order = OrderAllCreditor++;
                            _context.DocumentDetailses.Add(documentDetails);

                            clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetails = new clsSellFactorReturnDocumentDetails
                            {
                                DocumentDetailsId = documentDetails.ID,
                                SellFactorReturnId = SellFactorReturnId
                            };
                            _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetails);

                            break;
                        }
                    ///نقد - کارت به کارت - کارت خوان - چک
                    case "cash":
                    case "pos":
                    case "carttocart":
                    case "online":
                    case "cheque":
                        {
                            //long order = 4;
                            string strCreditorText = "";
                            string strDebtorText = "";
                            if (PayingType == "cash")
                            {
                                strCreditorText = "CAHSFCPCASHT";
                                strDebtorText = "CAHSFDPCASHT";
                            }
                            else if (PayingType == "pos")
                            {
                                strCreditorText = "CAHSFCPPOST";
                                strDebtorText = "CAHSFDPPOST";
                            }
                            else if (PayingType == "carttocart")
                            {
                                strCreditorText = "CAHSFCPSENDCT";
                                strDebtorText = "CAHSFDPSENDCT";
                            }
                            else if (PayingType == "online")
                            {
                                strCreditorText = "CAHSFCPON";
                                strDebtorText = "CAHSFDPON";
                            }
                            else if (PayingType == "cheque")
                            {
                                strCreditorText = "CAHSFCPCHEQUET";
                                strDebtorText = "CAHSFDPCHEQUET";
                                //if (sellFactor.SellFactorChequePapers != null)
                                //{
                                //    order += sellFactor.SellFactorChequePapers.Count - 1;
                                //}
                            }

                            NewSellFactorForSFReturn = sellFactorForSFReturn;
                            List<clsProductModelStockSellFactor> lstProductModelStockSellFactor = new List<clsProductModelStockSellFactor>();
                            foreach (var item in sellFactorForSFReturn.ProductModelSellFactors)
                            {
                                lstProductModelStockSellFactor.Add(item);
                            }

                            NewSellFactorForSFReturn.ProductModelSellFactors = new List<clsProductModelStockSellFactor>();
                            foreach (var _PMInSFForSFReturn in lstProductModelStockSellFactor)
                            {
                                //bool blnCheckFindPMInSellFactorReturn = false;
                                foreach (var PMInSellFactorReturn in sellFactorReturn.ProductModelSellFactorReturns)
                                {
                                    if (_PMInSFForSFReturn.ID == PMInSellFactorReturn.ProductModelStockSellFactorId)
                                    {
                                        clsProductModelStockSellFactor PMSF = new clsProductModelStockSellFactor
                                        {
                                            SellFactorId = _PMInSFForSFReturn.SellFactorId,
                                            ProductModelStockId = _PMInSFForSFReturn.ProductModelStockId,
                                            Off = _PMInSFForSFReturn.Off,
                                            OffTypeId = _PMInSFForSFReturn.OffTypeId,
                                            SellFactor = _PMInSFForSFReturn.SellFactor,
                                            VisitorPoorsantTypeId = _PMInSFForSFReturn.VisitorPoorsantTypeId,
                                            Count = PMInSellFactorReturn.ReturnCount,
                                            IsWaste = PMInSellFactorReturn.IsWaste,
                                            HasTaxAndToll = _PMInSFForSFReturn.HasTaxAndToll,
                                            ProductModelStock = _PMInSFForSFReturn.ProductModelStock,
                                            OffType = _PMInSFForSFReturn.OffType,
                                            SellPrice = _PMInSFForSFReturn.SellPrice,
                                        };
                                        //PMSF.Count = PMInSellFactorReturn.ReturnCount;
                                        //PMSF.IsWaste = PMInSellFactorReturn.IsWaste;
                                        NewSellFactorForSFReturn.ProductModelSellFactors.Add(PMSF);
                                        break;
                                        //blnCheckFindPMInSellFactorReturn = true;
                                    }

                                    //long remainCount = 0;
                                    //if (PMInSellFactorReturn.ReturnCount != _PMInSFForSFReturn.Count)
                                    //{
                                    //remainCount = _PMInSFForSFReturn.Count - PMInSellFactorReturn.ReturnCount;

                                    //}
                                }

                                //if (!blnCheckFindPMInSellFactorReturn)
                                //{
                                //    clsProductModelStockSellFactor PMSF = _PMInSFForSFReturn;
                                //    NewSellFactorForSFReturn.ProductModelSellFactors.Add(PMSF);
                                //}
                            }

                            ///
                            ///طرف بستانکار
                            ///کل اقلام موجود در فاکتور بایستی بستانکار شوند
                            foreach (var item in NewSellFactorForSFReturn.ProductModelSellFactors)
                            {
                                strProductFullName = item.ProductModelStock.ProductModel.Product.Name + " - " + item.ProductModelStock.ProductModel.Name;

                                //#region PropertySubPropertyItem
                                //List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto> lstPMSPSIds =
                                //            item.ProductModelStock.ProductModelStockPropertySubProperties == null ?
                                //            new List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto>() :
                                //            item.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto
                                //            {
                                //                PropertyId = xx.PropertySubProperty.PropertyId,
                                //                PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                //                    xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                //                    xx.PropertySubProperty.Property.Name,
                                //                SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                //                    xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                //                    xx.PropertySubProperty.SubProperty.Name,
                                //                InsertDateTime = xx.PropertySubProperty.InsertDateTime
                                //            }).OrderBy(x => x.InsertDateTime).ToList();


                                //string strPS = "";
                                //if (lstPMSPSIds.Count != 0)
                                //{
                                //    List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto> PSIds =
                                //        lstPMSPSIds.Count != 0 ? GetPropertySubPropertyNames1(lstPMSPSIds) : new List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto>();
                                //    if (PSIds.Count != 0)
                                //    {
                                //        foreach (var item1 in PSIds)
                                //        {
                                //            strPS += item1.PropertyName + " : " + item1.SubPropertyNames;
                                //        }
                                //    }
                                //}

                                //decimal dSize = 0;
                                //decimal dWeight = 0;
                                //clsProductModelUnit PMUnit = item.ProductModelStock.ProductModel.ProductModelUnits != null ?
                                //    item.ProductModelStock.ProductModel.ProductModelUnits.FirstOrDefault() : null;
                                //if (PMUnit != null)
                                //{
                                //    clsProductModelUnitSize productModelUnitSize = PMUnit.ProductModelUnitSizes.FirstOrDefault();
                                //    if (productModelUnitSize != null)
                                //    {
                                //        dSize = productModelUnitSize.length != 0 ? productModelUnitSize.length : 1 *
                                //               productModelUnitSize.Width != 0 ? productModelUnitSize.Width : 1 *
                                //               productModelUnitSize.Height != 0 ? productModelUnitSize.Height : 1;

                                //        dWeight = productModelUnitSize.Weight;
                                //    }
                                //}
                                //#endregion


                                #region DocForAllBuyPrice

                                if (item.ProductModelStock.ProductModel.PricingTypeId != null)
                                {
                                    PricingTypeName = item.ProductModelStock.ProductModel.PricingType.Name;
                                }

                                decimal dBuyPriceOnEverProductModel = 0;
                                switch (PricingTypeName.ToUpper())
                                {
                                    case "FIFO":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.FIFOPrice * item.Count;
                                            break;
                                        }
                                    case "LIFO":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.LIFOPrice * item.Count;
                                            break;
                                        }
                                    case "MANUAL":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.ManualPrice * item.Count;
                                            break;
                                        }
                                    case "AVERAGE":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.AVGPrice * item.Count;
                                            break;
                                        }
                                    default:
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.FIFOPrice * item.Count;
                                            break;
                                        }
                                }

                                ///بستانکار
                                clsDocumentDetails documentDetailsBuyPrice2 = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow
                                };
                                documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                                //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;

                                documentDetailsBuyPrice2.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                    "<div><span> بهای تمام شده کالای فروش رفته محصول " + strProductFullName + "</span></div>";
                                documentDetailsBuyPrice2.DebtorAmount = 0;
                                documentDetailsBuyPrice2.CreditorAmount = dBuyPriceOnEverProductModel;
                                documentDetailsBuyPrice2.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsBuyPrice2);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsBuyPrice1 = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsBuyPrice2.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsBuyPrice1);
                                //////
                                ///تفصیلی
                                /////
                                //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadBuyPriceId);
                                //AddDetailed(_context, CurrentAH, documentDetailsBuyPrice2, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dAllBuyPriceOfEverProductModel += dBuyPriceOnEverProductModel;

                                #endregion

                                #region WasteStorehouse
                                if (item.IsWaste != null)
                                {
                                    if (item.IsWaste.Value)
                                    {
                                        //سند انبار ضایعات
                                        //ابتدا انبار اصلی بستانکار میشود
                                        //سپس انبار ضایعات بدهکار میشود

                                        clsDocumentDetails documentDetailsBuyPriceCreditor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow
                                        };
                                        documentDetailsBuyPriceCreditor.AccountingHeadId = currentAccountingHeadBuyPriceIdDebtor;
                                        //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                                        //AccountingHeadUserId = null;

                                        documentDetailsBuyPriceCreditor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                            "<div><span> بهای تمام شده کالای فروش رفته محصول " + strProductFullName + "</span></div>";
                                        documentDetailsBuyPriceCreditor.DebtorAmount = 0;
                                        documentDetailsBuyPriceCreditor.CreditorAmount = dBuyPriceOnEverProductModel;
                                        documentDetailsBuyPriceCreditor.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsBuyPriceCreditor);

                                        clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsWasteCreditor = new clsSellFactorReturnDocumentDetails
                                        {
                                            DocumentDetailsId = documentDetailsBuyPriceCreditor.ID,
                                            SellFactorReturnId = SellFactorReturnId
                                        };
                                        _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsWasteCreditor);

                                        ///سپس انبار ضایعات بدهکار میشود
                                        ///
                                        clsDocumentDetails documentDetailsWasteDebtor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow
                                        };
                                        documentDetailsWasteDebtor.AccountingHeadId = currentAccountingHeadWasteStorehouseId;
                                        //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                                        //AccountingHeadUserId = null;

                                        documentDetailsWasteDebtor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                            "<div><span> انبار ضایعات " + strProductFullName + "</span></div>";
                                        documentDetailsWasteDebtor.DebtorAmount = dBuyPriceOnEverProductModel;
                                        documentDetailsWasteDebtor.CreditorAmount = 0;
                                        documentDetailsWasteDebtor.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsWasteDebtor);

                                        clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsWasteDebtor = new clsSellFactorReturnDocumentDetails
                                        {
                                            DocumentDetailsId = documentDetailsWasteDebtor.ID,
                                            SellFactorReturnId = SellFactorReturnId
                                        };
                                        _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsWasteDebtor);

                                    }
                                }
                                #endregion

                                //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر نشود
                                decimal dPriceOnEverProductModel = (item.SellPrice != 0 ? item.SellPrice : item.ProductModelStock.MainSellPrice) * item.Count;
                                decimal dOffEverProductModel = 0;
                                //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                                if (item.Off != 0)
                                {
                                    if (item.OffType.Name == "%")
                                    {

                                        //dPriceOnEverProductModel -= dPriceOnEverProductModel * (item.Off / 100);
                                        //dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                                        dOffEverProductModel = dPriceOnEverProductModel * (item.Off / 100);
                                    }
                                    else if (item.OffType.Name.ToLower() == "currency")
                                    {
                                        //dPriceOnEverProductModel -= item.Off;
                                        dOffEverProductModel = item.Off;
                                    }
                                    dOffEverProductModel = Math.Round(dOffEverProductModel);
                                    #region DocForOff
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                                    //تخفیف بدهکار 
                                    clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    documentDetailsOffOnEverPM.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> فروش " + strProductFullName + "</span></div>" +
                                        "<div><span> بابت تخفیف فروش " + item.Count + " " + strProductFullName + " به " + UserBuyerFullName + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsOffOnEverPM.DebtorAmount = 0;
                                    documentDetailsOffOnEverPM.CreditorAmount = dOffEverProductModel;
                                    documentDetailsOffOnEverPM.Order = OrderOffOnEverPMC++;
                                    _context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                                    clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsOffOnEverPM = new clsSellFactorReturnDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                                        SellFactorReturnId = SellFactorReturnId
                                    };
                                    _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsOffOnEverPM);


                                    //////
                                    ///تفصیلی روی تخفیف
                                    /////
                                    //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                    //AddDetailed(_context, CurrentAH, documentDetailsOffOnEverPM, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                    dSumOffOnEverProductModel += dOffEverProductModel;
                                    #endregion
                                    //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                                    //if (checkDivideCarryPriceBetweenProducts)
                                    //{
                                    //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                                    //}

                                    if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRD"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRD");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRD").AccountingHeadId;
                                    }


                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?
                                    //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                                    clsDocumentDetails documentDetailsOnEverProductModel = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetailsOnEverProductModel.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsOnEverProductModel.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    //بدهکار
                                    documentDetailsOnEverProductModel.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> فروش " + strProductFullName + "</span></div>" +
                                        "<div><span> بابت فروش " + item.Count + " " + strProductFullName + " به " + UserBuyerFullName + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsOnEverProductModel.DebtorAmount = dPriceOnEverProductModel;
                                    documentDetailsOnEverProductModel.CreditorAmount = 0;
                                    documentDetailsOnEverProductModel.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsOnEverProductModel);

                                    clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsOnEverProductModel = new clsSellFactorReturnDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsOnEverProductModel.ID,
                                        SellFactorReturnId = SellFactorReturnId
                                    };
                                    _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsOnEverProductModel);

                                    //////
                                    ///تفصیلی
                                    /////
                                    //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                    //AddDetailed(_context, CurrentAH, documentDetailsOnEverProductModel, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                    dAllPriceOfProductModel += dPriceOnEverProductModel;
                                }
                                else
                                    dAllPriceOfProductModel += dPriceOnEverProductModel;


                                #region PoorsantVisitor
                                ////پورسانت ویزیتور برایش سند جداگانه ثبت میگردد
                                ///بستانکار
                                decimal dPriceOfPoorsantVisitor = 0;
                                if (item.VisitorPoorsant != 0)
                                {
                                    if (item.VisitorPoorsantType.Name == "%")
                                    {
                                        dPriceOfPoorsantVisitor = dPriceOnEverProductModel * (item.VisitorPoorsant / 100);
                                        dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                    }
                                    else if (item.VisitorPoorsantType.Name.ToLower() == "currency")
                                    {
                                        dPriceOfPoorsantVisitor = item.VisitorPoorsant;
                                    }
                                    dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                    dSumPoorsantVisitor += dPriceOfPoorsantVisitor;


                                    if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP").AccountingHeadId;
                                    }

                                    clsDocumentDetails documentDetailsPoorsantVisitor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetailsPoorsantVisitor.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsPoorsantVisitor.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    documentDetailsPoorsantVisitor.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span>" + UserBuyerFullName + "</span></div>" +
                                    "<div><span> بابت پورسانت ویزیتور روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsPoorsantVisitor.DebtorAmount = 0;
                                    documentDetailsPoorsantVisitor.CreditorAmount = dPriceOfPoorsantVisitor;
                                    documentDetailsPoorsantVisitor.Order = OrderPoorsantVisitor++;
                                    _context.DocumentDetailses.Add(documentDetailsPoorsantVisitor);

                                    clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsPoorsantVisitor = new clsSellFactorReturnDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsPoorsantVisitor.ID,
                                        SellFactorReturnId = SellFactorReturnId
                                    };
                                    _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsPoorsantVisitor);

                                    //////
                                    ///تفصیلی
                                    /////
                                    //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                    //AddDetailed(_context, CurrentAH, documentDetailsPoorsantVisitor, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                }
                                #endregion

                                ///بدهکار
                                ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                                if (item.HasTaxAndToll)
                                {
                                    decimal dTaxAndToll = 0;
                                    string AnswerValueTypeName = _context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper()).Answer.Name;
                                    decimal? dToll = _context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                    decimal? dTax = _context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                                    if (AnswerValueTypeName == "%")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dPriceOnEverProductModel * (dToll.Value / 100);
                                        if (dTax != null)
                                            dTaxAndToll += dPriceOnEverProductModel * (dTax.Value / 100);
                                    }
                                    else if (AnswerValueTypeName.ToLower() == "currency")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dToll.Value;
                                        if (dTax != null)
                                            dTaxAndToll += dTax.Value;
                                    }

                                    dTaxAndToll = Math.Round(dTaxAndToll);
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                                    clsDocumentDetails documentDetailsTT = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetailsTT.AccountingHeadId = currentAccountingHeadId;


                                    documentDetailsTT.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> فروش به " + UserBuyerFullName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + strProductFullName + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsTT.DebtorAmount = dTaxAndToll;
                                    documentDetailsTT.CreditorAmount = 0;
                                    documentDetailsTT.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsTT);

                                    clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsTT = new clsSellFactorReturnDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsTT.ID,
                                        SellFactorReturnId = SellFactorReturnId
                                    };
                                    _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsTT);

                                    //////
                                    ///تفصیلی
                                    /////
                                    //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                    //AddDetailed(_context, CurrentAH, documentDetailsTT, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                    dAllPriceOfProductModel += dTaxAndToll;
                                }
                            }
                            ////AllPoorsantVisitor
                            #region PoorsantVisitor

                            if (dSumPoorsantVisitor != 0)
                            {
                                //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP"))
                                //{
                                //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP");
                                //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                //    AccountingHeadUserId = currentAccountingHead.UserId;
                                //}
                                //else
                                //{
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP").AccountingHeadId;
                                //}

                                clsDocumentDetails documentDetailsVisitorPoorsant = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = VisitorId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                //بدهکار
                                documentDetailsVisitorPoorsant.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsVisitorPoorsant.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;
                                documentDetailsVisitorPoorsant.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> جمع کل پورسانت ویزیتور روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsVisitorPoorsant.DebtorAmount = dSumPoorsantVisitor;
                                documentDetailsVisitorPoorsant.CreditorAmount = 0;
                                documentDetailsVisitorPoorsant.Order = OrderPoorsantVisitor++;
                                _context.DocumentDetailses.Add(documentDetailsVisitorPoorsant);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsVisitorPoorsant = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsVisitorPoorsant.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsVisitorPoorsant);

                            }
                            #endregion

                            #region AllBuyPrice
                            /////
                            ///طرف بدهکار
                            //////جمع کل بهای تمام شده بدهکار میشود
                            ///
                            Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDTPSI").AccountingHeadId;
                            clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                            //documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsBuyPrice.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).Single().Name + "</span></div>" +
                                "<div><span> بهای تمام شده کالاها، برای فاکتور شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetailsBuyPrice.CreditorAmount = 0;
                            documentDetailsBuyPrice.DebtorAmount = dAllBuyPriceOfEverProductModel;
                            documentDetailsBuyPrice.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetailsBuyPrice);

                            clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsBuyPrice = new clsSellFactorReturnDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsBuyPrice.ID,
                                SellFactorReturnId = SellFactorReturnId
                            };
                            _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsBuyPrice);

                            #endregion

                            ////بدهکار

                            #region SumOffOnEverPM
                            ///جمع کل تخفیفات بدهکار میشود
                            ///
                            if (dSumOffOnEverProductModel != 0)
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;
                                clsDocumentDetails documentDetailsAllOffOnEverPM = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsAllOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsAllOffOnEverPM.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت جمع تخفیفات فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsAllOffOnEverPM.DebtorAmount = dSumOffOnEverProductModel;
                                documentDetailsAllOffOnEverPM.CreditorAmount = 0;
                                documentDetailsAllOffOnEverPM.Order = OrderOffOnEverPMD++;
                                _context.DocumentDetailses.Add(documentDetailsAllOffOnEverPM);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsOffOnSellFactor = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsAllOffOnEverPM.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsOffOnSellFactor);

                            }
                            #endregion

                            //بستانکار
                            ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                            decimal dOffOnSellFactor = 0;
                            if (NewSellFactorForSFReturn.OffOnSellFactor != 0)
                            {
                                string offOnSellFactorTypeName = NewSellFactorForSFReturn.OffOnSellFactorType.Name;
                                if (offOnSellFactorTypeName == "%")
                                {
                                    dOffOnSellFactor = dAllPriceOfProductModel * (NewSellFactorForSFReturn.OffOnSellFactor / 100);
                                    dOffOnSellFactor = Math.Round(dOffOnSellFactor);
                                }
                                else if (offOnSellFactorTypeName.ToLower() == "currency")
                                    dOffOnSellFactor = NewSellFactorForSFReturn.OffOnSellFactor;

                                if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC"))
                                {
                                    clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                                }

                                //currentAccountingHeadId =
                                //        sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND") ?
                                //        sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId :
                                //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;

                                clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsOff.AccountingHeadId = currentAccountingHeadId;

                                documentDetailsOff.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsOff.DebtorAmount = 0;
                                documentDetailsOff.CreditorAmount = dOffOnSellFactor;
                                documentDetailsOff.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsOff);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsOff = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsOff.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsOff);
                            }
                            //if (sellFactor.IsCarryPriceByOur)
                            //{
                            //    if (sellFactor.CarryPrice != 0)
                            //    {
                            //        if (CarryPriceType.ToLower() == "be calculated separately")
                            //        {
                            //            ///بستانکار
                            //            ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                            //            ///

                            //            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC"))
                            //            {
                            //                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC");
                            //                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //                AccountingHeadUserId = currentAccountingHead.UserId;
                            //            }
                            //            else
                            //            {
                            //                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                            //            }

                            //            //currentAccountingHeadId =
                            //            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                            //            //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                            //            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;

                            //            clsDocumentDetails documentDetailsCarryPrice = new clsDocumentDetails
                            //            {
                            //                DocumentId = Document.ID,
                            //                CreatorId = gCurrentId,
                            //                UserInfoId = null,
                            //                InsertDateTime = dateTimeNow,
                            //                Review = lngDDReview,
                            //                //DocumentReviewNumber = Document.review

                            //            };
                            //            documentDetailsCarryPrice.AccountingHeadId = currentAccountingHeadId;
                            //            documentDetailsCarryPrice.UserInfoId = AccountingHeadUserId;
                            //            AccountingHeadUserId = null;

                            //            documentDetailsCarryPrice.Description =
                            //                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //                "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            //                "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                            //            documentDetailsCarryPrice.DebtorAmount = 0;
                            //            documentDetailsCarryPrice.CreditorAmount = sellFactor.CarryPrice;
                            //            documentDetailsCarryPrice.Order = OrderCarryPriceC++;
                            //            _context.DocumentDetailses.Add(documentDetailsCarryPrice);

                            //            clsSellFactorDocumentDetails SellFactorDocumentDetailsCarryPrice = new clsSellFactorDocumentDetails
                            //            {
                            //                DocumentDetailsId = documentDetailsCarryPrice.ID,
                            //                SellFactorId = SellFactorId
                            //            };
                            //            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCarryPrice);


                            //            ///بدهکار
                            //            ///
                            //            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD"))
                            //            {
                            //                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD");
                            //                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //                AccountingHeadUserId = currentAccountingHead.UserId;
                            //            }
                            //            else
                            //            {
                            //                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                            //            }

                            //            //currentAccountingHeadId =
                            //            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                            //            //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                            //            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;

                            //            clsDocumentDetails documentDetailsCPDeptor = new clsDocumentDetails
                            //            {
                            //                DocumentId = Document.ID,
                            //                CreatorId = gCurrentId,
                            //                UserInfoId = null,
                            //                InsertDateTime = dateTimeNow,
                            //                Review = lngDDReview,
                            //                //DocumentReviewNumber = Document.review

                            //            };
                            //            documentDetailsCPDeptor.AccountingHeadId = currentAccountingHeadId;
                            //            documentDetailsCPDeptor.UserInfoId = AccountingHeadUserId;
                            //            AccountingHeadUserId = null;

                            //            documentDetailsCPDeptor.Description =
                            //                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //                "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            //                "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                            //            documentDetailsCPDeptor.DebtorAmount = sellFactor.CarryPrice;
                            //            documentDetailsCPDeptor.CreditorAmount = 0;
                            //            documentDetailsCPDeptor.Order = OrderCarryPriceD++;
                            //            _context.DocumentDetailses.Add(documentDetailsCPDeptor);

                            //            clsSellFactorDocumentDetails SellFactorDocumentDetailsCPDeptor = new clsSellFactorDocumentDetails
                            //            {
                            //                DocumentDetailsId = documentDetailsCPDeptor.ID,
                            //                SellFactorId = SellFactorId
                            //            };
                            //            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCPDeptor);

                            //        }
                            //    }
                            //}
                            /////
                            ///طرف بستانکار
                            //////جمع کل فاکتور بستانکار میشود
                            //long order1 = 1;

                            if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRC"))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRC");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRC").AccountingHeadId;
                            }

                            //currentAccountingHeadId =
                            //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                            //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                            clsDocumentDetails documentDetails_1 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetails_1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails_1.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;
                            documentDetails_1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetails_1.CreditorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                            documentDetails_1.DebtorAmount = 0;
                            documentDetails_1.Order = OrderAllCreditor++;
                            _context.DocumentDetailses.Add(documentDetails_1);

                            clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetails_1 = new clsSellFactorReturnDocumentDetails
                            {
                                DocumentDetailsId = documentDetails_1.ID,
                                SellFactorReturnId = SellFactorReturnId
                            };
                            _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetails_1);


                            ///////////////////
                            ////////////////////
                            ////////////////////
                            ///////////////////////
                            ///////////////////////
                            //////////////////////
                            ///////
                            /////طرف بدهکار
                            ////////جمع کل فاکتور بدهکار میشود

                            if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText);
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ? //"CAHSFCNP") ?
                            //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;

                            clsDocumentDetails documentDetails = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            //documentDetails.AccountingHeadId = currentAccountingHeadId;
                            //documentDetails.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;
                            documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetails.CreditorAmount = 0;
                            documentDetails.DebtorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                            documentDetails.Order = OrderAllDebtor++;
                            _context.DocumentDetailses.Add(documentDetails);

                            clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetails = new clsSellFactorReturnDocumentDetails
                            {
                                DocumentDetailsId = documentDetails.ID,
                                SellFactorReturnId = SellFactorId
                            };
                            _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetails);

                            //////////////////////
                            ///////////////////////
                            ////////////////////////
                            ////////////////////////
                            //////////////////////
                            ///طرف بستانکار
                            //////جمع کل فاکتور بستانکار میشود
                            //چک
                            if (PayingType == "cheque")
                            {
                                if (NewSellFactorForSFReturn.SellFactorChequePapers != null)
                                {
                                    //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بدهکاری ثبت میگردد
                                    foreach (var cheque in NewSellFactorForSFReturn.SellFactorChequePapers)
                                    {

                                        if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText))
                                        {
                                            clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText);
                                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                            AccountingHeadUserId = currentAccountingHead.UserId;
                                        }
                                        else
                                        {
                                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                                        }

                                        //currentAccountingHeadId =
                                        //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                                        //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                                        //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;

                                        clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            //UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review
                                        };
                                        documentDetailsCheque.AccountingHeadId = currentAccountingHeadId;
                                        documentDetailsCheque.UserInfoId = AccountingHeadUserId;
                                        AccountingHeadUserId = null;

                                        documentDetailsCheque.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            "<div><span>" + UserBuyerFullName + "</span></div>" +
                                            "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>" +
                                            "<div><span> چک به سریال " + cheque.SerialNumber + " به مبلغ " + cheque.Value + " تاریخ صدور " + cheque.IssuanceDate + " و تاریخ سررسید " + cheque.DueDate
                                            + " </span></div>";
                                        documentDetailsCheque.CreditorAmount = cheque.Value - dOffOnSellFactor;
                                        documentDetailsCheque.DebtorAmount = 0;
                                        documentDetailsCheque.Order = OrderAllCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsCheque);

                                        clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsCheque = new clsSellFactorReturnDocumentDetails
                                        {
                                            DocumentDetailsId = documentDetailsCheque.ID,
                                            SellFactorReturnId = SellFactorReturnId
                                        };
                                        _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsCheque);

                                        ///موقعی که جزییات سند درج میگردد، بایستی چک هم به جدول چک های دریافتنی جزییات سند اضافه شود
                                        clsDocumentDetailsChequePaperReceived documentDetailsChequePaperReceived = new clsDocumentDetailsChequePaperReceived
                                        {
                                            InsertDateTime = dateTimeNow,
                                            CreatorId = gCurrentId,
                                            IssuanceDate = cheque.IssuanceDate,
                                            DocumentDetailsId = documentDetailsCheque.ID,
                                            Value = cheque.Value,
                                            DueDate = cheque.DueDate,
                                            DocumentDetailsReviewNumber = lngDDReview,
                                            Description = cheque.Description,
                                            OwnerCheque = cheque.OwnerCheque,
                                            AccountNum = cheque.AccountNum,
                                            BackNumber = cheque.BackNumber,
                                            BranchName = cheque.BranchName,
                                            SerialNumber = cheque.SerialNumber,
                                            UserId = cheque.UserId,
                                            BankId = cheque.BankId,
                                        };
                                        _context.DocumentDetailsChequePaperReceiveds.Add(documentDetailsChequePaperReceived);
                                    }
                                }
                            }
                            /////
                            ///حساب های نفد - کارت به کارت - کارت خوان
                            ///
                            else if (PayingType == "cash" || PayingType == "pos" || PayingType == "carttocart")
                            {
                                if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText))
                                {
                                    clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText);
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                                }

                                //currentAccountingHeadId =
                                //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                                //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                                //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                                //بستانکار
                                clsDocumentDetails documentDetailsCash = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsCash.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsCash.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;

                                documentDetailsCash.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span>" + UserBuyerFullName + "</span></div>" +
                                    "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsCash.CreditorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                                documentDetailsCash.DebtorAmount = 0;
                                documentDetailsCash.Order = OrderAllDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsCash);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsCash = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsCash.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsCash);

                                break;
                            }
                            break;
                        }
                    ///ترکیبی
                    case "mixed":
                        {
                            //long order = 1000;
                            ///
                            NewSellFactorForSFReturn = sellFactorForSFReturn;
                            List<clsProductModelStockSellFactor> lstProductModelStockSellFactor = new List<clsProductModelStockSellFactor>();
                            foreach (var item in sellFactorForSFReturn.ProductModelSellFactors)
                            {
                                lstProductModelStockSellFactor.Add(item);
                            }

                            NewSellFactorForSFReturn.ProductModelSellFactors = new List<clsProductModelStockSellFactor>();
                            foreach (var _PMInSFForSFReturn in lstProductModelStockSellFactor)
                            {
                                //bool blnCheckFindPMInSellFactorReturn = false;
                                foreach (var PMInSellFactorReturn in sellFactorReturn.ProductModelSellFactorReturns)
                                {
                                    if (_PMInSFForSFReturn.ID == PMInSellFactorReturn.ProductModelStockSellFactorId)
                                    {
                                        clsProductModelStockSellFactor PMSF = new clsProductModelStockSellFactor
                                        {
                                            SellFactorId = _PMInSFForSFReturn.SellFactorId,
                                            ProductModelStockId = _PMInSFForSFReturn.ProductModelStockId,
                                            Off = _PMInSFForSFReturn.Off,
                                            OffTypeId = _PMInSFForSFReturn.OffTypeId,
                                            SellFactor = _PMInSFForSFReturn.SellFactor,
                                            VisitorPoorsantTypeId = _PMInSFForSFReturn.VisitorPoorsantTypeId,
                                            Count = PMInSellFactorReturn.ReturnCount,
                                            IsWaste = PMInSellFactorReturn.IsWaste,
                                            HasTaxAndToll = _PMInSFForSFReturn.HasTaxAndToll,
                                            ProductModelStock = _PMInSFForSFReturn.ProductModelStock,
                                            OffType = _PMInSFForSFReturn.OffType,
                                            SellPrice = _PMInSFForSFReturn.SellPrice,
                                        };
                                        //PMSF.Count = PMInSellFactorReturn.ReturnCount;
                                        //PMSF.IsWaste = PMInSellFactorReturn.IsWaste;
                                        NewSellFactorForSFReturn.ProductModelSellFactors.Add(PMSF);
                                        break;
                                        //blnCheckFindPMInSellFactorReturn = true;
                                    }

                                    //long remainCount = 0;
                                    //if (PMInSellFactorReturn.ReturnCount != _PMInSFForSFReturn.Count)
                                    //{
                                    //remainCount = _PMInSFForSFReturn.Count - PMInSellFactorReturn.ReturnCount;

                                    //}
                                }

                                //if (!blnCheckFindPMInSellFactorReturn)
                                //{
                                //    clsProductModelStockSellFactor PMSF = _PMInSFForSFReturn;
                                //    NewSellFactorForSFReturn.ProductModelSellFactors.Add(PMSF);
                                //}
                            }
                            foreach (var item in NewSellFactorForSFReturn.ProductModelSellFactors)
                            {
                                strProductFullName = item.ProductModelStock.ProductModel.Product.Name + " - " + item.ProductModelStock.ProductModel.Name;

                                //#region PropertySubPropertyItem
                                //List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto> lstPMSPSIds =
                                //            item.ProductModelStock.ProductModelStockPropertySubProperties == null ?
                                //            new List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto>() :
                                //            item.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto
                                //            {
                                //                PropertyId = xx.PropertySubProperty.PropertyId,
                                //                PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                //                    xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                //                    xx.PropertySubProperty.Property.Name,
                                //                SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                //                    xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                //                    xx.PropertySubProperty.SubProperty.Name,
                                //                InsertDateTime = xx.PropertySubProperty.InsertDateTime
                                //            }).OrderBy(x => x.InsertDateTime).ToList();


                                //string strPS = "";
                                //if (lstPMSPSIds.Count != 0)
                                //{
                                //    List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto> PSIds =
                                //        lstPMSPSIds.Count != 0 ? GetPropertySubPropertyNames1(lstPMSPSIds) : new List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto>();
                                //    if (PSIds.Count != 0)
                                //    {
                                //        foreach (var item1 in PSIds)
                                //        {
                                //            strPS += item1.PropertyName + " : " + item1.SubPropertyNames;
                                //        }
                                //    }
                                //}

                                //decimal dSize = 0;
                                //decimal dWeight = 0;
                                //clsProductModelUnit PMUnit = item.ProductModelStock.ProductModel.ProductModelUnits != null ?
                                //    item.ProductModelStock.ProductModel.ProductModelUnits.FirstOrDefault() : null;
                                //if (PMUnit != null)
                                //{
                                //    clsProductModelUnitSize productModelUnitSize = PMUnit.ProductModelUnitSizes.FirstOrDefault();
                                //    if (productModelUnitSize != null)
                                //    {
                                //        dSize = productModelUnitSize.length != 0 ? productModelUnitSize.length : 1 *
                                //               productModelUnitSize.Width != 0 ? productModelUnitSize.Width : 1 *
                                //               productModelUnitSize.Height != 0 ? productModelUnitSize.Height : 1;

                                //        dWeight = productModelUnitSize.Weight;
                                //    }
                                //}
                                //#endregion


                                #region DocForAllBuyPrice

                                if (item.ProductModelStock.ProductModel.PricingTypeId != null)
                                {
                                    PricingTypeName = item.ProductModelStock.ProductModel.PricingType.Name;
                                }

                                decimal dBuyPriceOnEverProductModel = 0;
                                switch (PricingTypeName.ToUpper())
                                {
                                    case "FIFO":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.FIFOPrice * item.Count;
                                            break;
                                        }
                                    case "LIFO":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.LIFOPrice * item.Count;
                                            break;
                                        }
                                    case "MANUAL":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.ManualPrice * item.Count;
                                            break;
                                        }
                                    case "AVERAGE":
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.AVGPrice * item.Count;
                                            break;
                                        }
                                    default:
                                        {
                                            dBuyPriceOnEverProductModel = item.ProductModelStock.FIFOPrice * item.Count;
                                            break;
                                        }
                                }


                                clsDocumentDetails documentDetailsBuyPrice2 = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow
                                };
                                //بستانکار
                                documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                                //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;

                                documentDetailsBuyPrice2.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                    "<div><span> بهای تمام شده کالای فروش رفته محصول " + strProductFullName + "</span></div>";
                                documentDetailsBuyPrice2.DebtorAmount = 0;
                                documentDetailsBuyPrice2.CreditorAmount = dBuyPriceOnEverProductModel;
                                documentDetailsBuyPrice2.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsBuyPrice2);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsBuyPrice1 = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsBuyPrice2.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsBuyPrice1);

                                //////
                                ///تفصیلی
                                /////

                                //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadBuyPriceId);
                                //AddDetailed(_context, CurrentAH, documentDetailsBuyPrice2, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dAllBuyPriceOfEverProductModel += dBuyPriceOnEverProductModel;
                                #endregion

                                #region WasteStorehouse
                                if (item.IsWaste != null)
                                {
                                    if (item.IsWaste.Value)
                                    {
                                        //سند انبار ضایعات
                                        //ابتدا انبار اصلی بستانکار میشود
                                        //سپس انبار ضایعات بدهکار میشود

                                        clsDocumentDetails documentDetailsBuyPriceCreditor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow
                                        };
                                        documentDetailsBuyPriceCreditor.AccountingHeadId = currentAccountingHeadBuyPriceIdDebtor;
                                        //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                                        //AccountingHeadUserId = null;

                                        documentDetailsBuyPriceCreditor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                            "<div><span> بهای تمام شده کالای فروش رفته محصول " + strProductFullName + "</span></div>";
                                        documentDetailsBuyPriceCreditor.DebtorAmount = 0;
                                        documentDetailsBuyPriceCreditor.CreditorAmount = dBuyPriceOnEverProductModel;
                                        documentDetailsBuyPriceCreditor.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsBuyPriceCreditor);

                                        clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsWasteCreditor = new clsSellFactorReturnDocumentDetails
                                        {
                                            DocumentDetailsId = documentDetailsBuyPriceCreditor.ID,
                                            SellFactorReturnId = SellFactorReturnId
                                        };
                                        _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsWasteCreditor);

                                        ///سپس انبار ضایعات بدهکار میشود
                                        ///
                                        clsDocumentDetails documentDetailsWasteDebtor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow
                                        };
                                        documentDetailsWasteDebtor.AccountingHeadId = currentAccountingHeadWasteStorehouseId;
                                        //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                                        //AccountingHeadUserId = null;

                                        documentDetailsWasteDebtor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                            "<div><span> انبار ضایعات " + strProductFullName + "</span></div>";
                                        documentDetailsWasteDebtor.DebtorAmount = dBuyPriceOnEverProductModel;
                                        documentDetailsWasteDebtor.CreditorAmount = 0;
                                        documentDetailsWasteDebtor.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsWasteDebtor);

                                        clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsWasteDebtor = new clsSellFactorReturnDocumentDetails
                                        {
                                            DocumentDetailsId = documentDetailsWasteDebtor.ID,
                                            SellFactorReturnId = SellFactorReturnId
                                        };
                                        _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsWasteDebtor);

                                    }
                                }
                                #endregion

                                //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                                decimal dPriceOfEverProductModel = item.SellPrice * item.Count;
                                decimal dOffEverProductModel = 0;
                                //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                                if (item.OffType.Name == "%")
                                {

                                    //dPriceOfEverProductModel -= dPriceOfEverProductModel * (item.Off / 100);
                                    //dPriceOfEverProductModel = Math.Round(dPriceOfEverProductModel);
                                    dOffEverProductModel = dPriceOfEverProductModel * (item.Off / 100);
                                }
                                else if (item.OffType.Name.ToLower() == "currency")
                                {
                                    //dPriceOfEverProductModel -= item.Off;
                                    dOffEverProductModel = item.Off;
                                }
                                dOffEverProductModel = Math.Round(dOffEverProductModel);

                                #region DocForOff
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                                //بستانکار
                                clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                documentDetailsOffOnEverPM.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> فروش " + strProductFullName + "</span></div>" +
                                    "<div><span> بابت تخفیف فروش " + item.Count + " " + strProductFullName + " به " + UserBuyerFullName + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsOffOnEverPM.DebtorAmount = 0;
                                documentDetailsOffOnEverPM.CreditorAmount = dOffEverProductModel;
                                documentDetailsOffOnEverPM.Order = OrderOffOnEverPMC++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsOffOnEverPM = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsOffOnEverPM);


                                //////
                                ///تفصیلی روی تخفیف
                                /////
                                //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                //AddDetailed(_context, CurrentAH, documentDetailsOffOnEverPM, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dSumOffOnEverProductModel += dOffEverProductModel;
                                #endregion


                                #region PoorsantVisitor
                                ////پورسانت ویزیتور برایش سند جداگانه ثبت میگردد
                                ///

                                decimal dPriceOfPoorsantVisitor = 0;
                                if (item.VisitorPoorsant != 0)
                                {
                                    if (item.VisitorPoorsantType.Name == "%")
                                    {
                                        dPriceOfPoorsantVisitor = dPriceOfEverProductModel * (item.VisitorPoorsant / 100);
                                        dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                    }
                                    else if (item.VisitorPoorsantType.Name.ToLower() == "currency")
                                    {
                                        dPriceOfPoorsantVisitor = item.VisitorPoorsant;
                                    }
                                    dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                    dSumPoorsantVisitor += dPriceOfPoorsantVisitor;


                                    //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP"))
                                    //{
                                    //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP");
                                    //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    //    AccountingHeadUserId = currentAccountingHead.UserId;
                                    //}
                                    //else
                                    //{
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP").AccountingHeadId;
                                    //}

                                    clsDocumentDetails documentDetailsPoorsantVisitor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    //بستانکار
                                    documentDetailsPoorsantVisitor.AccountingHeadId = currentAccountingHeadId;
                                    //documentDetailsPoorsantVisitor.UserInfoId = AccountingHeadUserId;
                                    //AccountingHeadUserId = null;
                                    documentDetailsPoorsantVisitor.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span>" + UserBuyerFullName + "</span></div>" +
                                    "<div><span> بابت پورسانت ویزیتور روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsPoorsantVisitor.DebtorAmount = 0;
                                    documentDetailsPoorsantVisitor.CreditorAmount = dPriceOfPoorsantVisitor;
                                    documentDetailsPoorsantVisitor.Order = OrderPoorsantVisitor++;
                                    _context.DocumentDetailses.Add(documentDetailsPoorsantVisitor);

                                    clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsPoorsantVisitor = new clsSellFactorReturnDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsPoorsantVisitor.ID,
                                        SellFactorReturnId = SellFactorReturnId
                                    };
                                    _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsPoorsantVisitor);


                                    //////
                                    ///تفصیلی روی تخفیف
                                    /////
                                    //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                    //AddDetailed(_context, CurrentAH, documentDetailsPoorsantVisitor, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                }
                                #endregion

                                //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                                //if (checkDivideCarryPriceBetweenProducts)
                                //{
                                //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                                //}

                                if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRD"))
                                {
                                    clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRD");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRD").AccountingHeadId;
                                }

                                //currentAccountingHeadId =
                                //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?//"CAHSFCPMixedT".ToUpper()) ?
                                //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP".ToUpper()).AccountingHeadId :
                                //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP".ToUpper()).AccountingHeadId;
                                clsDocumentDetails documentDetails = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    //UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetails.AccountingHeadId = currentAccountingHeadId;
                                documentDetails.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                //بدهکار
                                documentDetails.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> فروش " + strProductFullName + "</span></div>" +
                                    "<div><span> بابت فروش " + item.Count + " " + strProductFullName + " از "
                                    + UserBuyerFullName + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetails.DebtorAmount = dPriceOfEverProductModel;
                                documentDetails.CreditorAmount = 0;
                                documentDetails.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetails);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetails = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetails.ID,
                                    SellFactorReturnId = SellFactorId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetails);


                                //////
                                ///تفصیلی 
                                /////
                                //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                //AddDetailed(_context, CurrentAH, documentDetails, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);


                                dAllPriceOfProductModel += dPriceOfEverProductModel;
                                ///بستانکار
                                ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                                if (item.HasTaxAndToll)
                                {
                                    decimal dTaxAndToll = 0;
                                    string AnswerValueTypeName = _context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper()).Answer.Name;
                                    decimal? dToll = _context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                    decimal? dTax = _context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                                    if (AnswerValueTypeName == "%")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dPriceOfEverProductModel * (dToll.Value / 100);
                                        if (dTax != null)
                                            dTaxAndToll += dPriceOfEverProductModel * (dTax.Value / 100);
                                    }
                                    else if (AnswerValueTypeName.ToLower() == "currency")
                                    {
                                        if (dToll != null)
                                            dTaxAndToll += dToll.Value;
                                        if (dTax != null)
                                            dTaxAndToll += dTax.Value;
                                    }
                                    dTaxAndToll = Math.Round(dTaxAndToll);
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                                    clsDocumentDetails documentDetailsTT = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    //بدهکار
                                    documentDetailsTT.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsTT.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> فروش به " + UserBuyerFullName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + strProductFullName + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsTT.DebtorAmount = dTaxAndToll;
                                    documentDetailsTT.CreditorAmount = 0;
                                    documentDetailsTT.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsTT);

                                    clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsTT = new clsSellFactorReturnDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsTT.ID,
                                        SellFactorReturnId = SellFactorReturnId
                                    };
                                    _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsTT);

                                    //////
                                    ///تفصیلی 
                                    /////
                                    //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                    //AddDetailed(_context, CurrentAH, documentDetailsTT, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                    dAllPriceOfProductModel += dTaxAndToll;
                                }
                            }
                            ////AllPoorsantVisitor
                            #region PoorsantVisitor

                            if (dSumPoorsantVisitor != 0)
                            {
                                //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP"))
                                //{
                                //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP");
                                //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                //    AccountingHeadUserId = currentAccountingHead.UserId;
                                //}
                                //else
                                //{
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP").AccountingHeadId;
                                //}

                                clsDocumentDetails documentDetailsVisitorPoorsant = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = VisitorId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                //بدهکار
                                documentDetailsVisitorPoorsant.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsVisitorPoorsant.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;
                                documentDetailsVisitorPoorsant.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> جمع کل پورسانت ویزیتور روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsVisitorPoorsant.DebtorAmount = dSumPoorsantVisitor;
                                documentDetailsVisitorPoorsant.CreditorAmount = 0;
                                documentDetailsVisitorPoorsant.Order = OrderPoorsantVisitor++;
                                _context.DocumentDetailses.Add(documentDetailsVisitorPoorsant);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsVisitorPoorsant = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsVisitorPoorsant.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsVisitorPoorsant);
                            }
                            #endregion

                            #region AllBuyPrice
                            /////
                            ///طرف بدهکار
                            //////جمع کل بهای تمام شده بدهکار میشود
                            ///
                            Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDTPSI").AccountingHeadId;
                            clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                            //documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsBuyPrice.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).Single().Name + "</span></div>" +
                                "<div><span> بهای تمام شده کالاها، برای فاکتور شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetailsBuyPrice.CreditorAmount = 0;
                            documentDetailsBuyPrice.DebtorAmount = dAllBuyPriceOfEverProductModel;
                            documentDetailsBuyPrice.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetailsBuyPrice);

                            clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsBuyPrice = new clsSellFactorReturnDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsBuyPrice.ID,
                                SellFactorReturnId = SellFactorId
                            };
                            _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsBuyPrice);
                            #endregion

                            ////بستانکار

                            #region SumOffOnEverPM
                            ///جمع کل تخفیفات بدهکار میشود
                            ///
                            if (dSumOffOnEverProductModel != 0)
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;
                                clsDocumentDetails documentDetailsAllOffOnEverPM = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsAllOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsAllOffOnEverPM.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت جمع تخفیفات فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsAllOffOnEverPM.DebtorAmount = dSumOffOnEverProductModel;
                                documentDetailsAllOffOnEverPM.CreditorAmount = 0;
                                documentDetailsAllOffOnEverPM.Order = OrderOffOnEverPMC;
                                _context.DocumentDetailses.Add(documentDetailsAllOffOnEverPM);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsOffOnSellFactor = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsAllOffOnEverPM.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsOffOnSellFactor);
                            }
                            #endregion

                            ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                            decimal dOffOnSellFactor = 0;
                            if (NewSellFactorForSFReturn.OffOnSellFactor != 0)
                            {
                                string offOnStoreHouseReceiptTypeName = NewSellFactorForSFReturn.OffOnSellFactorType.Name;
                                if (offOnStoreHouseReceiptTypeName == "%")
                                {
                                    dOffOnSellFactor = dAllPriceOfProductModel * (NewSellFactorForSFReturn.OffOnSellFactor / 100);
                                    dOffOnSellFactor = Math.Round(dOffOnSellFactor);
                                }
                                else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                    dOffOnSellFactor = NewSellFactorForSFReturn.OffOnSellFactor;


                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;



                                //currentAccountingHeadId =
                                //        sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND".ToUpper()) ?
                                //        sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND".ToUpper()).AccountingHeadId :
                                //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND".ToUpper()).AccountingHeadId;
                                clsDocumentDetails documentDetails = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetails.AccountingHeadId = currentAccountingHeadId;
                                //بدهکار
                                documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetails.DebtorAmount = 0;
                                documentDetails.CreditorAmount = dOffOnSellFactor;
                                documentDetails.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetails);

                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetails = new clsSellFactorReturnDocumentDetails
                                {
                                    DocumentDetailsId = documentDetails.ID,
                                    SellFactorReturnId = SellFactorReturnId
                                };
                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetails);
                            }
                            //if (sellFactor.IsCarryPriceByOur)
                            //{
                            //    if (sellFactor.CarryPrice != 0)
                            //    {
                            //        ///بستانکار
                            //        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                            //        if (CarryPriceType.ToLower() == "be calculated separately")
                            //        {

                            //            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC"))
                            //            {
                            //                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC");
                            //                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //                AccountingHeadUserId = currentAccountingHead.UserId;
                            //            }
                            //            else
                            //            {
                            //                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                            //            }

                            //            //currentAccountingHeadId =
                            //            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                            //            //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                            //            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                            //            clsDocumentDetails documentDetails = new clsDocumentDetails
                            //            {
                            //                DocumentId = Document.ID,
                            //                CreatorId = gCurrentId,
                            //                UserInfoId = null,
                            //                InsertDateTime = dateTimeNow,
                            //                Review = lngDDReview,
                            //                //DocumentReviewNumber = Document.review

                            //            };
                            //            documentDetails.AccountingHeadId = currentAccountingHeadId;
                            //            documentDetails.UserInfoId = AccountingHeadUserId;
                            //            AccountingHeadUserId = null;

                            //            documentDetails.Description =
                            //                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //                "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            //                "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                            //            documentDetails.DebtorAmount = 0;
                            //            documentDetails.CreditorAmount = sellFactor.CarryPrice;
                            //            documentDetails.Order = OrderCarryPriceC++;
                            //            _context.DocumentDetailses.Add(documentDetails);

                            //            clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                            //            {
                            //                DocumentDetailsId = documentDetails.ID,
                            //                SellFactorId = SellFactorId
                            //            };
                            //            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

                            //            ///بدهکار
                            //            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD"))
                            //            {
                            //                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD");
                            //                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //                AccountingHeadUserId = currentAccountingHead.UserId;
                            //            }
                            //            else
                            //            {
                            //                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                            //            }

                            //            //currentAccountingHeadId =
                            //            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                            //            //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                            //            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                            //            clsDocumentDetails documentDetailsCPDeptor = new clsDocumentDetails
                            //            {
                            //                DocumentId = Document.ID,
                            //                CreatorId = gCurrentId,
                            //                UserInfoId = null,
                            //                InsertDateTime = dateTimeNow,
                            //                Review = lngDDReview,
                            //                //DocumentReviewNumber = Document.review

                            //            };
                            //            documentDetailsCPDeptor.AccountingHeadId = currentAccountingHeadId;
                            //            documentDetailsCPDeptor.UserInfoId = AccountingHeadUserId;
                            //            AccountingHeadUserId = null;

                            //            documentDetailsCPDeptor.Description =
                            //                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            //                "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            //                "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                            //            documentDetailsCPDeptor.DebtorAmount = sellFactor.CarryPrice;
                            //            documentDetailsCPDeptor.CreditorAmount = 0;
                            //            documentDetailsCPDeptor.Order = OrderCarryPriceD++;
                            //            _context.DocumentDetailses.Add(documentDetailsCPDeptor);

                            //            clsSellFactorDocumentDetails SellFactorDocumentDetailsCPDeptor = new clsSellFactorDocumentDetails
                            //            {
                            //                DocumentDetailsId = documentDetailsCPDeptor.ID,
                            //                SellFactorId = SellFactorId
                            //            };
                            //            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCPDeptor);
                            //        }
                            //    }
                            //}
                            ////////////////////////////////////
                            ///////////////////////////////////
                            ///////////////////////////////////
                            ///////////////////////////////////
                            //////////////////////////////////
                            ///طرف بدهکار
                            //////جمع کل فاکتور بدهکار میشود
                            //long order1 = 1;

                            if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRC"))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRC");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRC").AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                            //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                            clsDocumentDetails documentDetailsAll = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsAll.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsAll.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;
                            //بستانکار
                            documentDetailsAll.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetailsAll.CreditorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                            documentDetailsAll.DebtorAmount = 0;
                            documentDetailsAll.Order = OrderAllCreditor++;
                            _context.DocumentDetailses.Add(documentDetailsAll);

                            clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetailsAll = new clsSellFactorReturnDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsAll.ID,
                                SellFactorReturnId = SellFactorReturnId
                            };
                            _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetailsAll);

                            ///////////////////////////////
                            //////////////////////////////
                            //////////////////////////////////
                            //////////////////////////////////
                            /////////////////////////////////
                            /////
                            ///طرف بستانکار
                            //////جمع کل فاکتور بستانکار میشود
                            ///چون ترکیبی میباشد در چندین رکورد درج میگردد
                            ///
                            decimal dPriceDeptor = 0;
                            if (NewSellFactorForSFReturn.SellFactorPayingTypeMixeds != null)
                            {
                                List<clsSellFactorPayingTypeMixed> lstSellFactorPayingTypeMixed = NewSellFactorForSFReturn.SellFactorPayingTypeMixeds.ToList();
                                string strQuestionAbb = "";
                                foreach (var PayingTypeMixed in lstSellFactorPayingTypeMixed)
                                {
                                    AccountingHeadUserId = null;
                                    string strPayingTypeName = PayingTypeMixed.PayingType.Name.ToLower();
                                    switch (strPayingTypeName)
                                    {
                                        case "debtor":
                                            strQuestionAbb = "CAHSFD";
                                            break;
                                        case "cash":
                                            strQuestionAbb = "CAHSFDPCASHT";
                                            break;
                                        case "pos":
                                            strQuestionAbb = "CAHSFDPPOST";
                                            break;
                                        case "carttocart":
                                            strQuestionAbb = "CAHSFDPSENDCT";
                                            break;
                                        case "cheque":
                                            strQuestionAbb = "CAHSFDPCHEQUET";
                                            break;
                                    }


                                    if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb);
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId;
                                    }


                                    //currentAccountingHeadId = PayingTypeMixed.AccountingHeadSellFactorPayingTypeMixeds.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb) ?
                                    //    PayingTypeMixed.AccountingHeadSellFactorPayingTypeMixeds.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId;

                                    if (strPayingTypeName == "debtor")
                                    {
                                        dPriceDeptor = PayingTypeMixed.ValuePrice;
                                        //clsDocumentDetails documentDetailsD = new clsDocumentDetails
                                        //{
                                        //    DocumentId = Document.ID,
                                        //    CreatorId = gCurrentId,
                                        //    UserInfoId = null,
                                        //    InsertDateTime = dateTimeNow
                                        //};
                                        //documentDetailsD.AccountingHeadId = currentAccountingHeadId;
                                        //documentDetailsD.UserInfoId = AccountingHeadUserId;
                                        //AccountingHeadUserId = null;

                                        //documentDetailsD.Description =
                                        //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        //    "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        //    "<div><span> مبلغ " + PayingTypeMixed.ValuePrice + " بدهکاری </span></div>" +
                                        //    "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                                        //documentDetailsD.CreditorAmount = 0;
                                        //documentDetailsD.DebtorAmount = PayingTypeMixed.ValuePrice;
                                        //documentDetailsD.Order = OrderDebtor++;
                                        //_context.DocumentDetailses.Add(documentDetailsD);

                                        //clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsD.ID,
                                        //    SellFactorId = SellFactorId
                                        //};
                                        //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);
                                    }
                                    if (strPayingTypeName == "cash" || strPayingTypeName == "pos" || strPayingTypeName == "carttocart")
                                    {
                                        clsDocumentDetails documentDetails = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review

                                        };
                                        documentDetails.AccountingHeadId = currentAccountingHeadId;
                                        documentDetails.UserInfoId = AccountingHeadUserId;
                                        AccountingHeadUserId = null;

                                        documentDetails.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            "<div><span>" + UserBuyerFullName + "</span></div>" +
                                            "<div><span> مبلغ " + PayingTypeMixed.ValuePrice + "</span></div>" +
                                            "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                        documentDetails.CreditorAmount = PayingTypeMixed.ValuePrice;
                                        documentDetails.DebtorAmount = 0;
                                        documentDetails.Order = OrderAllCreditor++;
                                        _context.DocumentDetailses.Add(documentDetails);

                                        clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetails = new clsSellFactorReturnDocumentDetails
                                        {
                                            DocumentDetailsId = documentDetails.ID,
                                            SellFactorReturnId = SellFactorReturnId
                                        };
                                        _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetails);
                                    }
                                    //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بدهکاری ثبت میگردد
                                    else if (strPayingTypeName == "cheque")
                                    {
                                        if (PayingTypeMixed.SellFactorPayingTypeMixedChequePapers != null)
                                        {
                                            foreach (var PayingTypeMixedChequePapers in PayingTypeMixed.SellFactorPayingTypeMixedChequePapers)
                                            {
                                                clsDocumentDetails documentDetails = new clsDocumentDetails
                                                {
                                                    DocumentId = Document.ID,
                                                    CreatorId = gCurrentId,
                                                    UserInfoId = null,
                                                    InsertDateTime = dateTimeNow,
                                                    Review = lngDDReview,
                                                    //DocumentReviewNumber = Document.review
                                                };

                                                documentDetails.AccountingHeadId = currentAccountingHeadId;
                                                documentDetails.UserInfoId = AccountingHeadUserId;
                                                AccountingHeadUserId = null;

                                                documentDetails.Description =
                                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                                    "<div><span>" + UserBuyerFullName + "</span></div>" +
                                                    "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>" +
                                                    "<div><span> چک به سریال " + PayingTypeMixedChequePapers.SerialNumber + " به مبلغ " + PayingTypeMixedChequePapers.Value + " تاریخ صدور " + PayingTypeMixedChequePapers.IssuanceDate + " و تاریخ سررسید " + PayingTypeMixedChequePapers.DueDate
                                                    + " </span></div>";
                                                documentDetails.CreditorAmount = PayingTypeMixedChequePapers.Value;
                                                documentDetails.DebtorAmount = 0;
                                                documentDetails.Order = OrderDebtor++;
                                                _context.DocumentDetailses.Add(documentDetails);

                                                clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetails = new clsSellFactorReturnDocumentDetails
                                                {
                                                    DocumentDetailsId = documentDetails.ID,
                                                    SellFactorReturnId = SellFactorReturnId
                                                };
                                                _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetails);

                                                ///موقعی که جزییات سند درج میگردد، بایستی چک هم به جدول چک های دریافتنی جزییات سند اضافه شود
                                                clsDocumentDetailsChequePaperReceived documentDetailsChequePaperReceived = new clsDocumentDetailsChequePaperReceived
                                                {
                                                    InsertDateTime = dateTimeNow,
                                                    CreatorId = gCurrentId,
                                                    IssuanceDate = PayingTypeMixedChequePapers.IssuanceDate,
                                                    DocumentDetailsId = documentDetails.ID,
                                                    Value = PayingTypeMixedChequePapers.Value,
                                                    DueDate = PayingTypeMixedChequePapers.DueDate,
                                                    DocumentDetailsReviewNumber = lngDDReview,
                                                    Description = PayingTypeMixedChequePapers.Description,
                                                    OwnerCheque = PayingTypeMixedChequePapers.OwnerCheque,
                                                    AccountNum = PayingTypeMixedChequePapers.AccountNum,
                                                    BackNumber = PayingTypeMixedChequePapers.BackNumber,
                                                    BranchName = PayingTypeMixedChequePapers.BranchName,
                                                    SerialNumber = PayingTypeMixedChequePapers.SerialNumber,
                                                    UserId = PayingTypeMixedChequePapers.UserId,
                                                    BankId = PayingTypeMixedChequePapers.BankId,
                                                };
                                                _context.DocumentDetailsChequePaperReceiveds.Add(documentDetailsChequePaperReceived);
                                            }
                                        }
                                    }
                                }
                            }

                            ///////
                            /////طرف بدهکار
                            ////////جمع کل فاکتور بدهکار میشود
                            ///
                            ///انتخاب سرفصل حسابها - فاکتور برگشت از فروش - طرف بدهکار - نحوه پرداخت ترکیبی
                            if (NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRDMixedT".ToUpper()))//Choose the AccountingHead - SellFactor Return - Debtor - Mixed Type
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRDMixedT".ToUpper());
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFRDMixedT".ToUpper()).AccountingHeadId;
                            }

                            clsDocumentDetails documentDetails2 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetails2.AccountingHeadId = currentAccountingHeadId;
                            //documentDetails2.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;
                            documentDetails2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserBuyerFullName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetails2.CreditorAmount = 0;
                            documentDetails2.DebtorAmount = dAllPriceOfProductModel - (dOffOnSellFactor + dSumOffOnEverProductModel) - dPriceDeptor;
                            documentDetails2.Order = OrderAllDebtor++;
                            _context.DocumentDetailses.Add(documentDetails2);

                            clsSellFactorReturnDocumentDetails SellFactorReturnDocumentDetails3 = new clsSellFactorReturnDocumentDetails
                            {
                                DocumentDetailsId = documentDetails2.ID,
                                SellFactorReturnId = SellFactorReturnId
                            };
                            _context.SellFactorReturnDocumentDetailses.Add(SellFactorReturnDocumentDetails3);
                            break;
                        }
                    default:
                        break;
                }
            };
            #endregion
        }
    }
}
