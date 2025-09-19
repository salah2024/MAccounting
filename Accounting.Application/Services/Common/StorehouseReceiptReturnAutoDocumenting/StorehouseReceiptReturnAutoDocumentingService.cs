using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouseReceipt;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using System.Xml.Linq;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

public static class StorehouseReceiptReturnAutoDocumentingService
{
    public static void StorehouseReceiptReturnAutoDocumenting(IDataBaseContext _context, IMapper _mapper, Guid StorehouseReceiptReturnId, Guid gCurrentId, DateTime dateTimeNow)
    {
        List<clsAccountingHead> lstAccountingHead = _context.AccountingHeads.ToList();

        var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
        var AllQuestionSetting = _context.QuestionSettings.ToList();

        clsStoreHouseReceiptReturn storeHouseReceiptReturn = _context.StoreHouseReceiptReturns.Single(x => x.ID == StorehouseReceiptReturnId);
        Guid StoreHouseReceiptId = storeHouseReceiptReturn.StoreHouseReceiptId;

        var qry = _context.StoreHouseReceipts.Include(x => x.ProductModelStoreHouseReceipts).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
            .Where(x => x.ID == StoreHouseReceiptId)
            .Select(x => new StorehouseReceiptForSHRReturnClass
            {
                ID = x.ID,
                Code = x.Code,
                UserInfoId = x.UserInfoId,
                UserInfo = x.UserInfo,
                OffOnStorehouseReceipt = x.OffOnStoreHouseReceipt,
                OffOnStorehouseReceiptTypeId = x.OffOnStoreHouseReceiptTypeId,
                OffOnStorehouseReceiptType = x.OffOnStoreHouseReceiptType,
                OffOnStorehouseReceiptTypeName = x.OffOnStoreHouseReceiptType.Name,
                IsCarryPriceByOur = x.IsCarryPriceByOur,
                carryPriceType = x.carryPriceType,
                CarryPriceTypeId = x.CarryPriceTypeId,
                CarryPrice = x.CarryPrice,
                StorehouseReceiptType = x.StoreHouseReceiptType,
                StorehouseReceiptPayingTypeId = x.StoreHouseReceiptPayingTypeId,
                StorehouseReceiptPayingType = x.StoreHouseReceiptPayingType,
                DocumentNumber = x.DocumentNumber,
                NumOfDoc = x.NumOfDoc,
                ProductModelStorehouseReceipts = x.ProductModelStoreHouseReceipts,
                AccountingHeadStorehouseReceipts = x.AccountingHeadStoreHouseReceipts.ToList(),
                StorehouseReceiptPayingTypeMixeds = x.StoreHouseReceiptPayingTypeMixeds.Select(PT => new clsStoreHouseReceiptPayingTypeMixed
                {
                    PayingType = PT.PayingType,
                    ValuePrice = PT.ValuePrice,
                    NumOfDoc = PT.NumOfDoc,
                    AccountingHeadStoreHouseReceiptPayingTypeMixeds = PT.AccountingHeadStoreHouseReceiptPayingTypeMixeds.ToList(),
                    StoreHouseReceiptPayingTypeMixedChequePapers = PT.StoreHouseReceiptPayingTypeMixedChequePapers.ToList()
                }).ToList(),
                StorehouseReceiptOtherCurrencies = x.StoreHouseReceiptOtherCurrencies.ToList(),
                StorehouseReceiptChequePapers = x.StorehouseReceiptChequePapers.ToList()
            }).AsQueryable();

        StorehouseReceiptForSHRReturnClass StorehouseReceiptForSHRReturn = qry.FirstOrDefault();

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
            Comment = " سند برگشت از خرید به شماره فاکتور خرید " + StorehouseReceiptForSHRReturn.Code + " خرید از "
             + StorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + StorehouseReceiptForSHRReturn.UserInfo.LastName,
            ID = documentId,
            factorType = FactorType.ReturnBack_StoreHouseReceipt,
            RecordId = StorehouseReceiptReturnId,
            CreatorId = gCurrentId,
            Date = dateTimeNow,
            Type = DocumentTypeId,
            IsTemp = false,
            Number = number,
            FactorCode = StorehouseReceiptForSHRReturn.Code,
            InsertDateTime = dateTimeNow
        };
        _context.Documents.Add(Document);

        List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefaultForRecieptses = _context.AccountingHeadDefaultForRecieptses.ToList();
        Guid currentAccountingHeadId = new Guid();
        decimal dAllPriceOfProductModel = 0;
        int OrderDebtor = 1000;
        int OrderCreditor = 1;
        //ابتدا کل فاکتور خرید را برگشت میدهیم
        //سپس برای محصولات مانده در فاکتور خرید که برگشت نخورده اند، فاکتور خرید جدید صادر میکنیم

        string CarryPriceType = "be calculated separately";
        if (StorehouseReceiptForSHRReturn != null)
        {
            Guid SFId = Guid.NewGuid();

            ///طرف بستانکار
            ///کل اقلام موجود در فاکتور خرید بایستی بستانکار شوند
            long order = 2;
            foreach (var item in StorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts)
            {
                //برای هر کدام از اقلام موجود در فاکتور خرید در صورت وجود تخفیف بایستی تخفیف کسر شود
                decimal dPriceOfEverProductModel = item.BuyPrice * item.AllCount;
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

                //سرفصل، برگشت از خرید - طرف بستانکار 
                currentAccountingHeadId =
                    StorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHBBC") ?
                    StorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHBBC").AccountingHeadId :
                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHBBC").AccountingHeadId;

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
                    "<div><span> برگشت از خرید " + item.ProductModel.Name + "</span></div>" +
                    "<div><span> بابت خرید " + item.AllCount + " " + item.ProductModel.Name + " از " + StorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + StorehouseReceiptForSHRReturn.UserInfo.LastName + " به شماره " + StorehouseReceiptForSHRReturn.Code + "</span></div>";
                documentDetailsdebtor.DebtorAmount = 0;
                documentDetailsdebtor.CreditorAmount = dPriceOfEverProductModel;
                documentDetailsdebtor.Order = order++;
                _context.DocumentDetailses.Add(documentDetailsdebtor);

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
                    "<div><span> برگشت از خرید، خرید از "
                    + StorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + StorehouseReceiptForSHRReturn.UserInfo.LastName + "</span></div>" +
                    "<div><span> بابت مالیات و ارزش افزوده محصول " + item.ProductModel.Name + " به شماره " + StorehouseReceiptForSHRReturn.Code + "</span></div>";
                    documentDetailsdebtor.DebtorAmount = 0;///****
                    documentDetailsdebtor.CreditorAmount = dTaxAndToll;
                    documentDetailsdebtor.Order = order++;
                    _context.DocumentDetailses.Add(documentDetailsdebtor);

                    //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsDebtor1 = new clsStorehouseReceiptDocumentDetails
                    //{
                    //    DocumentDetailsId = documentDetailsdebtor.ID,
                    //    StorehouseReceiptId = StorehouseReceiptReturnId
                    //};
                    //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsDebtor1);

                    dAllPriceOfProductModel += dTaxAndToll;
                }
            }
            ////بستانکار
            ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
            decimal dOffOnStorehouseReceipt = 0;
            if (StorehouseReceiptForSHRReturn.OffOnStorehouseReceipt != 0)
            {
                string offOnStoreHouseReceiptTypeName = StorehouseReceiptForSHRReturn.OffOnStorehouseReceiptType.Name;
                if (offOnStoreHouseReceiptTypeName == "%")
                {
                    dOffOnStorehouseReceipt = dAllPriceOfProductModel * (StorehouseReceiptForSHRReturn.OffOnStorehouseReceipt / 100);
                    dOffOnStorehouseReceipt = Math.Round(dOffOnStorehouseReceipt);
                }
                else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                    dOffOnStorehouseReceipt = StorehouseReceiptForSHRReturn.OffOnStorehouseReceipt;

                currentAccountingHeadId =
                        StorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                        StorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                clsDocumentDetails documentDetailsOffOnStorehouseReceipt = new clsDocumentDetails
                {
                    DocumentId = Document.ID,
                    CreatorId = gCurrentId,
                    UserInfoId = null,
                    InsertDateTime = dateTimeNow,
                    Review = lngDDReview,

                };
                documentDetailsOffOnStorehouseReceipt.AccountingHeadId = currentAccountingHeadId;
                documentDetailsOffOnStorehouseReceipt.Description =
                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                "<div><span>" + StorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + StorehouseReceiptForSHRReturn.UserInfo.LastName + "</span></div>" +
                "<div><span> برگشت از خرید، بابت تخفیف روی فاکتور خرید به شماره" + StorehouseReceiptForSHRReturn.Code + "</span></div>";
                documentDetailsOffOnStorehouseReceipt.DebtorAmount = 0;
                documentDetailsOffOnStorehouseReceipt.CreditorAmount = dOffOnStorehouseReceipt;
                documentDetailsOffOnStorehouseReceipt.Order = order++;
                _context.DocumentDetailses.Add(documentDetailsOffOnStorehouseReceipt);

                //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnStorehouseReceipt = new clsStorehouseReceiptDocumentDetails
                //{
                //    DocumentDetailsId = documentDetailsOffOnStorehouseReceipt.ID,
                //    StorehouseReceiptId = StorehouseReceiptReturnId
                //};
                //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnStorehouseReceipt);
            }
            if (StorehouseReceiptForSHRReturn.IsCarryPriceByOur != null)
            {
                if (StorehouseReceiptForSHRReturn.IsCarryPriceByOur.Value)
                {
                    //چون مقدار نحوه هزینه حمل در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                    //نحوه هزینه حمل برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                    //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                    //carryPriceType
                    //نال برگشت میدهد
                    //storeHouseReceipt.carryPriceType.Name
                    clsBaseInfo BaseInfoCarryPriceType = _context.BaseInfos.FirstOrDefault(/*x => x.ID == StorehouseReceiptForSHRReturn.CarryPriceTypeId*/);
                    CarryPriceType = BaseInfoCarryPriceType == null ? "" : BaseInfoCarryPriceType.Name;
                    //string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                    ///بستانکار
                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                    if (CarryPriceType.ToLower() == "be calculated separately")
                    {
                        currentAccountingHeadId =
                            StorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                            StorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = StorehouseReceiptForSHRReturn.UserInfoId,
                        };
                        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                        documentDetails1.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span> هزینه حمل خرید از " + StorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + StorehouseReceiptForSHRReturn.UserInfo.LastName + "</span></div>" +
                            "<div><span> بابت هزینه حمل به شماره " + StorehouseReceiptForSHRReturn.Code + "</span></div>";
                        documentDetails1.DebtorAmount = 0;
                        documentDetails1.CreditorAmount = StorehouseReceiptForSHRReturn.CarryPrice;
                        documentDetails1.Order = order;
                        _context.DocumentDetailses.Add(documentDetails1);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails1.ID,
                            StorehouseReceiptId = StorehouseReceiptForSHRReturn.ID
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                        dAllPriceOfProductModel += StorehouseReceiptForSHRReturn.CarryPrice;
                    }
                }
            }
            /////
            ///طرف بدهکار
            //////جمع کل فاکتور بدهکار میشود
            currentAccountingHeadId =
            StorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
            StorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
            clsDocumentDetails documentDetails = new clsDocumentDetails
            {
                DocumentId = Document.ID,
                CreatorId = gCurrentId,
                UserInfoId = StorehouseReceiptForSHRReturn.UserInfoId,
                InsertDateTime = dateTimeNow,
                Review = lngDDReview,
                //DocumentReviewNumber = Document.review

            };
            documentDetails.AccountingHeadId = currentAccountingHeadId;
            documentDetails.Description =
                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                "<div><span>" +
                StorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + StorehouseReceiptForSHRReturn.UserInfo.LastName + "</span></div>" +
                "<div><span> بابت خرید به شماره " + StorehouseReceiptForSHRReturn.Code + "</span></div>";
            documentDetails.CreditorAmount = 0;///***
            documentDetails.DebtorAmount = dAllPriceOfProductModel;
            documentDetails.Order = 1;
            _context.DocumentDetailses.Add(documentDetails);
        }

        #region NewFactor



        number++;
        //long lngNewDDReview = 1;

        clsDocument NewDocument = new clsDocument
        {
            Comment = " سند جدید، خرید به شماره فاکتور " + StorehouseReceiptForSHRReturn.Code + " خرید از "
             + StorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + StorehouseReceiptForSHRReturn.UserInfo.LastName,
            //ID = documentId,
            factorType = FactorType.ReturnBack_StoreHouseReceipt,
            RecordId = StorehouseReceiptReturnId,
            CreatorId = gCurrentId,
            Date = dateTimeNow,
            Type = DocumentTypeId,
            IsTemp = false,
            Number = number,
            FactorCode = StorehouseReceiptForSHRReturn.Code,
            InsertDateTime = dateTimeNow
        };
        _context.Documents.Add(NewDocument);

        dAllPriceOfProductModel = 0;
        var qrySRReturn = _context.StoreHouseReceiptReturns.Include(x => x.productModelStoreHouseReceiptReturns)
            .Where(x => x.ID == StorehouseReceiptReturnId)
            .Select(x => new StorehouseReceiptReturnClass
            {
                ID = x.ID,
                Code = x.storeHouseReceipt.Code,
                UserInfoId = x.storeHouseReceipt.UserInfoId,
                UserInfo = x.storeHouseReceipt.UserInfo,
                OffOnStorehouseReceipt = x.storeHouseReceipt.OffOnStoreHouseReceipt,
                OffOnStorehouseReceiptTypeId = x.storeHouseReceipt.OffOnStoreHouseReceiptTypeId,
                OffOnStorehouseReceiptType = x.storeHouseReceipt.OffOnStoreHouseReceiptType,
                OffOnStorehouseReceiptTypeName = x.storeHouseReceipt.OffOnStoreHouseReceiptType.Name,
                IsCarryPriceByOur = x.storeHouseReceipt.IsCarryPriceByOur,
                carryPriceType = x.storeHouseReceipt.carryPriceType,
                CarryPriceTypeId = x.storeHouseReceipt.CarryPriceTypeId,
                CarryPrice = x.storeHouseReceipt.CarryPrice,
                StorehouseReceiptType = x.storeHouseReceipt.StoreHouseReceiptType,
                StorehouseReceiptPayingTypeId = x.storeHouseReceipt.StoreHouseReceiptPayingTypeId,
                StorehouseReceiptPayingType = x.storeHouseReceipt.StoreHouseReceiptPayingType,
                DocumentNumber = x.storeHouseReceipt.DocumentNumber,
                NumOfDoc = x.storeHouseReceipt.NumOfDoc,
                ProductModelStorehouseReceiptReturns = x.productModelStoreHouseReceiptReturns,
                AccountingHeadStorehouseReceipts = x.storeHouseReceipt.AccountingHeadStoreHouseReceipts.ToList(),
                StorehouseReceiptPayingTypeMixeds = x.storeHouseReceipt.StoreHouseReceiptPayingTypeMixeds
                .Select(PT => new clsStoreHouseReceiptPayingTypeMixed
                {
                    PayingType = PT.PayingType,
                    ValuePrice = PT.ValuePrice,
                    NumOfDoc = PT.NumOfDoc,
                    AccountingHeadStoreHouseReceiptPayingTypeMixeds = PT.AccountingHeadStoreHouseReceiptPayingTypeMixeds.ToList(),
                    StoreHouseReceiptPayingTypeMixedChequePapers = PT.StoreHouseReceiptPayingTypeMixedChequePapers.ToList()
                }).ToList(),
                StorehouseReceiptOtherCurrencies = x.storeHouseReceipt.StoreHouseReceiptOtherCurrencies.ToList(),
                StorehouseReceiptChequePapers = x.storeHouseReceipt.StorehouseReceiptChequePapers.ToList()
            }).AsQueryable();

        StorehouseReceiptReturnClass StorehouseReceiptReturn = qrySRReturn.FirstOrDefault();
        if (StorehouseReceiptReturn != null)
        {
            bool checkDivideCarryPriceBetweenProducts = false;
            if (StorehouseReceiptReturn.IsCarryPriceByOur!=null)
            {
            if (StorehouseReceiptReturn.IsCarryPriceByOur.Value)
            {
                //چون مقدار نحوه هزینه حمل در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                //نحوه هزینه حمل برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                //carryPriceType
                //نال برگشت میدهد
                //storeHouseReceipt.carryPriceType.Name
                clsBaseInfo BaseInfoCarryPriceType = _context.BaseInfos.FirstOrDefault(x => x.ID == StorehouseReceiptReturn.CarryPriceTypeId);
                CarryPriceType = BaseInfoCarryPriceType == null ? "" : BaseInfoCarryPriceType.Name;
                //string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                ///در صورتی که سند حسابداری هزینه حمل بصورت جدا ثبت نگردد و هزینه حمل در بین محصولات فاکتور تقسیم گردد
                if (CarryPriceType.ToLower() == "divide between products" || CarryPriceType == "")
                {
                    checkDivideCarryPriceBetweenProducts = true;
                    //        long AllProductCountInSHR = 0;
                    //        ///کل اقلام موجود در فاکتور جمع میگردد تا هزینه حمل هر کدام از محصولات بدست آید
                    //        foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
                    //        {
                    //            AllProductCountInSHR += item.AllCount;
                    //        }
                    //        dCarryPriceOffOnePM = storeHouseReceipt.CarryPrice / AllProductCountInSHR;
                }
            }
            }

            string PayingType = StorehouseReceiptReturn.StorehouseReceiptPayingType.Name.ToLower();
            //برای محصولات داخل فاکتور خرید که در فاکتور برگشت خورده وجود ندارند یا تعداد اقلام محصول متفاوت است مجددا فاکتور خرید جدید صادر میشود
            NewStorehouseReceiptForSHRReturnClass NewStorehouseReceiptForSHRReturn = new NewStorehouseReceiptForSHRReturnClass();
            switch (PayingType)
            {
                ///بستانکار
                case "creditor":
                    {
                        ///
                        ///طرف بدهکار
                        ///کل اقلام موجود در فاکتور که در فاکتور برگشتی وجود ندارد یا وجود دارد ولی تعدادش کمتر از تعداد کل اقلام محصول است بایستی بدهکار شوند
                        long order = 2;
                        NewStorehouseReceiptForSHRReturn = _mapper.Map<NewStorehouseReceiptForSHRReturnClass>(StorehouseReceiptForSHRReturn);
                        NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts = new List<clsProductModelStoreHouseReceipt>();
                        foreach (var _PMInSFForSFReturn in StorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts)
                        {
                            bool blnCheckFindPMInStorehouseReceiptReturn = false;
                            foreach (var PMInStorehouseReceiptReturn in StorehouseReceiptReturn.ProductModelStorehouseReceiptReturns)
                            {
                                if (_PMInSFForSFReturn.ID == PMInStorehouseReceiptReturn.ProductModelStoreHouseReceiptId)
                                {
                                    blnCheckFindPMInStorehouseReceiptReturn = true;
                                }

                                if (blnCheckFindPMInStorehouseReceiptReturn)
                                {
                                    long remainCount = 0;
                                    if (PMInStorehouseReceiptReturn.ReturnCount != _PMInSFForSFReturn.AllCount)
                                    {
                                        remainCount = _PMInSFForSFReturn.AllCount - PMInStorehouseReceiptReturn.ReturnCount;
                                        clsProductModelStoreHouseReceipt PMSF = _PMInSFForSFReturn;
                                        PMSF.AllCount = remainCount;
                                        NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts.Add(PMSF);
                                    }
                                    break;
                                }
                            }

                            if (!blnCheckFindPMInStorehouseReceiptReturn)
                            {
                                clsProductModelStoreHouseReceipt PMSF = _PMInSFForSFReturn;
                                NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts.Add(PMSF);
                            }
                        }

                        //لیست جدید را برای ثبت فاکتور استفاده میکنیم
                        foreach (var item in NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts)
                        {
                            decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                            decimal dPriceOfEverProductModel = item.BuyPrice * item.AllCount;
                            decimal dPriceOfEverProductModelWithoutCarryPrice = 0;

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

                            dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                            if (checkDivideCarryPriceBetweenProducts)
                            {
                                dPriceOfEverProductModel += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            }


                            currentAccountingHeadId =
                                NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                                NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;

                            clsDocumentDetails documentDetailsdebtor = new clsDocumentDetails
                            {
                                DocumentId = NewDocument.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetailsdebtor.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsdebtor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید " + item.ProductModel.Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + item.ProductModel.Name + " به " + NewStorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + NewStorehouseReceiptForSHRReturn.UserInfo.LastName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                            documentDetailsdebtor.DebtorAmount = dPriceOfEverProductModel;
                            documentDetailsdebtor.CreditorAmount = 0;
                            documentDetailsdebtor.Order = order++;
                            _context.DocumentDetailses.Add(documentDetailsdebtor);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsDebtor = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsdebtor.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsDebtor);

                            dAllPriceOfProductModel += dPriceOfEverProductModel;
                            ///بدهکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                //چون مقدار مالیات در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                                //مالیات برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                                //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                                //TaxAndTollType
                                //نال برگشت میدهد
                                //item.TaxAndTollType.Name
                                clsBaseInfo BaseInfoTaxAndTollType = _context.BaseInfos.FirstOrDefault(x => x.ID == item.TaxAndTollTypeId);
                                string AnswerValueTypeName = BaseInfoTaxAndTollType == null ? "%" : BaseInfoTaxAndTollType.Name;

                                //string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
                                decimal? dToll = item.TollValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                decimal? dTax = item.TaxValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                                if (AnswerValueTypeName == "%")
                                {
                                    if (dToll != null)
                                        dTaxAndToll += dPriceOfEverProductModelWithoutCarryPrice * (dToll.Value / 100);
                                    if (dTax != null)
                                        dTaxAndToll += dPriceOfEverProductModelWithoutCarryPrice * (dTax.Value / 100);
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
                                    DocumentId = NewDocument.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsdebtor.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsdebtor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید به " + NewStorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + NewStorehouseReceiptForSHRReturn.UserInfo.LastName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + item.ProductModel.Name + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                documentDetailsdebtor.DebtorAmount = dTaxAndToll;
                                documentDetailsdebtor.CreditorAmount = 0;
                                documentDetailsdebtor.Order = order++;
                                _context.DocumentDetailses.Add(documentDetailsdebtor);

                                //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsDebtor1 = new clsStorehouseReceiptDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsdebtor.ID,
                                //    StorehouseReceiptId = StorehouseReceiptId
                                //};
                                //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsDebtor1);

                                dAllPriceOfProductModel += dTaxAndToll;
                            }
                        }
                        ////بدهکار
                        ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                        decimal dOffOnStorehouseReceipt = 0;
                        if (NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceipt != 0)
                        {
                            decimal dOffOnStoreHouseReceipt = 0;

                            //چون مقدار نوع تخفیف در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                            //نوع تخفیف برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                            //OffOnStoreHouseReceiptType
                            //نال برگشت میدهد
                            //storeHouseReceipt.OffOnStoreHouseReceiptType.Name
                            clsBaseInfo BaseInfoOffOnStoreHouseReceiptType = _context.BaseInfos.FirstOrDefault(x => x.ID == StorehouseReceiptReturn.OffOnStorehouseReceiptTypeId);
                            string offOnStoreHouseReceiptTypeName = BaseInfoOffOnStoreHouseReceiptType == null ? "%" : BaseInfoOffOnStoreHouseReceiptType.Name;
                            //string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                                dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (StorehouseReceiptReturn.OffOnStorehouseReceipt / 100);
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnStoreHouseReceipt = StorehouseReceiptReturn.OffOnStorehouseReceipt;

                            currentAccountingHeadId =
                                    StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                                    StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            {
                                DocumentId = NewDocument.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = StorehouseReceiptReturn.UserInfoId,
                            };
                            documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails1.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + NewStorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + NewStorehouseReceiptForSHRReturn.UserInfo.LastName + "</span></div>" +
                            "<div><span> بابت تخفیف روی حواله خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                            documentDetails1.DebtorAmount = dOffOnStoreHouseReceipt;
                            documentDetails1.CreditorAmount = 0;
                            documentDetails1.Order = order++;
                            _context.DocumentDetailses.Add(documentDetails1);


                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnStorehouseReceipt = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsOffOnStorehouseReceipt.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnStorehouseReceipt);
                        }
                        if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur)
                        {
                            //چون مقدار نحوه هزینه حمل در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                            //نحوه هزینه حمل برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                            //carryPriceType
                            //نال برگشت میدهد
                            //storeHouseReceipt.carryPriceType.Name
                            clsBaseInfo BaseInfoCarryPriceType = _context.BaseInfos.FirstOrDefault(x => x.ID == StorehouseReceiptReturn.CarryPriceTypeId);
                            CarryPriceType = BaseInfoCarryPriceType == null ? "" : BaseInfoCarryPriceType.Name;
                            //string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                            ///بدهکار
                            ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                            if (CarryPriceType.ToLower() == "be calculated separately")
                            {
                                currentAccountingHeadId =
                                    StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                    StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                {
                                    DocumentId = NewDocument.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = StorehouseReceiptReturn.UserInfoId,
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                documentDetails1.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> هزینه حمل خرید از " + NewStorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + NewStorehouseReceiptForSHRReturn.UserInfo.LastName + "</span></div>" +
                                    "<div><span> بابت هزینه حمل به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                                documentDetails1.DebtorAmount = StorehouseReceiptReturn.CarryPrice;
                                documentDetails1.CreditorAmount = 0;
                                documentDetails1.Order = order;
                                _context.DocumentDetailses.Add(documentDetails1);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetails1.ID,
                                    StorehouseReceiptId = StorehouseReceiptReturn.ID
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                                dAllPriceOfProductModel += StorehouseReceiptReturn.CarryPrice;
                            }
                        }
                        /////
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        currentAccountingHeadId =
                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = NewDocument.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = StorehouseReceiptReturn.UserInfoId,
                        };
                        documentDetails.AccountingHeadId = currentAccountingHeadId;
                        documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + NewStorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + NewStorehouseReceiptForSHRReturn.UserInfo.LastName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                        documentDetails.CreditorAmount = dAllPriceOfProductModel;
                        documentDetails.DebtorAmount = 0;
                        documentDetails.Order = 1;
                        _context.DocumentDetailses.Add(documentDetails);

                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails = new clsStorehouseReceiptDocumentDetails
                        //{
                        //    DocumentDetailsId = documentDetails.ID,
                        //    StorehouseReceiptId = StorehouseReceiptId
                        //};
                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails);

                        break;
                    }
                ///نقد - کارت به کارت - کارت خوان - چک
                case "cash":
                case "pos":
                case "carttocart":
                case "cheque":
                    {
                        long order = 4;
                        string strCreditorText = "";
                        string strDeptorText = "";
                        if (PayingType == "cash")
                        {
                            strCreditorText = "CAHSRCPCASHT";
                            strDeptorText = "CAHSRDPCASHT";
                        }
                        else if (PayingType == "pos")
                        {
                            strCreditorText = "CAHSRCPPOST";
                            strDeptorText = "CAHSRDPPOST";
                        }
                        else if (PayingType == "carttocart")
                        {
                            strCreditorText = "CAHSRCPSENDCT";
                            strDeptorText = "CAHSRDPSENDCT";
                        }
                        else if (PayingType == "cheque")
                        {
                            strCreditorText = "CAHSRCPCHEQUET";
                            strDeptorText = "CAHSRDPCHEQUET";
                            if (StorehouseReceiptReturn.StorehouseReceiptChequePapers != null)
                            {
                                order += StorehouseReceiptReturn.StorehouseReceiptChequePapers.Count - 1;
                            }
                        }
                        string UserFullName = NewStorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + NewStorehouseReceiptForSHRReturn.UserInfo.LastName;
                        ///
                        ///طرف بدهکار
                        ///کل اقلام موجود در فاکتور بایستی بدهکار شوند
                        foreach (var item in NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts)
                        {
                            decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            string ProductName = item.ProductModel.Product.Name;
                            string ProductModelName = item.ProductModel.Name;
                            string PAndPM_Name = ProductName + " - " + ProductModelName;
                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                            decimal dPriceOfEverProductModel = item.BuyPrice * item.AllCount;
                            decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                            if (item.Off != 0)
                            {
                                //چون مقدار نوع تخفیف در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                                //نوع تخفیف برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                                //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                                //OffType
                                //نال برگشت میدهد
                                //storeHouseReceipt.OffType.Name
                                clsBaseInfo BaseInfoOffType = _context.BaseInfos.FirstOrDefault(x => x.ID == item.OffTypeId);
                                string offTypeName = BaseInfoOffType == null ? "%" : BaseInfoOffType.Name;

                                if (offTypeName == "%")
                                {
                                    dPriceOfEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                }
                                else if (offTypeName.ToLower() == "currency")
                                {
                                    dPriceOfEverProductModel -= item.Off;
                                }
                            }
                            dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                            if (checkDivideCarryPriceBetweenProducts)
                            {
                                dPriceOfEverProductModel += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            }

                            currentAccountingHeadId =
                                StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                                StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                            clsDocumentDetails documentDetailsTaxAndToll1 = new clsDocumentDetails
                            {
                                DocumentId = NewDocument.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = StorehouseReceiptReturn.UserInfoId,
                            };
                            documentDetailsTaxAndToll1.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsTaxAndToll1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید " + item.ProductModel.Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                            documentDetailsTaxAndToll1.DebtorAmount = dPriceOfEverProductModel;
                            documentDetailsTaxAndToll1.CreditorAmount = 0;
                            documentDetailsTaxAndToll1.Order = order++;
                            _context.DocumentDetailses.Add(documentDetailsTaxAndToll1);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll1 = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsTaxAndToll1.ID,
                                StorehouseReceiptId = StorehouseReceiptReturn.ID
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsTaxAndToll1);

                            dAllPriceOfProductModel += dPriceOfEverProductModel;
                            ///بدهکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                //چون مقدار مالیات در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                                //مالیات برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                                //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                                //TaxAndTollType
                                //نال برگشت میدهد
                                //item.TaxAndTollType.Name
                                clsBaseInfo BaseInfoTaxAndTollType = _context.BaseInfos.FirstOrDefault(x => x.ID == item.TaxAndTollTypeId);
                                string AnswerValueTypeName = BaseInfoTaxAndTollType == null ? "%" : BaseInfoTaxAndTollType.Name;
                                //string AnswerValueTypeName = item.TaxAndTollType.Name;//_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper()).AnswerValueType.Name;
                                decimal? dToll = item.TollValue;//_context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                decimal? dTax = item.TaxValue;//_context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                                if (AnswerValueTypeName == "%")
                                {
                                    if (dToll != null)
                                        dTaxAndToll += dPriceOfEverProductModelWithoutCarryPrice * (dToll.Value / 100);
                                    if (dTax != null)
                                        dTaxAndToll += dPriceOfEverProductModelWithoutCarryPrice * (dTax.Value / 100);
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
                                clsDocumentDetails documentDetailsTaxAndToll = new clsDocumentDetails
                                {
                                    DocumentId = NewDocument.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = StorehouseReceiptReturn.UserInfoId,
                                };
                                documentDetailsTaxAndToll.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsTaxAndToll.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید از " + UserFullName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                                documentDetailsTaxAndToll.DebtorAmount = dTaxAndToll;
                                documentDetailsTaxAndToll.CreditorAmount = 0;
                                documentDetailsTaxAndToll.Order = order++;
                                _context.DocumentDetailses.Add(documentDetailsTaxAndToll);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsTaxAndToll.ID,
                                    StorehouseReceiptId = StorehouseReceiptReturn.ID
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsTaxAndToll);

                                dAllPriceOfProductModel += dTaxAndToll;
                            }
                        }
                        ////بدهکار
                        ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                        if (StorehouseReceiptReturn.OffOnStorehouseReceipt != 0)
                        {
                            decimal dOffOnStoreHouseReceipt = 0;

                            //چون مقدار نوع تخفیف در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                            //نوع تخفیف برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                            //OffOnStoreHouseReceiptType
                            //نال برگشت میدهد
                            //storeHouseReceipt.OffOnStoreHouseReceiptType.Name
                            clsBaseInfo BaseInfoOffOnStoreHouseReceiptType = _context.BaseInfos.FirstOrDefault(x => x.ID == StorehouseReceiptReturn.OffOnStorehouseReceiptTypeId);
                            string offOnStoreHouseReceiptTypeName = BaseInfoOffOnStoreHouseReceiptType == null ? "%" : BaseInfoOffOnStoreHouseReceiptType.Name;

                            //string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                                dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (StorehouseReceiptReturn.OffOnStorehouseReceipt / 100);
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnStoreHouseReceipt = StorehouseReceiptReturn.OffOnStorehouseReceipt;

                            currentAccountingHeadId =
                                    StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                                    StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                            clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                            {
                                DocumentId = NewDocument.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = StorehouseReceiptReturn.UserInfoId,
                            };
                            documentDetailsOff.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOff.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت تخفیف روی حواله خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                            documentDetailsOff.DebtorAmount = dOffOnStoreHouseReceipt;
                            documentDetailsOff.CreditorAmount = 0;
                            documentDetailsOff.Order = order++;
                            _context.DocumentDetailses.Add(documentDetailsOff);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOff = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOff.ID,
                                StorehouseReceiptId = StorehouseReceiptReturn.ID
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOff);
                        }
                        if (StorehouseReceiptReturn.IsCarryPriceByOur != null)
                        {
                            if (StorehouseReceiptReturn.IsCarryPriceByOur.Value)
                            {
                                //چون مقدار نحوه هزینه حمل در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                                //نحوه هزینه حمل برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                                //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                                //carryPriceType
                                //نال برگشت میدهد
                                //storeHouseReceipt.carryPriceType.Name
                                clsBaseInfo BaseInfoCarryPriceType = _context.BaseInfos.FirstOrDefault(x => x.ID == StorehouseReceiptReturn.CarryPriceTypeId);
                                CarryPriceType = BaseInfoCarryPriceType == null ? "" : BaseInfoCarryPriceType.Name;
                                //string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                ///بدهکار
                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                if (CarryPriceType.ToLower() == "be calculated separately")
                                {
                                    currentAccountingHeadId =
                                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                    clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                    {
                                        DocumentId = NewDocument.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = StorehouseReceiptReturn.UserInfoId,
                                    };
                                    documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCarry.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                                    documentDetailsCarry.DebtorAmount = StorehouseReceiptReturn.CarryPrice;
                                    documentDetailsCarry.CreditorAmount = 0;
                                    documentDetailsCarry.Order = order;
                                    _context.DocumentDetailses.Add(documentDetailsCarry);

                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCarry.ID,
                                        StorehouseReceiptId = StorehouseReceiptReturn.ID
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                    dAllPriceOfProductModel += StorehouseReceiptReturn.CarryPrice;
                                }
                            }
                        }
                        /////
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        long order1 = 1;
                        currentAccountingHeadId =
                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        {
                            DocumentId = NewDocument.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = StorehouseReceiptReturn.UserInfoId,
                        };
                        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                        documentDetails1.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                        documentDetails1.CreditorAmount = dAllPriceOfProductModel;
                        documentDetails1.DebtorAmount = 0;
                        documentDetails1.Order = order1++;
                        _context.DocumentDetailses.Add(documentDetails1);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails1.ID,
                            StorehouseReceiptId = StorehouseReceiptReturn.ID
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                        /////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        currentAccountingHeadId =
                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                        clsDocumentDetails documentDetailsAllPrice = new clsDocumentDetails
                        {
                            DocumentId = NewDocument.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = StorehouseReceiptReturn.UserInfoId,
                        };
                        documentDetailsAllPrice.AccountingHeadId = currentAccountingHeadId;
                        documentDetailsAllPrice.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                        documentDetailsAllPrice.CreditorAmount = 0;
                        documentDetailsAllPrice.DebtorAmount = dAllPriceOfProductModel;
                        documentDetailsAllPrice.Order = order1++;
                        _context.DocumentDetailses.Add(documentDetailsAllPrice);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsAllPrice = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetailsAllPrice.ID,
                            StorehouseReceiptId = StorehouseReceiptReturn.ID
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsAllPrice);
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        //چک
                        if (PayingType == "cheque")
                        {
                            if (StorehouseReceiptReturn.StorehouseReceiptChequePapers != null)
                            {
                                //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بستانکاری ثبت میگردد
                                foreach (var cheque in StorehouseReceiptReturn.StorehouseReceiptChequePapers)
                                {
                                    currentAccountingHeadId =
                                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ?
                                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                                    clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                                    {
                                        DocumentId = NewDocument.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = StorehouseReceiptReturn.UserInfoId,
                                    };
                                    documentDetailsCheque.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCheque.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span>" + UserFullName + "</span></div>" +
                                        "<div><span> بابت خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>" +
                                        "<div><span> چک به سریال " + cheque.ChequePaper.SerialNumber + " به مبلغ " + cheque.Value + " تاریخ صدور " + cheque.IssuanceDate + " و تاریخ سررسید " + cheque.DueDate
                                        + " </span></div>";
                                    documentDetailsCheque.CreditorAmount = cheque.Value;
                                    documentDetailsCheque.DebtorAmount = 0;
                                    documentDetailsCheque.Order = order1++;
                                    _context.DocumentDetailses.Add(documentDetailsCheque);

                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCheque = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCheque.ID,
                                        StorehouseReceiptId = StorehouseReceiptReturn.ID
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCheque);
                                }
                            }
                        }
                        /////
                        ///حساب های نفد - کارت به کارت - کارت خوان
                        ///
                        else if (PayingType == "cash" || PayingType == "pos" || PayingType == "carttocart")
                        {

                            currentAccountingHeadId =
                            StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ?
                            StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                            clsDocumentDetails documentDetailsOther = new clsDocumentDetails
                            {
                                DocumentId = NewDocument.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = StorehouseReceiptReturn.UserInfoId,
                            };
                            documentDetailsOther.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOther.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                            documentDetailsOther.CreditorAmount = dAllPriceOfProductModel;
                            documentDetailsOther.DebtorAmount = 0;
                            documentDetailsOther.Order = order1;
                            _context.DocumentDetailses.Add(documentDetailsOther);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOther = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOther.ID,
                                StorehouseReceiptId = StorehouseReceiptReturn.ID
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOther);

                            break;
                        }
                        break;
                    }
                ///ترکیبی
                case "mixed":
                    {
                        string UserFullName = NewStorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + NewStorehouseReceiptForSHRReturn.UserInfo.LastName;

                        long order = 1000;
                        ///
                        ///طرف بدهکار
                        ///کل اقلام موجود در فاکتور بایستی بدهکار شوند
                        foreach (var item in NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts)
                        {
                            decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            string ProductName = item.ProductModel.Product.Name;
                            string ProductModelName = item.ProductModel.Name;
                            string PAndPM_Name = ProductName + " - " + ProductModelName;
                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                            decimal dPriceOfEverProductModel = item.BuyPrice * item.AllCount;
                            decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                            if (item.Off != 0)
                            {
                                //چون مقدار نوع تخفیف در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                                //نوع تخفیف برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                                //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                                //OffType
                                //نال برگشت میدهد
                                //storeHouseReceipt.OffType.Name
                                clsBaseInfo BaseInfoOffType = _context.BaseInfos.FirstOrDefault(x => x.ID == item.OffTypeId);
                                string offTypeName = BaseInfoOffType == null ? "%" : BaseInfoOffType.Name;

                                if (offTypeName == "%")
                                {
                                    dPriceOfEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                }
                                else if (offTypeName.ToLower() == "currency")
                                {
                                    dPriceOfEverProductModel -= item.Off;
                                }
                            }
                            dPriceOfEverProductModelWithoutCarryPrice = dAllPriceOfProductModel;
                            if (checkDivideCarryPriceBetweenProducts)
                            {
                                dPriceOfEverProductModel += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            }

                            currentAccountingHeadId =
                                StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()) ?
                                StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId :
                                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;
                            clsDocumentDetails documentDetailsMixed = new clsDocumentDetails
                            {
                                DocumentId = NewDocument.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = StorehouseReceiptReturn.UserInfoId,
                            };
                            documentDetailsMixed.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsMixed.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                            documentDetailsMixed.DebtorAmount = dPriceOfEverProductModel;
                            documentDetailsMixed.CreditorAmount = 0;
                            documentDetailsMixed.Order = order++;
                            _context.DocumentDetailses.Add(documentDetailsMixed);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsMixed = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsMixed.ID,
                                StorehouseReceiptId = StorehouseReceiptReturn.ID
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsMixed);

                            dAllPriceOfProductModel += dPriceOfEverProductModel;
                            ///بدهکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                //چون مقدار مالیات در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                                //مالیات برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                                //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                                //TaxAndTollType
                                //نال برگشت میدهد
                                //item.TaxAndTollType.Name
                                clsBaseInfo BaseInfoTaxAndTollType = _context.BaseInfos.FirstOrDefault(x => x.ID == item.TaxAndTollTypeId);
                                string AnswerValueTypeName = BaseInfoTaxAndTollType == null ? "%" : BaseInfoTaxAndTollType.Name;
                                //string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper()).AnswerValueType.Name;
                                decimal? dToll = item.TollValue; //_context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                decimal? dTax = item.TaxValue; //_context.Settings.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
                                if (AnswerValueTypeName == "%")
                                {
                                    if (dToll != null)
                                        dTaxAndToll += dPriceOfEverProductModelWithoutCarryPrice * (dToll.Value / 100);
                                    if (dTax != null)
                                        dTaxAndToll += dPriceOfEverProductModelWithoutCarryPrice * (dTax.Value / 100);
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
                                clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                {
                                    DocumentId = NewDocument.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = StorehouseReceiptReturn.UserInfoId,
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                documentDetails1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید از " + UserFullName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                                documentDetails1.DebtorAmount = dTaxAndToll;
                                documentDetails1.CreditorAmount = 0;
                                documentDetails1.Order = order++;
                                _context.DocumentDetailses.Add(documentDetails1);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetails1.ID,
                                    StorehouseReceiptId = StorehouseReceiptReturn.ID
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                                dAllPriceOfProductModel += dTaxAndToll;
                            }
                        }
                        ////بدهکار
                        ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                        if (StorehouseReceiptReturn.OffOnStorehouseReceipt != 0)
                        {
                            decimal dOffOnStoreHouseReceipt = 0;

                            //چون مقدار نوع تخفیف در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                            //نوع تخفیف برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                            //OffOnStoreHouseReceiptType
                            //نال برگشت میدهد
                            //storeHouseReceipt.OffOnStoreHouseReceiptType.Name
                            clsBaseInfo BaseInfoOffOnStoreHouseReceiptType = _context.BaseInfos.FirstOrDefault(x => x.ID == StorehouseReceiptReturn.OffOnStorehouseReceiptTypeId);
                            string offOnStoreHouseReceiptTypeName = BaseInfoOffOnStoreHouseReceiptType == null ? "%" : BaseInfoOffOnStoreHouseReceiptType.Name;
                            //string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                                dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (StorehouseReceiptReturn.OffOnStorehouseReceipt / 100);
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnStoreHouseReceipt = StorehouseReceiptReturn.OffOnStorehouseReceipt;
                            currentAccountingHeadId =
                                    StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()) ?
                                    StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;
                            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            {
                                DocumentId = NewDocument.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = StorehouseReceiptReturn.UserInfoId,
                            };
                            documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails1.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت تخفیف روی حواله خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                            documentDetails1.DebtorAmount = dOffOnStoreHouseReceipt;
                            documentDetails1.CreditorAmount = 0;
                            documentDetails1.Order = order++;
                            _context.DocumentDetailses.Add(documentDetails1);
                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetails1.ID,
                                StorehouseReceiptId = StorehouseReceiptReturn.ID
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);
                        }
                        if (StorehouseReceiptReturn.IsCarryPriceByOur!=null)
                        {
                            if (StorehouseReceiptReturn.IsCarryPriceByOur.Value)
                            {
                                //چون مقدار نحوه هزینه حمل در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                                //نحوه هزینه حمل برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                                //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                                //carryPriceType
                                //نال برگشت میدهد
                                //storeHouseReceipt.carryPriceType.Name
                                clsBaseInfo BaseInfoCarryPriceType = _context.BaseInfos.FirstOrDefault(x => x.ID == StorehouseReceiptReturn.CarryPriceTypeId);
                                CarryPriceType = BaseInfoCarryPriceType == null ? "" : BaseInfoCarryPriceType.Name;
                                //string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                ///بدهکار
                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                if (CarryPriceType.ToLower() == "be calculated separately")
                                {
                                    currentAccountingHeadId =
                                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                    clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                    {
                                        DocumentId = NewDocument.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = StorehouseReceiptReturn.UserInfoId,
                                    };
                                    documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails1.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                                    documentDetails1.DebtorAmount = StorehouseReceiptReturn.CarryPrice;
                                    documentDetails1.CreditorAmount = 0;
                                    documentDetails1.Order = order;
                                    _context.DocumentDetailses.Add(documentDetails1);

                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails1.ID,
                                        StorehouseReceiptId = StorehouseReceiptReturn.ID
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                                    dAllPriceOfProductModel += StorehouseReceiptReturn.CarryPrice;
                                }
                            }
                        }
                        /////
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        ///
                        long order1 = 1;
                        currentAccountingHeadId =
                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = NewDocument.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = StorehouseReceiptReturn.UserInfoId,
                        };
                        documentDetails.AccountingHeadId = currentAccountingHeadId;
                        documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                        documentDetails.CreditorAmount = dAllPriceOfProductModel;
                        documentDetails.DebtorAmount = 0;
                        documentDetails.Order = order1++;
                        _context.DocumentDetailses.Add(documentDetails);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails.ID,
                            StorehouseReceiptId = StorehouseReceiptReturn.ID
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails);
                        /////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        currentAccountingHeadId =
                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                        StorehouseReceiptReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                        clsDocumentDetails documentDetails2 = new clsDocumentDetails
                        {
                            DocumentId = NewDocument.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = StorehouseReceiptReturn.UserInfoId,
                        };
                        documentDetails2.AccountingHeadId = currentAccountingHeadId;
                        documentDetails2.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                        documentDetails2.CreditorAmount = 0;
                        documentDetails2.DebtorAmount = dAllPriceOfProductModel;
                        documentDetails2.Order = order1++;
                        _context.DocumentDetailses.Add(documentDetails2);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails2 = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails2.ID,
                            StorehouseReceiptId = StorehouseReceiptReturn.ID
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails2);
                        /////
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        ///چون ترکیبی میباشد در چندین رکورد درج میگردد
                        if (StorehouseReceiptReturn.StorehouseReceiptPayingTypeMixeds != null)
                        {
                            List<clsStoreHouseReceiptPayingTypeMixed> lstStoreHouseReceiptPayingTypeMixed = StorehouseReceiptReturn.StorehouseReceiptPayingTypeMixeds.ToList();
                            string strQuestionAbb = "";
                            foreach (var PayingTypeMixed in lstStoreHouseReceiptPayingTypeMixed)
                            {
                                //چون مقدار نحوه پرداخت حواله در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                                //نحوه نحوه پرداخت حواله برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                                //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                                //PayingType
                                //نال برگشت میدهد
                                //storeHouseReceipt.StoreHouseReceiptPayingType.Name
                                clsBaseInfo BaseInfoPayingType1 = _context.BaseInfos.FirstOrDefault(x => x.ID == PayingTypeMixed.PayingTypeId);
                                string strPayingTypeName = BaseInfoPayingType1 == null ? "" : BaseInfoPayingType1.Name;
                                //string strPayingTypeName = PayingTypeMixed.PayingType.Name.ToLower();
                                switch (strPayingTypeName)
                                {
                                    case "creditor":
                                        strQuestionAbb = "CAHSRCNP";
                                        break;
                                    case "cash":
                                        strQuestionAbb = "CAHSRCPCASHT";
                                        break;
                                    case "pos":
                                        strQuestionAbb = "CAHSRCPPOST";
                                        break;
                                    case "carttocart":
                                        strQuestionAbb = "CAHSRCPSENDCT";
                                        break;
                                    case "cheque":
                                        strQuestionAbb = "CAHSRCPCHEQUET";
                                        break;
                                }

                                currentAccountingHeadId = PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb) ?
                                    PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId;
                                clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                {
                                    DocumentId = NewDocument.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = StorehouseReceiptReturn.UserInfoId,
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                if (strPayingTypeName == "creditor" || strPayingTypeName == "cash" || strPayingTypeName == "pos" || strPayingTypeName == "carttocart")
                                {
                                    documentDetails1.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span>" + UserFullName + "</span></div>" +
                                        "<div><span> مبلغ " + PayingTypeMixed.ValuePrice + "</span></div>" +
                                        "<div><span> بابت خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>";
                                    documentDetails1.CreditorAmount = PayingTypeMixed.ValuePrice;
                                    documentDetails1.DebtorAmount = 0;
                                    documentDetails1.Order = order1++;
                                    _context.DocumentDetailses.Add(documentDetails1);

                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails1.ID,
                                        StorehouseReceiptId = StorehouseReceiptReturn.ID
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);
                                }
                                //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بدهکاری ثبت میگردد
                                else if (strPayingTypeName == "cheque")
                                {
                                    if (PayingTypeMixed.StoreHouseReceiptPayingTypeMixedChequePapers != null)
                                    {
                                        foreach (var PayingTypeMixedChequePapers in PayingTypeMixed.StoreHouseReceiptPayingTypeMixedChequePapers)
                                        {
                                            clsDocumentDetails documentDetailsCheque1 = new clsDocumentDetails
                                            {
                                                DocumentId = NewDocument.ID,
                                                CreatorId = gCurrentId,
                                                UserInfoId = StorehouseReceiptReturn.UserInfoId,
                                            };
                                            documentDetailsCheque1.Description =
                                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                                "<div><span>" + UserFullName + "</span></div>" +
                                                "<div><span> بابت خرید به شماره " + StorehouseReceiptReturn.Code + "</span></div>" +
                                                "<div><span> چک به سریال " + PayingTypeMixedChequePapers.ChequePaper.SerialNumber + " به مبلغ " + PayingTypeMixedChequePapers.Value + " تاریخ صدور " + PayingTypeMixedChequePapers.IssuanceDate + " و تاریخ سررسید " + PayingTypeMixedChequePapers.DueDate
                                                + " </span></div>";
                                            documentDetailsCheque1.CreditorAmount = PayingTypeMixedChequePapers.Value;
                                            documentDetailsCheque1.DebtorAmount = 0;
                                            documentDetailsCheque1.Order = order1++;
                                            _context.DocumentDetailses.Add(documentDetailsCheque1);

                                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCheque1 = new clsStorehouseReceiptDocumentDetails
                                            {
                                                DocumentDetailsId = documentDetailsCheque1.ID,
                                                StorehouseReceiptId = StorehouseReceiptReturn.ID
                                            };
                                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCheque1);
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
        };
    }
    #endregion

}