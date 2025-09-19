using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.Common.SellFactorReturnAutoDocumenting;

public class SellFactorReturnAutoDocumentingService
{
    public static void SellFactorAutoDocumenting(IDataBaseContext _context, Guid SellFactorReturnId, Guid gCurrentId, DateTime dateTimeNow)
    {
        List<clsAccountingHead> lstAccountingHead = _context.AccountingHeads.ToList();

        var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
        var AllQuestionSetting = _context.QuestionSettings.ToList();

        Guid SellFactorId = new Guid();
        clsSellFactorReturn SellFactorReturn = _context.SellFactorReturns.FirstOrDefault(x => x.ID == SellFactorReturnId);
        if (SellFactorReturn != null)
        {
            SellFactorId = SellFactorReturn.SellFactorId;

            var qry = _context.SellFactors.Include(x => x.ProductModelSellFactors).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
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

            Guid DocumentTypeId = AllBaseInfo
                .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").Select(x => x.ID).FirstOrDefault();

            Guid documentId = Guid.NewGuid();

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

            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefaultForRecieptses = _context.AccountingHeadDefaultForRecieptses.ToList();
            Guid currentAccountingHeadId = new Guid();
            decimal dAllPriceOfProductModel = 0;
            int OrderDebtor = 1;
            int OrderCreditor = 1000;
            //ابتدا کل فاکتور فروش را برگشت میدهیم
            //سپس برای محصولات مانده در فاکتور فروش که برگشت نخورده اند، فاکتور فروش جدید صادر میکنیم

            string CarryPriceType = "be calculated separately";
            if (sellFactorForSFReturn != null)
            {
                Guid SFId = Guid.NewGuid();

                ///طرف بدهکار
                ///کل اقلام موجود در فاکتور فروش بایستی بدهکار شوند
                //long order = 2;
                foreach (var item in sellFactorForSFReturn.ProductModelSellFactors)
                {
                    //برای هر کدام از اقلام موجود در فاکتور فروش در صورت وجود تخفیف بایستی تخفیف کسر شود
                    decimal dPriceOfEverProductModel = item.SellPrice * item.Count;
                    //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                    if (item.Off != 0)
                    {
                        if (item.OffType.Name == "%")
                        {
                            dPriceOfEverProductModel -= dPriceOfEverProductModel * (item.Off / 100);
                            dPriceOfEverProductModel = Math.Round(dPriceOfEverProductModel);
                        }
                        else if (item.OffType.Name.ToLower() == "currency")
                        {
                            dPriceOfEverProductModel -= item.Off;
                        }
                    }

                    //سرفصل، برگشت از فروش - طرف بدهکار 
                    currentAccountingHeadId =
                        sellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSBD") ?
                        sellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSBD").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSBD").AccountingHeadId;

                    clsDocumentDetails documentDetailsdebtor = new clsDocumentDetails
                    {
                        DocumentId = Document.ID,
                        CreatorId = gCurrentId,
                        UserInfoId = null,
                        InsertDateTime = dateTimeNow,
                        Review = lngDDReview,
                    };
                    documentDetailsdebtor.AccountingHeadId = currentAccountingHeadId;
                    documentDetailsdebtor.Description =
                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                        "<div><span> برگشت از فروش " + item.ProductModelStock.ProductModel.Name + "</span></div>" +
                        "<div><span> بابت فروش " + item.Count + " " + item.ProductModelStock.ProductModel.Name + " به " 
                        //+ sellFactorForSFReturn.UserBuyer.FirstName + " " + sellFactorForSFReturn.UserBuyer.LastName + " به شماره " 
                        + sellFactorForSFReturn.Code + "</span></div>";
                    documentDetailsdebtor.DebtorAmount = dPriceOfEverProductModel;
                    documentDetailsdebtor.CreditorAmount = 0;
                    documentDetailsdebtor.Order = OrderCreditor++;
                    _context.DocumentDetailses.Add(documentDetailsdebtor);

                    //clsSellFactorDocumentDetails SellFactorDocumentDetailsDebtor = new clsSellFactorDocumentDetails
                    //{
                    //    DocumentDetailsId = documentDetailsdebtor.ID,
                    //    SellFactorId = SellFactorReturnId
                    //};
                    //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsDebtor);

                    dAllPriceOfProductModel += dPriceOfEverProductModel;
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
                        currentAccountingHeadId =
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;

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
                        "<div><span> برگشت از فروش، فروش به " + sellFactorForSFReturn.UserBuyer.FirstName + " " + sellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                        "<div><span> بابت مالیات و ارزش افزوده محصول " + item.ProductModelStock.ProductModel.Name + " به شماره " + sellFactorForSFReturn.Code + "</span></div>";
                        documentDetailsdebtor.DebtorAmount = dTaxAndToll;///****
                        documentDetailsdebtor.CreditorAmount = 0;
                        documentDetailsdebtor.Order = OrderCreditor++;
                        _context.DocumentDetailses.Add(documentDetailsdebtor);

                        //clsSellFactorDocumentDetails SellFactorDocumentDetailsDebtor1 = new clsSellFactorDocumentDetails
                        //{
                        //    DocumentDetailsId = documentDetailsdebtor.ID,
                        //    SellFactorId = SellFactorReturnId
                        //};
                        //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsDebtor1);

                        dAllPriceOfProductModel += dTaxAndToll;
                    }
                }
                ////بدهکار
                ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                decimal dOffOnSellFactor = 0;
                if (sellFactorForSFReturn.OffOnSellFactor != 0)
                {
                    string offOnStoreHouseReceiptTypeName = sellFactorForSFReturn.OffOnSellFactorType.Name;
                    if (offOnStoreHouseReceiptTypeName == "%")
                    {
                        dOffOnSellFactor = dAllPriceOfProductModel * (sellFactorForSFReturn.OffOnSellFactor / 100);
                        dOffOnSellFactor = Math.Round(dOffOnSellFactor);
                    }
                    else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                        dOffOnSellFactor = sellFactorForSFReturn.OffOnSellFactor;

                    currentAccountingHeadId =
                            sellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                            sellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                    clsDocumentDetails documentDetailsOffOnSellFactor = new clsDocumentDetails
                    {
                        DocumentId = Document.ID,
                        CreatorId = gCurrentId,
                        UserInfoId = null,
                        InsertDateTime = dateTimeNow,
                        Review = lngDDReview,

                    };
                    documentDetailsOffOnSellFactor.AccountingHeadId = currentAccountingHeadId;
                    documentDetailsOffOnSellFactor.Description =
                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                    "<div><span>" + sellFactorForSFReturn.UserBuyer.FirstName + " " + sellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                    "<div><span> برگشت از فروش، بابت تخفیف روی فاکتور فروش به شماره" + sellFactorForSFReturn.Code + "</span></div>";
                    documentDetailsOffOnSellFactor.DebtorAmount = 0;
                    documentDetailsOffOnSellFactor.CreditorAmount = dOffOnSellFactor;
                    documentDetailsOffOnSellFactor.Order = OrderDebtor++;
                    _context.DocumentDetailses.Add(documentDetailsOffOnSellFactor);

                    //clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnSellFactor = new clsSellFactorDocumentDetails
                    //{
                    //    DocumentDetailsId = documentDetailsOffOnSellFactor.ID,
                    //    SellFactorId = SellFactorReturnId
                    //};
                    //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnSellFactor);
                }
                if (sellFactorForSFReturn.IsCarryPriceByOur)
                {
                    if (sellFactorForSFReturn.CarryPrice != 0)
                    {
                        ///بدهکار
                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                        if (CarryPriceType.ToLower() == "be calculated separately")
                        {
                            //هزینه حمل بدهکار میشود
                            currentAccountingHeadId =
                                sellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                                sellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> برگشت از فروش، هزینه حمل فروش به " + sellFactorForSFReturn.UserBuyer.FirstName + " " + sellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت هزینه حمل به شماره " + sellFactorForSFReturn.Code + "</span></div>";
                            documentDetails1.DebtorAmount = sellFactorForSFReturn.CarryPrice;
                            documentDetails1.CreditorAmount = 0;
                            documentDetails1.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetails1);

                            //clsSellFactorDocumentDetails SellFactorDocumentDetails2 = new clsSellFactorDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetails1.ID,
                            //    SellFactorId = SellFactorReturnId
                            //};
                            //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails2);

                            //هزینه حمل بستانکار میشود
                            currentAccountingHeadId =
                                sellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                                sellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                            clsDocumentDetails documentDetails2 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetails2.AccountingHeadId = currentAccountingHeadId;
                            documentDetails2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> برگشت از فروش، هزینه حمل فروش به " + sellFactorForSFReturn.UserBuyer.FirstName + " " + sellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت هزینه حمل به شماره " + sellFactorForSFReturn.Code + "</span></div>";
                            documentDetails2.DebtorAmount = 0;///****
                            documentDetails2.CreditorAmount = sellFactorForSFReturn.CarryPrice;
                            documentDetails2.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetails2);

                            //clsSellFactorDocumentDetails SellFactorDocumentDetails3 = new clsSellFactorDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetails2.ID,
                            //    SellFactorId = SellFactorId
                            //};
                            //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails3);

                            //dAllPriceOfProductModel += sellFactor.CarryPrice;
                        }
                    }
                }
                /////
                ///طرف بستانکار
                //////جمع کل فاکتور بستانکار میشود
                currentAccountingHeadId =
                sellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?
                sellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId :
                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                clsDocumentDetails documentDetails = new clsDocumentDetails
                {
                    DocumentId = Document.ID,
                    CreatorId = gCurrentId,
                    UserInfoId = sellFactorForSFReturn.UserBuyerId,
                    InsertDateTime = dateTimeNow,
                    Review = lngDDReview,
                    //DocumentReviewNumber = Document.review

                };
                documentDetails.AccountingHeadId = currentAccountingHeadId;
                documentDetails.Description =
                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                    //"<div><span>" + sellFactorForSFReturn.UserBuyer.FirstName + " " + sellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                    "<div><span> بابت فروش به شماره " + sellFactorForSFReturn.Code + "</span></div>";
                documentDetails.CreditorAmount = dAllPriceOfProductModel - dOffOnSellFactor;///***
                documentDetails.DebtorAmount = 0;
                documentDetails.Order = OrderDebtor++;
                _context.DocumentDetailses.Add(documentDetails);
            }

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
                string PayingType = sellFactorReturn.SellFactorPayingType.Name.ToLower();
                //برای محصولات داخل فاکتور فروش که در فاکتور برگشت خورده وجود ندارند یا تعداد اقلام محصول متفاوت است مجددا فاکتور فروش جدید صادر میشود
                SellFactorForSFReturnClass NewSellFactorForSFReturn = new SellFactorForSFReturnClass();
                switch (PayingType)
                {
                    ///بدهکار
                    case "debtor":
                        {
                            ///
                            ///طرف بستانکار
                            ///کل اقلام موجود در فاکتور که در فاکتور برگشتی وجود ندارد یا وجود دارد ولی تعدادش کمتر از تعداد کل اقلام محصول است بایستی بستانکار شوند
                            //long order = 2;
                            NewSellFactorForSFReturn = sellFactorForSFReturn;
                            NewSellFactorForSFReturn.ProductModelSellFactors = new List<clsProductModelStockSellFactor>();
                            foreach (var _PMInSFForSFReturn in sellFactorForSFReturn.ProductModelSellFactors)
                            {
                                bool blnCheckFindPMInSellFactorReturn = false;
                                foreach (var PMInSellFactorReturn in sellFactorReturn.ProductModelSellFactorReturns)
                                {
                                    if (_PMInSFForSFReturn.ID == PMInSellFactorReturn.ProductModelStockSellFactorId)
                                    {
                                        blnCheckFindPMInSellFactorReturn = true;
                                    }

                                    long remainCount = 0;
                                    if (PMInSellFactorReturn.ReturnCount != _PMInSFForSFReturn.Count)
                                    {
                                        remainCount = _PMInSFForSFReturn.Count - PMInSellFactorReturn.ReturnCount;
                                        clsProductModelStockSellFactor PMSF = _PMInSFForSFReturn;
                                        PMSF.Count = remainCount;
                                        NewSellFactorForSFReturn.ProductModelSellFactors.Add(PMSF);
                                    }
                                }

                                if (!blnCheckFindPMInSellFactorReturn)
                                {
                                    clsProductModelStockSellFactor PMSF = _PMInSFForSFReturn;
                                    NewSellFactorForSFReturn.ProductModelSellFactors.Add(PMSF);
                                }
                            }
                            //لیست جدید را برای ثبت فاکتور استفاده میکنیم
                            foreach (var item in NewSellFactorForSFReturn.ProductModelSellFactors)
                            {
                                //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                                decimal dPriceOfEverProductModel = item.SellPrice * item.Count;

                                if (item.Off != 0)
                                {
                                    if (item.OffType.Name == "%")
                                    {
                                        dPriceOfEverProductModel -= dPriceOfEverProductModel * (item.Off / 100);
                                        dPriceOfEverProductModel = Math.Round(dPriceOfEverProductModel);
                                    }
                                    else if (item.OffType.Name.ToLower() == "currency")
                                    {
                                        dPriceOfEverProductModel -= item.Off;
                                    }
                                }

                                currentAccountingHeadId =
                                    NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?
                                    NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;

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
                                documentDetailsdebtor.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> فروش " + item.ProductModelStock.ProductModel.Name + "</span></div>" +
                                    "<div><span> بابت فروش " + item.Count + " " + item.ProductModelStock.ProductModel.Name + " به " +
                                   // NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName +
                                    " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsdebtor.DebtorAmount = 0;
                                documentDetailsdebtor.CreditorAmount = dPriceOfEverProductModel;
                                documentDetailsdebtor.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsdebtor);

                                //clsSellFactorDocumentDetails SellFactorDocumentDetailsDebtor = new clsSellFactorDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsdebtor.ID,
                                //    SellFactorId = SellFactorId
                                //};
                                //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsDebtor);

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
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;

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
                                    "<div><span> فروش به " +
                                    //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + item.ProductModelStock.ProductModel.Name + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsdebtor.DebtorAmount = 0;
                                    documentDetailsdebtor.CreditorAmount = dTaxAndToll;
                                    documentDetailsdebtor.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsdebtor);

                                    //clsSellFactorDocumentDetails SellFactorDocumentDetailsDebtor1 = new clsSellFactorDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsdebtor.ID,
                                    //    SellFactorId = SellFactorId
                                    //};
                                    //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsDebtor1);

                                    dAllPriceOfProductModel += dTaxAndToll;
                                }
                            }
                            ////بستانکار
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

                                currentAccountingHeadId =
                                        NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?
                                        NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                                clsDocumentDetails documentDetailsOffOnSellFactor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsOffOnSellFactor.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsOffOnSellFactor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + 
                                //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsOffOnSellFactor.DebtorAmount = dOffOnSellFactor;
                                documentDetailsOffOnSellFactor.CreditorAmount = 0;
                                documentDetailsOffOnSellFactor.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnSellFactor);

                                //clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnSellFactor = new clsSellFactorDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsOffOnSellFactor.ID,
                                //    SellFactorId = SellFactorId
                                //};
                                //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnSellFactor);
                            }
                            if (NewSellFactorForSFReturn.IsCarryPriceByOur)
                            {
                                if (NewSellFactorForSFReturn.CarryPrice != 0)
                                {
                                    ///بستانکار
                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    if (CarryPriceType.ToLower() == "be calculated separately")
                                    {
                                        //هزینه حمل بستانکار میشود
                                        currentAccountingHeadId =
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review

                                        };
                                        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                        documentDetails1.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            //"<div><span> هزینه حمل فروش به " + NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                            "<div><span> بابت هزینه حمل به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                        documentDetails1.DebtorAmount = 0;
                                        documentDetails1.CreditorAmount = NewSellFactorForSFReturn.CarryPrice;
                                        documentDetails1.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetails1);

                                        //clsSellFactorDocumentDetails SellFactorDocumentDetails2 = new clsSellFactorDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetails1.ID,
                                        //    SellFactorId = SellFactorId
                                        //};
                                        //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails2);

                                        //هزینه حمل بدهکار میشود
                                        currentAccountingHeadId =
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                        clsDocumentDetails documentDetails2 = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review

                                        };
                                        documentDetails2.AccountingHeadId = currentAccountingHeadId;
                                        documentDetails2.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            //"<div><span> هزینه حمل فروش به " + NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                            "<div><span> بابت هزینه حمل به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                        documentDetails2.DebtorAmount = NewSellFactorForSFReturn.CarryPrice;
                                        documentDetails2.CreditorAmount = 0;
                                        documentDetails2.Order = OrderDebtor++;
                                        _context.DocumentDetailses.Add(documentDetails2);

                                        //clsSellFactorDocumentDetails SellFactorDocumentDetails3 = new clsSellFactorDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetails2.ID,
                                        //    SellFactorId = SellFactorId
                                        //};
                                        //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails3);

                                        //dAllPriceOfProductModel += sellFactor.CarryPrice;
                                    }
                                }
                            }
                            /////
                            ///طرف بدهکار
                            //////جمع کل فاکتور بدهکار میشود
                            currentAccountingHeadId =
                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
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
                            documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //"<div><span>" + NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetails.CreditorAmount = 0;
                            documentDetails.DebtorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                            documentDetails.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetails);

                            //clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetails.ID,
                            //    SellFactorId = SellFactorId
                            //};
                            //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

                            break;
                        }
                    ///نقد - کارت به کارت - کارت خوان - چک
                    case "cash":
                    case "pos":
                    case "carttocart":
                    case "cheque":
                        {
                            //long order = 4;
                            string strCreditorText = "";
                            string strDeptorText = "";
                            if (PayingType == "cash")
                            {
                                strCreditorText = "CAHSFCPCASHT";
                                strDeptorText = "CAHSFDPCASHT";
                            }
                            else if (PayingType == "pos")
                            {
                                strCreditorText = "CAHSFCPPOST";
                                strDeptorText = "CAHSFDPPOST";
                            }
                            else if (PayingType == "carttocart")
                            {
                                strCreditorText = "CAHSFCPSENDCT";
                                strDeptorText = "CAHSFDPSENDCT";
                            }
                            else if (PayingType == "cheque")
                            {
                                strCreditorText = "CAHSFCPCHEQUET";
                                strDeptorText = "CAHSFDPCHEQUET";
                                //if (sellFactor.SellFactorChequePapers != null)
                                //{
                                //    order += sellFactor.SellFactorChequePapers.Count - 1;
                                //}
                            }
                            ///
                            ///طرف بستانکار
                            ///کل اقلام موجود در فاکتور بایستی بستانکار شوند
                            foreach (var item in NewSellFactorForSFReturn.ProductModelSellFactors)
                            {
                                //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                                decimal dPriceOfEverProductModel = item.SellPrice * item.Count;
                                //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                                if (item.Off != 0)
                                {
                                    if (item.OffType.Name == "%")
                                    {
                                        dPriceOfEverProductModel -= (dPriceOfEverProductModel * item.Off) / 100;
                                        dPriceOfEverProductModel = Math.Round(dPriceOfEverProductModel);
                                    }
                                    else if (item.OffType.Name.ToLower() == "currency")
                                    {
                                        dPriceOfEverProductModel -= item.Off;
                                    }
                                }
                                //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                                //if (checkDivideCarryPriceBetweenProducts)
                                //{
                                //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                                //}

                                currentAccountingHeadId =
                                    NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?
                                    NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                                clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsOff.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsOff.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> فروش " + item.ProductModelStock.ProductModel.Name + "</span></div>" +
                                    "<div><span> بابت فروش " + item.Count + " " + item.ProductModelStock.ProductModel.Name + " به " +
                                    //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName +
                                    " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsOff.DebtorAmount = 0;
                                documentDetailsOff.CreditorAmount = dPriceOfEverProductModel;
                                documentDetailsOff.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsOff);

                                //clsSellFactorDocumentDetails SellFactorDocumentDetailsOff = new clsSellFactorDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsOff.ID,
                                //    SellFactorId = SellFactorId
                                //};
                                //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOff);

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
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;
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
                                    //"<div><span> فروش به " + NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + item.ProductModelStock.ProductModel.Name + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsTT.DebtorAmount = 0;
                                    documentDetailsTT.CreditorAmount = dTaxAndToll;
                                    documentDetailsTT.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsTT);

                                    //clsSellFactorDocumentDetails SellFactorDocumentDetailsTT = new clsSellFactorDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsTT.ID,
                                    //    SellFactorId = SellFactorId
                                    //};
                                    //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsTT);

                                    dAllPriceOfProductModel += dTaxAndToll;
                                }
                            }
                            ////بستانکار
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

                                currentAccountingHeadId =
                                        NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ?
                                        NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;

                                clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsOff.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsOff.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                //"<div><span>" + NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsOff.DebtorAmount = dOffOnSellFactor;
                                documentDetailsOff.CreditorAmount = 0;
                                documentDetailsOff.Order = OrderDebtor++;

                                //clsSellFactorDocumentDetails SellFactorDocumentDetailsOff = new clsSellFactorDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsOff.ID,
                                //    SellFactorId = SellFactorId
                                //};
                                //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOff);

                                _context.DocumentDetailses.Add(documentDetailsOff);
                            }
                            if (NewSellFactorForSFReturn.IsCarryPriceByOur)
                            {
                                if (NewSellFactorForSFReturn.CarryPrice != 0)
                                {
                                    if (CarryPriceType.ToLower() == "be calculated separately")
                                    {
                                        ///بستانکار
                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        currentAccountingHeadId =
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                        clsDocumentDetails documentDetailsCarryPrice = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review

                                        };
                                        documentDetailsCarryPrice.AccountingHeadId = currentAccountingHeadId;
                                        documentDetailsCarryPrice.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            "<div><span> هزینه حمل فروش به " +
                                            //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                            "<div><span> بابت هزینه حمل به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                        documentDetailsCarryPrice.DebtorAmount = 0;
                                        documentDetailsCarryPrice.CreditorAmount = NewSellFactorForSFReturn.CarryPrice;
                                        documentDetailsCarryPrice.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsCarryPrice);

                                        //clsSellFactorDocumentDetails SellFactorDocumentDetailsCarryPrice = new clsSellFactorDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCarryPrice.ID,
                                        //    SellFactorId = SellFactorId
                                        //};
                                        //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCarryPrice);

                                        ///بدهکار
                                        currentAccountingHeadId =
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                        clsDocumentDetails documentDetailsCPDeptor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review

                                        };
                                        documentDetailsCPDeptor.AccountingHeadId = currentAccountingHeadId;
                                        documentDetailsCPDeptor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            "<div><span> هزینه حمل فروش به " +
                                            //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                            "<div><span> بابت هزینه حمل به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                        documentDetailsCPDeptor.DebtorAmount = NewSellFactorForSFReturn.CarryPrice;
                                        documentDetailsCPDeptor.CreditorAmount = 0;
                                        documentDetailsCPDeptor.Order = OrderDebtor++;
                                        _context.DocumentDetailses.Add(documentDetailsCPDeptor);

                                        //clsSellFactorDocumentDetails SellFactorDocumentDetailsCPDeptor = new clsSellFactorDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCPDeptor.ID,
                                        //    SellFactorId = SellFactorId
                                        //};
                                        //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCPDeptor);
                                    }
                                }
                            }
                            /////
                            ///طرف بدهکار
                            //////جمع کل فاکتور بدهکار میشود
                            //long order1 = 1;
                            currentAccountingHeadId =
                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                            clsDocumentDetails documentDetails_1 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetails_1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails_1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" +
                                //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetails_1.CreditorAmount = 0;
                            documentDetails_1.DebtorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                            documentDetails_1.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetails_1);

                            //clsSellFactorDocumentDetails SellFactorDocumentDetails_1 = new clsSellFactorDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetails_1.ID,
                            //    SellFactorId = SellFactorId
                            //};
                            //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails_1);

                            ///////
                            /////طرف بستانکار
                            ////////جمع کل فاکتور بستانکار میشود
                            currentAccountingHeadId =
                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ? //"CAHSFCNP") ?
                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;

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
                            documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + 
                                //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetails.CreditorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                            documentDetails.DebtorAmount = 0;
                            documentDetails.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetails);

                            //clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetails.ID,
                            //    SellFactorId = SellFactorId
                            //};
                            //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);
                            ///طرف بدهکار
                            //////جمع کل فاکتور بدهکار میشود
                            //چک
                            if (PayingType == "cheque")
                            {
                                if (NewSellFactorForSFReturn.SellFactorChequePapers != null)
                                {
                                    //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بدهکاری ثبت میگردد
                                    foreach (var cheque in NewSellFactorForSFReturn.SellFactorChequePapers)
                                    {
                                        currentAccountingHeadId =
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                                        clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review

                                        };
                                        documentDetailsCheque.AccountingHeadId = currentAccountingHeadId;
                                        documentDetailsCheque.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            "<div><span>" + 
                                            //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                            "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>" +
                                            "<div><span> چک به سریال " + cheque.SerialNumber + " به مبلغ " + cheque.Value + " تاریخ صدور " + cheque.IssuanceDate + " و تاریخ سررسید " + cheque.DueDate
                                            + " </span></div>";
                                        documentDetailsCheque.CreditorAmount = 0;
                                        documentDetailsCheque.DebtorAmount = cheque.Value;
                                        documentDetailsCheque.Order = OrderDebtor++;
                                        _context.DocumentDetailses.Add(documentDetailsCheque);

                                        //clsSellFactorDocumentDetails SellFactorDocumentDetailsCheque = new clsSellFactorDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCheque.ID,
                                        //    SellFactorId = SellFactorId
                                        //};
                                        //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCheque);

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

                                currentAccountingHeadId =
                                NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                                NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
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
                                documentDetailsCash.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span>" +
                                    //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                    "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetailsCash.CreditorAmount = 0;
                                documentDetailsCash.DebtorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                                documentDetailsCash.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsCash);

                                //clsSellFactorDocumentDetails SellFactorDocumentDetailsCash = new clsSellFactorDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsCash.ID,
                                //    SellFactorId = SellFactorId
                                //};
                                //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCash);
                                break;
                            }
                            break;
                        }
                    ///ترکیبی
                    case "mixed":
                        {
                            //long order = 1000;
                            ///
                            ///طرف بستانکار
                            ///کل اقلام موجود در فاکتور بایستی بستانکار شوند
                            foreach (var item in NewSellFactorForSFReturn.ProductModelSellFactors)
                            {
                                //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                                decimal dPriceOfEverProductModel = item.SellPrice * item.Count;
                                //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                                if (item.Off != 0)
                                {
                                    if (item.OffType.Name == "%")
                                    {
                                        dPriceOfEverProductModel -= dPriceOfEverProductModel * (item.Off / 100);
                                        dPriceOfEverProductModel = Math.Round(dPriceOfEverProductModel);
                                    }
                                    else if (item.OffType.Name.ToLower() == "currency")
                                    {
                                        dPriceOfEverProductModel -= item.Off;
                                    }
                                }
                                //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                                //if (checkDivideCarryPriceBetweenProducts)
                                //{
                                //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                                //}

                                currentAccountingHeadId =
                                    NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?//"CAHSFCPMixedT".ToUpper()) ?
                                    NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP".ToUpper()).AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP".ToUpper()).AccountingHeadId;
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
                                documentDetails.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> فروش " + item.ProductModelStock.ProductModel.Name + "</span></div>" +
                                    "<div><span> بابت فروش " + item.Count + " " + item.ProductModelStock.ProductModel.Name + " از "
                                    + //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + 
                                    " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetails.DebtorAmount = 0;
                                documentDetails.CreditorAmount = dPriceOfEverProductModel;
                                documentDetails.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetails);

                                //clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetails.ID,
                                //    SellFactorId = SellFactorId
                                //};
                                //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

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
                                    "<div><span> فروش به " + 
                                    //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + item.ProductModelStock.ProductModel.Name + " به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                    documentDetailsTT.DebtorAmount = 0;
                                    documentDetailsTT.CreditorAmount = dTaxAndToll;
                                    documentDetailsTT.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsTT);

                                    //clsSellFactorDocumentDetails SellFactorDocumentDetailsTT = new clsSellFactorDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsTT.ID,
                                    //    SellFactorId = SellFactorId
                                    //};
                                    //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsTT);

                                    dAllPriceOfProductModel += dTaxAndToll;
                                }
                            }
                            ////بدهکار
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

                                currentAccountingHeadId =
                                        NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()) ?
                                        NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()).AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()).AccountingHeadId;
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
                                documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + 
                                //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت تخفیف روی حواله فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                documentDetails.DebtorAmount = dOffOnSellFactor;
                                documentDetails.CreditorAmount = 0;
                                documentDetails.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetails);

                                //clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetails.ID,
                                //    SellFactorId = SellFactorId
                                //};
                                //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);
                            }
                            if (NewSellFactorForSFReturn.IsCarryPriceByOur)
                            {
                                if (NewSellFactorForSFReturn.CarryPrice != 0)
                                {
                                    ///بستانکار
                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    if (CarryPriceType.ToLower() == "be calculated separately")
                                    {
                                        currentAccountingHeadId =
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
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
                                        documentDetails.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            "<div><span> هزینه حمل فروش به " + 
                                            //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                            "<div><span> بابت هزینه حمل به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                        documentDetails.DebtorAmount = 0;
                                        documentDetails.CreditorAmount = NewSellFactorForSFReturn.CarryPrice;
                                        documentDetails.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetails);

                                        //clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetails.ID,
                                        //    SellFactorId = SellFactorId
                                        //};
                                        //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

                                        ///بدهکار
                                        currentAccountingHeadId =
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                        clsDocumentDetails documentDetailsCPDeptor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review

                                        };
                                        documentDetailsCPDeptor.AccountingHeadId = currentAccountingHeadId;
                                        documentDetailsCPDeptor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            "<div><span> هزینه حمل فروش به " + 
                                            //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                            "<div><span> بابت هزینه حمل به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                        documentDetailsCPDeptor.DebtorAmount = NewSellFactorForSFReturn.CarryPrice;
                                        documentDetailsCPDeptor.CreditorAmount = 0;
                                        documentDetailsCPDeptor.Order = OrderDebtor++;
                                        _context.DocumentDetailses.Add(documentDetailsCPDeptor);

                                        //clsSellFactorDocumentDetails SellFactorDocumentDetailsCPDeptor = new clsSellFactorDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCPDeptor.ID,
                                        //    SellFactorId = SellFactorId
                                        //};
                                        //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCPDeptor);
                                    }
                                }
                            }
                            /////
                            ///طرف بدهکار
                            //////جمع کل فاکتور بدهکار میشود
                            //long order1 = 1;
                            currentAccountingHeadId =
                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                            clsDocumentDetails documentDetailsAll = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = NewSellFactorForSFReturn.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsAll.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsAll.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + 
                                //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetailsAll.CreditorAmount = 0;
                            documentDetailsAll.DebtorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                            documentDetailsAll.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetailsAll);

                            //clsSellFactorDocumentDetails SellFactorDocumentDetailsAll = new clsSellFactorDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsAll.ID,
                            //    SellFactorId = SellFactorId
                            //};
                            //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsAll);

                            /////
                            ///طرف بدهکار
                            //////جمع کل فاکتور بدهکار میشود
                            ///چون ترکیبی میباشد در چندین رکورد درج میگردد
                            ///
                            decimal dPriceDeptor = 0;
                            if (NewSellFactorForSFReturn.SellFactorPayingTypeMixeds != null)
                            {
                                List<clsSellFactorPayingTypeMixed> lstSellFactorPayingTypeMixed = NewSellFactorForSFReturn.SellFactorPayingTypeMixeds.ToList();
                                string strQuestionAbb = "";
                                foreach (var PayingTypeMixed in lstSellFactorPayingTypeMixed)
                                {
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

                                    currentAccountingHeadId = PayingTypeMixed.AccountingHeadSellFactorPayingTypeMixeds.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb) ?
                                        PayingTypeMixed.AccountingHeadSellFactorPayingTypeMixeds.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId;

                                    if (strPayingTypeName == "debtor")
                                    {
                                        dPriceDeptor = PayingTypeMixed.ValuePrice;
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

                                        documentDetails.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                            "<div><span>" + 
                                            //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                            "<div><span> مبلغ " + PayingTypeMixed.ValuePrice + "</span></div>" +
                                            "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                                        documentDetails.CreditorAmount = 0;
                                        documentDetails.DebtorAmount = PayingTypeMixed.ValuePrice;
                                        documentDetails.Order = OrderDebtor++;
                                        _context.DocumentDetailses.Add(documentDetails);

                                        //clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetails.ID,
                                        //    SellFactorId = SellFactorId
                                        //};
                                        //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);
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
                                                documentDetails.Description =
                                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                                    "<div><span>" + 
                                                    //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                                    "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>" +
                                                    "<div><span> چک به سریال " + PayingTypeMixedChequePapers.SerialNumber + " به مبلغ " + PayingTypeMixedChequePapers.Value + " تاریخ صدور " + PayingTypeMixedChequePapers.IssuanceDate + " و تاریخ سررسید " + PayingTypeMixedChequePapers.DueDate
                                                    + " </span></div>";
                                                documentDetails.CreditorAmount = 0;
                                                documentDetails.DebtorAmount = PayingTypeMixedChequePapers.Value;
                                                documentDetails.Order = OrderDebtor++;
                                                _context.DocumentDetailses.Add(documentDetails);

                                                //clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                                //{
                                                //    DocumentDetailsId = documentDetails.ID,
                                                //    SellFactorId = SellFactorId
                                                //};
                                                //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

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
                            /////طرف بستانکار
                            ////////جمع کل فاکتور بستانکار میشود
                            currentAccountingHeadId =
                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()) ?//"CAHSFCNP") ?
                            NewSellFactorForSFReturn.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()).AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()).AccountingHeadId;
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
                            documentDetails2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + 
                                //NewSellFactorForSFReturn.UserBuyer.FirstName + " " + NewSellFactorForSFReturn.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + NewSellFactorForSFReturn.Code + "</span></div>";
                            documentDetails2.CreditorAmount = dAllPriceOfProductModel - dOffOnSellFactor - dPriceDeptor;
                            documentDetails2.DebtorAmount = 0;
                            documentDetails2.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetails2);

                            //clsSellFactorDocumentDetails SellFactorDocumentDetails3 = new clsSellFactorDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetails2.ID,
                            //    SellFactorId = SellFactorId
                            //};
                            //_context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails3);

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

