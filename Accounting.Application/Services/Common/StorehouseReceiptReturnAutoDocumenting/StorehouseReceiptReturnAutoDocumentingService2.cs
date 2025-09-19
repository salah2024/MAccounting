using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouseReceipt;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.Common.StorehouseReceiptReturnAutoDocumenting;

public class StorehouseReceiptReturnAutoDocumentingService2
{
    public static void StorehouseReceiptReturnAutoDocumenting(IDataBaseContext _context, IMapper _mapper, Guid StorehouseReceiptReturnId, Guid gCurrentId, DateTime dateTimeNow)
    {
        List<clsAccountingHead> lstAccountingHead = _context.AccountingHeads.ToList();
        int OrderDebtorPM = 1;
        int OrderCreditorPM = 500;
        int OrderAllCreditor = 1000;
        int OrderAllDebtor = 2000;
        int OrderDebtor = 3000;
        int OrderCreditor = 4000;
        int OrderCarryDebtor = 5000;
        int OrderCarryCreditor = 6000;
        int OrderOffOnEverPMD = 7000;
        int OrderOffOnEverPMC = 8000;

        Guid? AccountingHeadUserId = null;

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
        string UserFullName = StorehouseReceiptForSHRReturn.UserInfo != null ? StorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + StorehouseReceiptForSHRReturn.UserInfo.LastName : "";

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


        //clsDocument NewDocument = new clsDocument
        //{
        //    Comment = " سند جدید، خرید به شماره فاکتور " + StorehouseReceiptForSHRReturn.Code + " خرید از "
        //     + StorehouseReceiptForSHRReturn.UserInfo.FirstName + " " + StorehouseReceiptForSHRReturn.UserInfo.LastName,
        //    //ID = documentId,
        //    factorType = FactorType.ReturnBack_StoreHouseReceipt,
        //    RecordId = StorehouseReceiptReturnId,
        //    CreatorId = gCurrentId,
        //    Date = dateTimeNow,
        //    Type = DocumentTypeId,
        //    IsTemp = false,
        //    Number = number,
        //    FactorCode = StorehouseReceiptForSHRReturn.Code,
        //    InsertDateTime = dateTimeNow
        //};
        //_context.Documents.Add(NewDocument);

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
            //bool checkDivideCarryPriceBetweenProducts = false;
            //if (StorehouseReceiptReturn.IsCarryPriceByOur != null)
            //{
            //    if (StorehouseReceiptReturn.IsCarryPriceByOur.Value)
            //    {
            //        //چون مقدار نحوه هزینه حمل در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
            //        //نحوه هزینه حمل برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
            //        //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
            //        //carryPriceType
            //        //نال برگشت میدهد
            //        //storeHouseReceipt.carryPriceType.Name
            //        clsBaseInfo BaseInfoCarryPriceType = _context.BaseInfos.FirstOrDefault(x => x.ID == StorehouseReceiptReturn.CarryPriceTypeId);
            //        CarryPriceType = BaseInfoCarryPriceType == null ? "" : BaseInfoCarryPriceType.Name;
            //        //string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
            //        ///در صورتی که سند حسابداری هزینه حمل بصورت جدا ثبت نگردد و هزینه حمل در بین محصولات فاکتور تقسیم گردد
            //        if (CarryPriceType.ToLower() == "divide between products" || CarryPriceType == "")
            //        {
            //            checkDivideCarryPriceBetweenProducts = true;
            //            //        long AllProductCountInSHR = 0;
            //            //        ///کل اقلام موجود در فاکتور جمع میگردد تا هزینه حمل هر کدام از محصولات بدست آید
            //            //        foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
            //            //        {
            //            //            AllProductCountInSHR += item.AllCount;
            //            //        }
            //            //        dCarryPriceOffOnePM = storeHouseReceipt.CarryPrice / AllProductCountInSHR;
            //        }
            //    }
            //}

            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefaultForRecieptses = _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).ToList();
            clsAccountingHead CurrentAH = new clsAccountingHead();

            Guid currentAccountingHeadId = Guid.NewGuid();
            decimal dAllPriceOnProductModel = 0;
            decimal dAllBuyPriceOnEverProductModel = 0;
            decimal dSumOffOnEverProductModel = 0;
            bool checkDivideCarryPriceBetweenProducts = false;

            string PayingType = StorehouseReceiptReturn.StorehouseReceiptPayingType.Name.ToLower();
            //برای محصولات داخل فاکتور خرید که در فاکتور برگشت خورده وجود ندارند یا تعداد اقلام محصول متفاوت است مجددا فاکتور خرید جدید صادر میشود
            NewStorehouseReceiptForSHRReturnClass NewStorehouseReceiptForSHRReturn = new NewStorehouseReceiptForSHRReturnClass();
            bool? blnAnswerBool = _context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

            switch (PayingType)
            {
                ///بستانکار
                case "creditor":
                    {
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
                                    clsProductModelStoreHouseReceipt PMSF = new clsProductModelStoreHouseReceipt
                                    {
                                        StoreHouseReceiptId = _PMInSFForSFReturn.StoreHouseReceiptId,
                                        ProductModelId = _PMInSFForSFReturn.ProductModelId,
                                        Off = _PMInSFForSFReturn.Off,
                                        OffTypeId = _PMInSFForSFReturn.OffTypeId,
                                        StoreHouseReceipt = _PMInSFForSFReturn.StoreHouseReceipt,
                                        AllCount = PMInStorehouseReceiptReturn.ReturnCount,
                                        HasTaxAndToll = _PMInSFForSFReturn.HasTaxAndToll,
                                        AllPrice = _PMInSFForSFReturn.AllPrice,
                                        BuyPrice = _PMInSFForSFReturn.BuyPrice,
                                        CarryPrice = _PMInSFForSFReturn.CarryPrice,
                                        ProductModel = _PMInSFForSFReturn.ProductModel,
                                        OffType = _PMInSFForSFReturn.OffType,
                                        MainSellPrice = _PMInSFForSFReturn.MainSellPrice,
                                        TollValue = _PMInSFForSFReturn.TollValue,
                                        TaxAndTollType = _PMInSFForSFReturn.TaxAndTollType,
                                        TaxAndTollTypeId = _PMInSFForSFReturn.TaxAndTollTypeId,
                                        storehouse = _PMInSFForSFReturn.storehouse,
                                    };
                                    NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts.Add(PMSF);

                                    //blnCheckFindPMInStorehouseReceiptReturn = true;
                                }

                                //if (blnCheckFindPMInStorehouseReceiptReturn)
                                //{
                                //    long remainCount = 0;
                                //    if (PMInStorehouseReceiptReturn.ReturnCount != _PMInSFForSFReturn.AllCount)
                                //    {
                                //        remainCount = _PMInSFForSFReturn.AllCount - PMInStorehouseReceiptReturn.ReturnCount;
                                //        clsProductModelStoreHouseReceipt PMSF = _PMInSFForSFReturn;
                                //        PMSF.AllCount = remainCount;
                                //        NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts.Add(PMSF);
                                //    }
                                //    break;
                                //}
                            }

                            //if (!blnCheckFindPMInStorehouseReceiptReturn)
                            //{
                            //    clsProductModelStoreHouseReceipt PMSF = _PMInSFForSFReturn;
                            //    NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts.Add(PMSF);
                            //}
                        }

                        ///
                        ///طرف بستانکار
                        ///کل اقلام موجود در فاکتور بایستی بستانکار شوند
                        //long order = 2;
                        decimal dAllTaxAndToll = 0;
                        foreach (var item in NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts)
                        {
                            decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            string ProductName = item.ProductModel.Product.Name;
                            string ProductModelName = item.ProductModel.Name;
                            string PAndPM_Name = ProductName + " - " + ProductModelName;
                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر نشود
                            decimal dPriceOnEverProductModel = item.BuyPrice * item.AllCount;
                            decimal dPriceOnEverProductModelWithCarryPrice = 0;

                            #region Off
                            decimal dOffEverProductModel = 0;
                            if (blnAnswerBool != null)
                            {
                                ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
                                if (blnAnswerBool.Value)
                                {
                                    if (item.Off != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            dPriceOnEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * item.Off) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            dPriceOnEverProductModel -= item.Off;
                                            dOffEverProductModel = item.Off;
                                        }
                                    }
                                }
                                ////اگر محاسبه مالیات قبل از اعمال تخفیف باشد
                                else
                                {
                                    if (item.Off != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            //dPriceOnEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * item.Off) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            //dPriceOnEverProductModel -= item.Off;
                                            dOffEverProductModel = item.Off;
                                        }
                                    }
                                }
                            }



                            #endregion
                            //مجموع کل بایستی بدون مالیات و هزینه حمل جمع گردد
                            //فقط تخفیف بایستی کسر گردد
                            dAllPriceOnProductModel += dPriceOnEverProductModel;

                            dPriceOnEverProductModelWithCarryPrice = dPriceOnEverProductModel;
                            if (checkDivideCarryPriceBetweenProducts)
                            {
                                dPriceOnEverProductModelWithCarryPrice += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            }

                            #region TaxAndToll
                            ///بستانکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
                                decimal? dToll = item.TollValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                decimal? dTax = item.TaxValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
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
                                //Choose the AccountingHead - TaxAndToll - Debtor

                                if (dTaxAndToll != 0)
                                {
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;
                                    clsDocumentDetails documentDetailsTaxAndToll2 = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = StorehouseReceiptForSHRReturn.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsTaxAndToll2.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsTaxAndToll2.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                    "<div><span> خرید از " + UserFullName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + StorehouseReceiptForSHRReturn.Code + "</span></div>";
                                    documentDetailsTaxAndToll2.DebtorAmount = 0;
                                    documentDetailsTaxAndToll2.CreditorAmount = dTaxAndToll;
                                    documentDetailsTaxAndToll2.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsTaxAndToll2);

                                    //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll2 = new clsStorehouseReceiptDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsTaxAndToll2.ID,
                                    //    StorehouseReceiptId = StorehouseReceiptId
                                    //};
                                    //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsTaxAndToll2);

                                    dAllTaxAndToll += dTaxAndToll;
                                    dAllPriceOnProductModel += dTaxAndToll;
                                }

                            }
                            #endregion


                            //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR1 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //                     && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").ToList();

                            //currentAccountingHeadId =
                            //    lstAHSHR1.Count != 0 ?
                            //    lstAHSHR1.FirstOrDefault().AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                            #region DocForEveryPM
                            //Choose the AccountingHead - StorehouseReciept Retrun - Creditor
                            if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRC"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = StorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRC");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRC").AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                            //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;

                            clsDocumentDetails documentDetailsOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetailsOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOnEverPM.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;
                            documentDetailsOnEverPM.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                            dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                            dPriceOnEverProductModelWithCarryPrice = Math.Round(dPriceOnEverProductModelWithCarryPrice);
                            //در صورتی هزینه حمل بر عهده خریدار باشد
                            if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur != null)
                            {
                                if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur)
                                {
                                    string CarryPriceType = NewStorehouseReceiptForSHRReturn.carryPriceType == null ? "" : NewStorehouseReceiptForSHRReturn.carryPriceType.Name;
                                    ///بدهکار
                                    ///در صورتی که هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                    {
                                        documentDetailsOnEverPM.CreditorAmount = dPriceOnEverProductModelWithCarryPrice;

                                    }
                                    else
                                    {
                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetailsOnEverPM.CreditorAmount = dPriceOnEverProductModel;

                                    }
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                else
                                {
                                    documentDetailsOnEverPM.CreditorAmount = dPriceOnEverProductModel;
                                }
                            }
                            else
                            {
                                documentDetailsOnEverPM.CreditorAmount = dPriceOnEverProductModel;
                            }
                            documentDetailsOnEverPM.DebtorAmount = 0;
                            documentDetailsOnEverPM.Order = OrderCreditorPM++;
                            _context.DocumentDetailses.Add(documentDetailsOnEverPM);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOnEverPM = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsOnEverPM.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOnEverPM);

                            #endregion

                            //////
                            ///تفصیلی روی محصول
                            /////
                            //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                            //AddDetailed(_context, CurrentAH, documentDetailsOnEverPM, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight);
                        }
                        ////
                        ///
                        /// 

                        #region DocForCarry
                        //در صورتی هزینه حمل بر عهده خریدار باشد
                        if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur != null)
                        {
                            if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur)
                            {
                                string CarryPriceType = NewStorehouseReceiptForSHRReturn.carryPriceType == null ? "" : NewStorehouseReceiptForSHRReturn.carryPriceType.Name;
                                ///بستانکار
                                ///در صورتی که هزینه حمل، بین محصولات تقسیم شود
                                if (CarryPriceType.ToLower() == "divide between products")
                                {
                                    //سندی اینجا زده نمیشود
                                }
                                else
                                {
                                    //طرف بستانکار
                                    //خریدار
                                    if (NewStorehouseReceiptForSHRReturn.CarryPrice != 0)
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB").AccountingHeadId;

                                        //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB");
                                        clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            //کاربر فروشنده درج میگردد
                                            UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review
                                        };
                                        documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                        documentDetailsCarry.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                            "<div><span> هزینه حمل " + "</span></div>" +
                                            "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetailsCarry.DebtorAmount = 0;
                                        documentDetailsCarry.CreditorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                        documentDetailsCarry.Order = OrderCarryCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsCarry);
                                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCarry.ID,
                                        //    StorehouseReceiptId = StorehouseReceiptId
                                        //};
                                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                        //////////
                                        ////////////////
                                        ///طرف بدهکار
                                        ///خریدار
                                        ///
                                        if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB"))
                                        {
                                            clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB");
                                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                            AccountingHeadUserId = currentAccountingHead.UserId;
                                        }
                                        else
                                        {
                                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB").AccountingHeadId;
                                        }

                                        clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review
                                        };
                                        documentDetailsCarryCreditor.AccountingHeadId = currentAccountingHeadId;
                                        //بایستی کاربر انتخابی از کلاینت ارسال گردد
                                        documentDetailsCarryCreditor.UserInfoId = AccountingHeadUserId;
                                        AccountingHeadUserId = null;
                                        documentDetailsCarryCreditor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                            "<div><span> هزینه حمل " + "</span></div>" +
                                            "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetailsCarryCreditor.DebtorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                        documentDetailsCarryCreditor.CreditorAmount = 0;
                                        documentDetailsCarryCreditor.Order = OrderCarryDebtor++;
                                        _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                        //    StorehouseReceiptId = StorehouseReceiptId
                                        //};
                                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                                    }
                                }
                            }
                            //در صورتی که هزینه حمل بر عهده فروشنده باشد
                            //سندی مجزا زده میشود که سرفصل انتخابی برای وقتی است که هزینه حمل بر عهده فروشنده باشد
                            else
                            {
                                //طرف بستانکار
                                //فروشنده
                                if (NewStorehouseReceiptForSHRReturn.CarryPrice != 0)
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS").AccountingHeadId;

                                    //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS");
                                    clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //کاربر فروشنده درج میگردد
                                        UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCarry.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarry.DebtorAmount = 0;
                                    documentDetailsCarry.CreditorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                    documentDetailsCarry.Order = OrderCarryCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarry);

                                    //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsCarry.ID,
                                    //    StorehouseReceiptId = StorehouseReceiptId
                                    //};
                                    //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                    //////////
                                    ////////////////
                                    ///طرف بدهکار
                                    ///فروشنده
                                    ///
                                    if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS"))
                                    {
                                        clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS").AccountingHeadId;
                                    }

                                    clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarryCreditor.AccountingHeadId = currentAccountingHeadId;
                                    //بایستی کاربر انتخابی از کلاینت ارسال گردد
                                    documentDetailsCarryCreditor.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    documentDetailsCarryCreditor.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarryCreditor.DebtorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                    documentDetailsCarryCreditor.CreditorAmount = 0;
                                    documentDetailsCarryCreditor.Order = OrderCarryDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                    //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                    //    StorehouseReceiptId = StorehouseReceiptId
                                    //};
                                    //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                                }
                            }
                        }
                        #endregion



                        #region OffOnFactor
                        //میزان تخفیف برروی فاکتور از هزینه کل کسر میشود
                        if (NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceipt != 0)
                        {
                            decimal dOffOnStoreHouseReceipt = 0;
                            string offOnStoreHouseReceiptTypeName = NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                            {
                                dOffOnStoreHouseReceipt = dAllPriceOnProductModel * (NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceipt / 100);
                                dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                            }
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnStoreHouseReceipt = NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceipt;

                            //dAllPriceOnProductModel -= dOffOnStoreHouseReceipt;

                            if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND").AccountingHeadId;
                            }

                            if (dOffOnStoreHouseReceipt != 0)
                            {
                                ///سند آن بایستی در بستانکاری ثبت گردد
                                dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                                clsDocumentDetails documentDetailsOffOnFactorCreditor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber=Document.review
                                };
                                documentDetailsOffOnFactorCreditor.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsOffOnFactorCreditor.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;

                                documentDetailsOffOnFactorCreditor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی حواله خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                documentDetailsOffOnFactorCreditor.DebtorAmount = dOffOnStoreHouseReceipt;
                                documentDetailsOffOnFactorCreditor.CreditorAmount = 0;
                                documentDetailsOffOnFactorCreditor.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnFactorCreditor);
                                //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorCreditor = new clsStorehouseReceiptDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsOffOnFactorCreditor.ID,
                                //    StorehouseReceiptId = StorehouseReceiptId
                                //};
                                //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorCreditor);

                                ///تخفیف روی فاکتور بستانکار
                                if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC"))
                                {
                                    clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;
                                }

                                clsDocumentDetails documentDetailsOffOnFactorDebtor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber=Document.review
                                };
                                documentDetailsOffOnFactorDebtor.AccountingHeadId = currentAccountingHeadId;
                                //documentDetails1.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;

                                documentDetailsOffOnFactorDebtor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی حواله خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                documentDetailsOffOnFactorDebtor.DebtorAmount = 0;
                                documentDetailsOffOnFactorDebtor.CreditorAmount = dOffOnStoreHouseReceipt;
                                documentDetailsOffOnFactorDebtor.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnFactorDebtor);

                                //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorDebtor = new clsStorehouseReceiptDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsOffOnFactorDebtor.ID,
                                //    StorehouseReceiptId = StorehouseReceiptId
                                //};
                                //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorDebtor);
                            }
                        }
                        #endregion

                        if (dAllPriceOnProductModel != 0)
                        {
                            ///
                            if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRD"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRD");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRD").AccountingHeadId;
                            }
                            dAllPriceOnProductModel = Math.Round(dAllPriceOnProductModel);
                            //currentAccountingHeadId =
                            //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                            //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;

                            clsDocumentDetails documentDetails = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetails.AccountingHeadId = currentAccountingHeadId;
                            //documentDetails.UserInfoId = AccountingHeadUserId;

                            documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                            ///بایستی بدون هزینه به حساب فروشنده ثبت گردد
                            documentDetails.CreditorAmount = 0;
                            documentDetails.DebtorAmount = dAllPriceOnProductModel;
                            documentDetails.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetails);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetails.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails);
                        }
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
                        string strDebtorText = "";
                        if (PayingType == "cash")
                        {
                            strCreditorText = "CAHSRCPCASHT";
                            strDebtorText = "CAHSRDPCASHT";
                        }
                        else if (PayingType == "pos")
                        {
                            strCreditorText = "CAHSRCPPOST";
                            strDebtorText = "CAHSRDPPOST";
                        }
                        else if (PayingType == "carttocart")
                        {
                            strCreditorText = "CAHSRCPSENDCT";
                            strDebtorText = "CAHSRDPSENDCT";
                        }
                        else if (PayingType == "cheque")
                        {
                            strCreditorText = "CAHSRCPCHEQUET";
                            strDebtorText = "CAHSRDPCHEQUET";
                            //if (storeHouseReceipt.StorehouseReceiptChequePapers != null)
                            //{
                            //    order += storeHouseReceipt.StorehouseReceiptChequePapers.Count - 1;
                            //}
                        }

                        decimal dAllTaxAndToll = 0;
                        foreach (var item in NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts)
                        {
                            //#region PropertySubPropertyItem
                            //List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto> lstPMSPSIds =
                            //            item.ProductModel.ProductModelPropertySubProperties == null ?
                            //            new List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto>() :
                            //            item.ProductModel.ProductModelPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto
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
                            //    List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto> PSIds =
                            //        lstPMSPSIds.Count != 0 ? GetPropertySubPropertyNames1(lstPMSPSIds) : new List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto>();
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
                            //clsProductModelUnit PMUnit = item.ProductModel.ProductModelUnits != null ?
                            //    item.ProductModel.ProductModelUnits.FirstOrDefault() : null;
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

                            decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            string ProductName = item.ProductModel.Product.Name;
                            string ProductModelName = item.ProductModel.Name;
                            string PAndPM_Name = ProductName + " - " + ProductModelName;
                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر نشود
                            decimal dPriceOnEverProductModel = item.BuyPrice * item.AllCount;
                            decimal dPriceOfEverProductModelWithCarryPrice = 0;

                            #region Off
                            decimal dOffEverProductModel = 0;
                            if (blnAnswerBool != null)
                            {
                                ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
                                if (blnAnswerBool.Value)
                                {
                                    if (item.Off != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            dPriceOnEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * item.Off) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            dPriceOnEverProductModel -= item.Off;
                                            dOffEverProductModel = item.Off;
                                        }
                                    }
                                }
                                ////اگر محاسبه مالیات قبل از اعمال تخفیف باشد
                                else
                                {
                                    if (item.Off != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            //dPriceOnEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * item.Off) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            //dPriceOnEverProductModel -= item.Off;
                                            dOffEverProductModel = item.Off;
                                        }
                                    }
                                }
                            }




                            #endregion

                            //مجموع کل بایستی بدون مالیات و هزینه حمل جمع گردد
                            //فقط تخفیف بایستی کسر گردد
                            dAllPriceOnProductModel += dPriceOnEverProductModel;

                            dPriceOfEverProductModelWithCarryPrice = dPriceOnEverProductModel;
                            if (checkDivideCarryPriceBetweenProducts)
                            {
                                dPriceOfEverProductModelWithCarryPrice += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            }

                            #region TaxAndToll
                            ///بستانکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
                                decimal? dToll = item.TollValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                decimal? dTax = item.TaxValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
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
                                if (dTaxAndToll != 0)
                                {
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;
                                    clsDocumentDetails documentDetailsTaxAndToll2 = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsTaxAndToll2.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsTaxAndToll2.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                    "<div><span> خرید از " + UserFullName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                    documentDetailsTaxAndToll2.DebtorAmount = 0;
                                    documentDetailsTaxAndToll2.CreditorAmount = dTaxAndToll;
                                    documentDetailsTaxAndToll2.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsTaxAndToll2);

                                    //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll2 = new clsStorehouseReceiptDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsTaxAndToll2.ID,
                                    //    StorehouseReceiptId = StorehouseReceiptId
                                    //};
                                    //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsTaxAndToll2);

                                    dAllTaxAndToll += dTaxAndToll;
                                    dAllPriceOnProductModel += dTaxAndToll;
                                }
                            }
                            #endregion


                            #region DocForEverPM
                            if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRC"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRC");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRC").AccountingHeadId;
                            }

                            dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                            dPriceOfEverProductModelWithCarryPrice = Math.Round(dPriceOfEverProductModelWithCarryPrice);
                            clsDocumentDetails documentDetails_1 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetails_1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails_1.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;
                            documentDetails_1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                            //در صورتی هزینه حمل بر عهده خریدار باشد
                            if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur != null)
                            {
                                if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur)
                                {
                                    string CarryPriceType = NewStorehouseReceiptForSHRReturn.carryPriceType == null ? "" : NewStorehouseReceiptForSHRReturn.carryPriceType.Name;
                                    ///بستانکار
                                    ///در صورتی که سند حسابداری هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                        documentDetails_1.CreditorAmount = dPriceOfEverProductModelWithCarryPrice;
                                    else
                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetails_1.CreditorAmount = dPriceOnEverProductModel;
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                else
                                    documentDetails_1.CreditorAmount = dPriceOfEverProductModelWithCarryPrice;
                            }
                            else
                            {
                                documentDetails_1.CreditorAmount = dPriceOnEverProductModel;
                            }
                            documentDetails_1.DebtorAmount = 0;
                            documentDetails_1.Order = OrderDebtorPM++;
                            _context.DocumentDetailses.Add(documentDetails_1);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails_1 = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetails_1.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails_1);

                            //////
                            ///تفصیلی روی محصول
                            /////
                            //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                            //AddDetailed(_context, CurrentAH, documentDetails_1, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight);
                            #endregion
                        }

                        #region DocForCarry

                        if (NewStorehouseReceiptForSHRReturn.CarryPrice != 0)
                        {
                            //در صورتی هزینه حمل بر عهده خریدار باشد
                            if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur != null)
                            {
                                if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur)
                                {
                                    string CarryPriceType = NewStorehouseReceiptForSHRReturn.carryPriceType == null ? "" : NewStorehouseReceiptForSHRReturn.carryPriceType.Name;
                                    ///بدهکار
                                    ///در صورتی که هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                    {
                                        //سندی اینجا زده نمیشود
                                    }
                                    else
                                    {
                                        //طرف بستانکار
                                        //خریدار
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB").AccountingHeadId;

                                        //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB");
                                        clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            //کاربر فروشنده درج میگردد
                                            UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review
                                        };
                                        documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                        documentDetailsCarry.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                            "<div><span> هزینه حمل " + "</span></div>" +
                                            "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetailsCarry.DebtorAmount = 0;
                                        documentDetailsCarry.CreditorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                        documentDetailsCarry.Order = OrderCarryCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsCarry);

                                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCarry.ID,
                                        //    StorehouseReceiptId = StorehouseReceiptId
                                        //};
                                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                        //////////
                                        ////////////////
                                        ///طرف بدهکار
                                        ///خریدار
                                        ///
                                        if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB"))
                                        {
                                            clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB");
                                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                            AccountingHeadUserId = currentAccountingHead.UserId;
                                        }
                                        else
                                        {
                                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB").AccountingHeadId;
                                        }

                                        clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review
                                        };
                                        documentDetailsCarryCreditor.AccountingHeadId = currentAccountingHeadId;
                                        //بایستی کاربر انتخابی از کلاینت ارسال گردد
                                        documentDetailsCarryCreditor.UserInfoId = AccountingHeadUserId;
                                        AccountingHeadUserId = null;
                                        documentDetailsCarryCreditor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                            "<div><span> هزینه حمل " + "</span></div>" +
                                            "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetailsCarryCreditor.DebtorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                        documentDetailsCarryCreditor.CreditorAmount = 0;
                                        documentDetailsCarryCreditor.Order = OrderCarryCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                        //    StorehouseReceiptId = StorehouseReceiptId
                                        //};
                                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                                    }
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                //سندی مجزا زده میشود که سرفصل انتخابی برای وقتی است که هزینه حمل بر عهده فروشنده باشد
                                else
                                {
                                    //طرف بستانکار
                                    //فروشنده
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS").AccountingHeadId;

                                    //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS");
                                    clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //کاربر فروشنده درج میگردد
                                        UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCarry.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarry.DebtorAmount = 0;
                                    documentDetailsCarry.CreditorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                    documentDetailsCarry.Order = OrderCarryCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarry);

                                    //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsCarry.ID,
                                    //    StorehouseReceiptId = StorehouseReceiptId
                                    //};
                                    //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                    //////////
                                    ////////////////
                                    ///طرف بستانکار
                                    ///فروشنده
                                    ///
                                    if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS"))
                                    {
                                        clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS").AccountingHeadId;
                                    }

                                    clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarryCreditor.AccountingHeadId = currentAccountingHeadId;
                                    //بایستی کاربر انتخابی از کلاینت ارسال گردد
                                    documentDetailsCarryCreditor.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    documentDetailsCarryCreditor.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarryCreditor.DebtorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                    documentDetailsCarryCreditor.CreditorAmount = 0;
                                    documentDetailsCarryCreditor.Order = OrderCarryDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                    //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                    //    StorehouseReceiptId = StorehouseReceiptId
                                    //};
                                    //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                                }
                            }
                        }
                        #endregion

                        #region OffOnFactor
                        //میزان تخفیف برروی فاکتور از هزینه کل کسر میشود
                        decimal dOffOnStoreHouseReceipt = 0;
                        if (NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceipt != 0)
                        {
                            string offOnStoreHouseReceiptTypeName = NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                            {
                                dOffOnStoreHouseReceipt = dAllPriceOnProductModel * (NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceipt / 100);
                                dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                            }
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnStoreHouseReceipt = NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceipt;

                            //dAllPriceOnProductModel -= dOffOnStoreHouseReceipt;

                            if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND").AccountingHeadId;
                            }


                            ///سند آن بایستی در بدهکاری ثبت گردد

                            dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                            if (dOffOnStoreHouseReceipt != 0)
                            {
                                clsDocumentDetails documentDetailsOffOnFactorCreditor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber=Document.review
                                };
                                documentDetailsOffOnFactorCreditor.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsOffOnFactorCreditor.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;

                                documentDetailsOffOnFactorCreditor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی حواله خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                documentDetailsOffOnFactorCreditor.DebtorAmount = dOffOnStoreHouseReceipt;
                                documentDetailsOffOnFactorCreditor.CreditorAmount = 0;
                                documentDetailsOffOnFactorCreditor.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnFactorCreditor);
                                //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorCreditor = new clsStorehouseReceiptDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsOffOnFactorCreditor.ID,
                                //    StorehouseReceiptId = StorehouseReceiptId
                                //};
                                //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorCreditor);

                                ///تخفیف روی فاکتور بستانکاری
                                if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC"))
                                {
                                    clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;
                                }

                                clsDocumentDetails documentDetailsOffOnFactorDebtor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber=Document.review
                                };
                                documentDetailsOffOnFactorDebtor.AccountingHeadId = currentAccountingHeadId;
                                //documentDetails1.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;

                                documentDetailsOffOnFactorDebtor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی حواله خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                documentDetailsOffOnFactorDebtor.DebtorAmount = 0;
                                documentDetailsOffOnFactorDebtor.CreditorAmount = dOffOnStoreHouseReceipt;
                                documentDetailsOffOnFactorDebtor.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnFactorDebtor);

                                //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorDebtor = new clsStorehouseReceiptDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsOffOnFactorDebtor.ID,
                                //    StorehouseReceiptId = StorehouseReceiptId
                                //};
                                //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorDebtor);
                            }
                        }
                        #endregion


                        if (dAllPriceOnProductModel != 0)
                        {
                            if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRD"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRD");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRD").AccountingHeadId;
                            }


                            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            //documentDetails1.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetails1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                            documentDetails1.CreditorAmount = 0;
                            documentDetails1.DebtorAmount = dAllPriceOnProductModel;
                            documentDetails1.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetails1);
                        }
                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                        //{
                        //    DocumentDetailsId = documentDetails1.ID,
                        //    StorehouseReceiptId = StorehouseReceiptId
                        //};
                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                        /////
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود

                        decimal dAllPrice = dAllPriceOnProductModel - dOffOnStoreHouseReceipt;
                        if (dAllPrice != 0)
                        {
                            if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText);
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                            }


                            clsDocumentDetails documentDetailsAllPrice = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetailsAllPrice.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsAllPrice.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsAllPrice.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                            documentDetailsAllPrice.CreditorAmount = dAllPrice;
                            documentDetailsAllPrice.DebtorAmount = 0;
                            documentDetailsAllPrice.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetailsAllPrice);
                        }
                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsAllPrice = new clsStorehouseReceiptDocumentDetails
                        //{
                        //    DocumentDetailsId = documentDetailsAllPrice.ID,
                        //    StorehouseReceiptId = StorehouseReceiptId
                        //};
                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsAllPrice);

                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        //چک
                        if (PayingType == "cheque")
                        {
                            if (NewStorehouseReceiptForSHRReturn.StorehouseReceiptChequePapers != null)
                            {
                                //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بدهکاری ثبت میگردد
                                foreach (var cheque in NewStorehouseReceiptForSHRReturn.StorehouseReceiptChequePapers)
                                {

                                    if (cheque.Value != 0)
                                    {
                                        if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText))
                                        {
                                            clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText);
                                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                            AccountingHeadUserId = currentAccountingHead.UserId;
                                        }
                                        else
                                        {
                                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId;
                                        }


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
                                        documentDetailsCheque.UserInfoId = AccountingHeadUserId;
                                        AccountingHeadUserId = null;

                                        documentDetailsCheque.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                            "<div><span>" + UserFullName + "</span></div>" +
                                            "<div><span> بابت خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>" +
                                            "<div><span> چک به سریال " + cheque.ChequePaper.SerialNumber + " به مبلغ " + cheque.Value + " تاریخ صدور " + cheque.IssuanceDate + " و تاریخ سررسید " + cheque.DueDate
                                            + " </span></div>";
                                        documentDetailsCheque.CreditorAmount = 0; //cheque.Value;
                                        documentDetailsCheque.DebtorAmount = cheque.Value;
                                        documentDetailsCheque.Order = OrderCreditor++;
                                        _context.DocumentDetailses.Add(documentDetailsCheque);
                                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCheque = new clsStorehouseReceiptDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCheque.ID,
                                        //    StorehouseReceiptId = StorehouseReceiptId
                                        //};
                                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCheque);

                                        ///موقعی که جزییات سند درج میگردد، بایستی چک هم به جدول چک های پرداختنی جزییات سند اضافه شود
                                        clsDocumentDetailsChequePaperPaid documentDetailsChequePaperPaid = new clsDocumentDetailsChequePaperPaid
                                        {
                                            InsertDateTime = dateTimeNow,
                                            CreatorId = gCurrentId,
                                            IsChequeOfDay = cheque.IsChequeOfDay,
                                            IssuanceDate = cheque.IssuanceDate,
                                            DocumentDetailsId = documentDetailsCheque.ID,
                                            Value = cheque.Value,
                                            ChequePaperId = cheque.ChequePaperId,
                                            DueDate = cheque.DueDate,
                                            DocumentDetailsReviewNumber = lngDDReview
                                        };
                                        _context.DocumentDetailsChequePaperPaids.Add(documentDetailsChequePaperPaid);
                                    }
                                }
                            }
                        }
                        /////
                        ///حساب های نفد - کارت به کارت - کارت خوان
                        ///
                        else if (PayingType == "cash" || PayingType == "pos" || PayingType == "carttocart")
                        {
                            if (dAllPrice != 0)
                            {

                                if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText))
                                {
                                    clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText);
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId;
                                }


                                clsDocumentDetails documentDetailsOther = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    //UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsOther.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsOther.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;

                                documentDetailsOther.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                    "<div><span>" + UserFullName + "</span></div>" +
                                    "<div><span> بابت خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                documentDetailsOther.CreditorAmount = 0;
                                documentDetailsOther.DebtorAmount = dAllPrice;
                                documentDetailsOther.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsOther);
                            }
                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOther = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsOther.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOther);

                            break;
                        }
                        break;
                    }
                ///ترکیبی
                case "mixed":
                    {

                        /// 
                        /// 

                        decimal dAllTaxAndToll = 0;
                        foreach (var item in NewStorehouseReceiptForSHRReturn.ProductModelStorehouseReceipts)
                        {
                            //#region PropertySubPropertyItem
                            //List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto> lstPMSPSIds =
                            //            item.ProductModel.ProductModelPropertySubProperties == null ?
                            //            new List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto>() :
                            //            item.ProductModel.ProductModelPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto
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
                            //    List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto> PSIds =
                            //        lstPMSPSIds.Count != 0 ? GetPropertySubPropertyNames1(lstPMSPSIds) : new List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto>();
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
                            //clsProductModelUnit PMUnit = item.ProductModel.ProductModelUnits != null ?
                            //    item.ProductModel.ProductModelUnits.FirstOrDefault() : null;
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


                            decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            string ProductName = item.ProductModel.Product.Name;
                            string ProductModelName = item.ProductModel.Name;
                            string PAndPM_Name = ProductName + " - " + ProductModelName;
                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر نشود
                            decimal dPriceOnEverProductModel = item.BuyPrice * item.AllCount;
                            decimal dPriceOfEverProductModelWithCarryPrice = 0;


                            #region Off

                            decimal dOffEverProductModel = 0;
                            if (blnAnswerBool != null)
                            {
                                ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
                                if (blnAnswerBool.Value)
                                {
                                    if (item.Off != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            dPriceOnEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * item.Off) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            dPriceOnEverProductModel -= item.Off;
                                            dOffEverProductModel = item.Off;
                                        }
                                    }
                                }
                                ////اگر محاسبه مالیات قبل از اعمال تخفیف باشد
                                else
                                {
                                    if (item.Off != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            //dPriceOnEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * item.Off) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            //dPriceOnEverProductModel -= item.Off;
                                            dOffEverProductModel = item.Off;
                                        }
                                    }
                                }
                            }



                            #endregion


                            //مجموع کل بایستی بدون مالیات و هزینه حمل جمع گردد
                            //فقط تخفیف بایستی کسر گردد
                            dAllPriceOnProductModel += dPriceOnEverProductModel;

                            dPriceOfEverProductModelWithCarryPrice = dPriceOnEverProductModel;
                            if (checkDivideCarryPriceBetweenProducts)
                            {
                                dPriceOfEverProductModelWithCarryPrice += CarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            }

                            #region TaxAndToll
                            ///بستانکاری
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
                                decimal? dToll = item.TollValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                decimal? dTax = item.TaxValue; //_context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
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
                                if (dTaxAndToll != 0)
                                {
                                    currentAccountingHeadId =
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;
                                    clsDocumentDetails documentDetailsTaxAndToll2 = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsTaxAndToll2.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsTaxAndToll2.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                    "<div><span> خرید از " + UserFullName + "</span></div>" +
                                    "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                    documentDetailsTaxAndToll2.DebtorAmount = 0;
                                    documentDetailsTaxAndToll2.CreditorAmount = dTaxAndToll;
                                    documentDetailsTaxAndToll2.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsTaxAndToll2);

                                    //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll2 = new clsStorehouseReceiptDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsTaxAndToll2.ID,
                                    //    StorehouseReceiptId = StorehouseReceiptId
                                    //};
                                    //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsTaxAndToll2);

                                    dAllTaxAndToll += dTaxAndToll;
                                    dAllPriceOnProductModel += dTaxAndToll;
                                }
                            }
                            #endregion

                            #region DocForEveryPM

                            if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRC"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRC");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRC").AccountingHeadId;
                            }


                            clsDocumentDetails documentDetailsOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetailsOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOnEverPM.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                            dPriceOfEverProductModelWithCarryPrice = Math.Round(dPriceOfEverProductModelWithCarryPrice);

                            documentDetailsOnEverPM.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                            //در صورتی هزینه حمل بر عهده خریدار باشد
                            if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur != null)
                            {
                                if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur)
                                {
                                    string CarryPriceType = NewStorehouseReceiptForSHRReturn.carryPriceType == null ? "" : NewStorehouseReceiptForSHRReturn.carryPriceType.Name;
                                    ///بدهکار
                                    ///در صورتی که سند حسابداری هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                        documentDetailsOnEverPM.CreditorAmount = dPriceOfEverProductModelWithCarryPrice;
                                    else
                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetailsOnEverPM.CreditorAmount = dPriceOnEverProductModel;
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                else
                                    documentDetailsOnEverPM.CreditorAmount = dPriceOfEverProductModelWithCarryPrice;
                            }
                            else
                            {
                                documentDetailsOnEverPM.CreditorAmount = dPriceOnEverProductModel;
                            }
                            documentDetailsOnEverPM.DebtorAmount = 0;
                            documentDetailsOnEverPM.Order = OrderCreditorPM++;
                            _context.DocumentDetailses.Add(documentDetailsOnEverPM);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOnEverPM = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsOnEverPM.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOnEverPM);
                            #endregion
                        }

                        #region DocForCarry
                        //در صورتی هزینه حمل بر عهده خریدار باشد
                        if (NewStorehouseReceiptForSHRReturn.CarryPrice != 0)
                        {

                            if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur != null)
                            {
                                if (NewStorehouseReceiptForSHRReturn.IsCarryPriceByOur)
                                {
                                    string CarryPriceType = NewStorehouseReceiptForSHRReturn.carryPriceType == null ? "" : NewStorehouseReceiptForSHRReturn.carryPriceType.Name;
                                    ///بستانکار
                                    ///در صورتی که هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                    {
                                        //سندی اینجا زده نمیشود
                                    }
                                    else
                                    {
                                        //طرف بستانکار
                                        //خریدار
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB").AccountingHeadId;

                                        //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB");
                                        clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            //کاربر فروشنده درج میگردد
                                            UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review
                                        };
                                        documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                        documentDetailsCarry.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                            "<div><span> هزینه حمل " + "</span></div>" +
                                            "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetailsCarry.DebtorAmount = 0;
                                        documentDetailsCarry.CreditorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                        documentDetailsCarry.Order = OrderCarryDebtor++;
                                        _context.DocumentDetailses.Add(documentDetailsCarry);
                                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCarry.ID,
                                        //    StorehouseReceiptId = StorehouseReceiptId
                                        //};
                                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                        //////////
                                        ////////////////
                                        ///طرف بدهکار
                                        ///خریدار
                                        ///
                                        if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB"))
                                        {
                                            clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB");
                                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                            AccountingHeadUserId = currentAccountingHead.UserId;
                                        }
                                        else
                                        {
                                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB").AccountingHeadId;
                                        }

                                        clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber = Document.review
                                        };
                                        documentDetailsCarryCreditor.AccountingHeadId = currentAccountingHeadId;
                                        //بایستی کاربر انتخابی از کلاینت ارسال گردد
                                        documentDetailsCarryCreditor.UserInfoId = AccountingHeadUserId;
                                        AccountingHeadUserId = null;
                                        documentDetailsCarryCreditor.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                            "<div><span> هزینه حمل " + "</span></div>" +
                                            "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetailsCarryCreditor.DebtorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                        documentDetailsCarryCreditor.CreditorAmount = 0;
                                        documentDetailsCarryCreditor.Order = OrderCarryDebtor++;
                                        _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                        //    StorehouseReceiptId = StorehouseReceiptId
                                        //};
                                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                                    }
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                //سندی مجزا زده میشود که سرفصل انتخابی برای وقتی است که هزینه حمل بر عهده فروشنده باشد
                                else
                                {
                                    //طرف بستانکار
                                    //فروشنده
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS").AccountingHeadId;

                                    //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS");
                                    clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //کاربر فروشنده درج میگردد
                                        UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCarry.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarry.DebtorAmount = 0;
                                    documentDetailsCarry.CreditorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                    documentDetailsCarry.Order = OrderCarryDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarry);

                                    //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsCarry.ID,
                                    //    StorehouseReceiptId = StorehouseReceiptId
                                    //};
                                    //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                    //////////
                                    ////////////////
                                    ///طرف بدهکار
                                    ///فروشنده
                                    ///
                                    if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS"))
                                    {
                                        clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS").AccountingHeadId;
                                    }

                                    clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = dateTimeNow,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarryCreditor.AccountingHeadId = currentAccountingHeadId;
                                    //بایستی کاربر انتخابی از کلاینت ارسال گردد
                                    documentDetailsCarryCreditor.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    documentDetailsCarryCreditor.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarryCreditor.DebtorAmount = NewStorehouseReceiptForSHRReturn.CarryPrice;
                                    documentDetailsCarryCreditor.CreditorAmount = 0;
                                    documentDetailsCarryCreditor.Order = OrderCarryDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                    //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                    //{
                                    //    DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                    //    StorehouseReceiptId = StorehouseReceiptId
                                    //};
                                    //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                                }
                            }
                        }
                        #endregion





                        #region OffOnFactor
                        decimal dOffOnStoreHouseReceipt = 0;
                        //میزان تخفیف برروی فاکتور از هزینه کل کسر میشود
                        if (NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceipt != 0)
                        {
                            string offOnStoreHouseReceiptTypeName = NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                            {
                                dOffOnStoreHouseReceipt = dAllPriceOnProductModel * (NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceipt / 100);
                                dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                            }
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnStoreHouseReceipt = NewStorehouseReceiptForSHRReturn.OffOnStorehouseReceipt;

                            //dAllPriceOnProductModel -= dOffOnStoreHouseReceipt;

                            if (dOffOnStoreHouseReceipt != 0)
                            {
                                if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND"))
                                {
                                    clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND").AccountingHeadId;
                                }


                                clsDocumentDetails documentDetailsOffOnFactorCreditor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber=Document.review
                                };
                                documentDetailsOffOnFactorCreditor.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsOffOnFactorCreditor.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;

                                documentDetailsOffOnFactorCreditor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی حواله خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                documentDetailsOffOnFactorCreditor.DebtorAmount = dOffOnStoreHouseReceipt;
                                documentDetailsOffOnFactorCreditor.CreditorAmount = 0;
                                documentDetailsOffOnFactorCreditor.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnFactorCreditor);

                                //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorCreditor = new clsStorehouseReceiptDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsOffOnFactorCreditor.ID,
                                //    StorehouseReceiptId = StorehouseReceiptId
                                //};
                                //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorCreditor);

                                ///تخفیف روی فاکتور بستانکاری
                                if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC"))
                                {
                                    clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;
                                }

                                clsDocumentDetails documentDetailsOffOnFactorDebtor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                    InsertDateTime = dateTimeNow,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber=Document.review
                                };
                                documentDetailsOffOnFactorDebtor.AccountingHeadId = currentAccountingHeadId;
                                //documentDetails1.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;

                                documentDetailsOffOnFactorDebtor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت تخفیف روی حواله خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                documentDetailsOffOnFactorDebtor.DebtorAmount = 0;
                                documentDetailsOffOnFactorDebtor.CreditorAmount = dOffOnStoreHouseReceipt;
                                documentDetailsOffOnFactorDebtor.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnFactorDebtor);

                                //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorDebtor = new clsStorehouseReceiptDocumentDetails
                                //{
                                //    DocumentDetailsId = documentDetailsOffOnFactorDebtor.ID,
                                //    StorehouseReceiptId = StorehouseReceiptId
                                //};
                                //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorDebtor);
                            }
                        }
                        #endregion


                        if (dAllPriceOnProductModel != 0)
                        {

                            if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRD"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRD");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRD").AccountingHeadId;
                            }


                            clsDocumentDetails documentDetails = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = storeHouseReceipt.UserInfoId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber=Document.review
                            };
                            documentDetails.AccountingHeadId = currentAccountingHeadId;
                            documentDetails.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                            documentDetails.CreditorAmount = 0;
                            documentDetails.DebtorAmount = dAllPriceOnProductModel;
                            documentDetails.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetails);
                        }
                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails = new clsStorehouseReceiptDocumentDetails
                        //{
                        //    DocumentDetailsId = documentDetails.ID,
                        //    StorehouseReceiptId = StorehouseReceiptId
                        //};
                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails);

                        /////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        ///چون ترکیبی میباشد در چندین رکورد درج میگردد
                        decimal dPriceCreditor = 0;
                        List<clsStoreHouseReceiptPayingTypeMixed> lstStoreHouseReceiptPayingTypeMixed =
                            _context.StoreHouseReceiptPayingTypeMixeds.Include(x => x.StoreHouseReceiptPayingTypeMixedChequePapers).ThenInclude(x => x.ChequePaper).Where(x => x.StoreHouseReceiptId == StoreHouseReceiptId).ToList();
                        if (lstStoreHouseReceiptPayingTypeMixed.Count != 0)
                        //if (storeHouseReceipt.StoreHouseReceiptPayingTypeMixeds != null)
                        {
                            //List<clsStoreHouseReceiptPayingTypeMixed> lstStoreHouseReceiptPayingTypeMixed = storeHouseReceipt.StoreHouseReceiptPayingTypeMixeds.ToList();
                            string strQuestionAbb = "";
                            foreach (var PayingTypeMixed in lstStoreHouseReceiptPayingTypeMixed)
                            {
                                string strPayingTypeName = PayingTypeMixed.PayingType.Name.ToLower();
                                switch (strPayingTypeName)
                                {
                                    case "creditor":
                                        strQuestionAbb = "CAHSRRD";
                                        break;
                                    case "cash":
                                        strQuestionAbb = "CAHSRDPCASHT";
                                        break;
                                    case "pos":
                                        strQuestionAbb = "CAHSRDPPOST";
                                        break;
                                    case "carttocart":
                                        strQuestionAbb = "CAHSRDPSENDCT";
                                        break;
                                    case "cheque":
                                        strQuestionAbb = "CAHSRDPCHEQUET";
                                        break;
                                }

                                currentAccountingHeadId = PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds != null ? PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb) ?
                                    PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId
                                    : lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId;

                                if (strPayingTypeName == "creditor")
                                {
                                    dPriceCreditor = PayingTypeMixed.ValuePrice;

                                }
                                if (strPayingTypeName == "cash" || strPayingTypeName == "pos" || strPayingTypeName == "carttocart")
                                {
                                    if (PayingTypeMixed.ValuePrice != 0)
                                    {
                                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                        {
                                            DocumentId = Document.ID,
                                            CreatorId = gCurrentId,
                                            UserInfoId = null,
                                            InsertDateTime = dateTimeNow,
                                            Review = lngDDReview,
                                            //DocumentReviewNumber=Document.review
                                        };
                                        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                        documentDetails1.Description =
                                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                            "<div><span>" + UserFullName + "</span></div>" +
                                            "<div><span> مبلغ " + PayingTypeMixed.ValuePrice + "</span></div>" +
                                            "<div><span> بابت خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                                        documentDetails1.CreditorAmount = 0;
                                        documentDetails1.DebtorAmount = PayingTypeMixed.ValuePrice;
                                        documentDetails1.Order = OrderDebtor++;
                                        _context.DocumentDetailses.Add(documentDetails1);
                                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                                        //{
                                        //    DocumentDetailsId = documentDetails1.ID,
                                        //    StorehouseReceiptId = StorehouseReceiptId
                                        //};
                                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                                    }
                                }
                                //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بدهکاری ثبت میگردد
                                else if (strPayingTypeName == "cheque")
                                {
                                    if (PayingTypeMixed.StoreHouseReceiptPayingTypeMixedChequePapers != null)
                                    {

                                        foreach (var PayingTypeMixedChequePapers in PayingTypeMixed.StoreHouseReceiptPayingTypeMixedChequePapers)
                                        {
                                            if (PayingTypeMixedChequePapers.Value != 0)
                                            {
                                                clsDocumentDetails documentDetailsCheque1 = new clsDocumentDetails
                                                {
                                                    DocumentId = Document.ID,
                                                    CreatorId = gCurrentId,
                                                    UserInfoId = null,
                                                    InsertDateTime = dateTimeNow,
                                                    Review = lngDDReview,
                                                    //DocumentReviewNumber=Document.review
                                                };
                                                documentDetailsCheque1.AccountingHeadId = currentAccountingHeadId;
                                                documentDetailsCheque1.Description =
                                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                                    "<div><span>" + UserFullName + "</span></div>" +
                                                    "<div><span> بابت خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>" +
                                                    "<div><span> چک به سریال " + PayingTypeMixedChequePapers.ChequePaper.SerialNumber + " به مبلغ " + PayingTypeMixedChequePapers.Value + " تاریخ صدور " + PayingTypeMixedChequePapers.IssuanceDate.Date + " و تاریخ سررسید " + PayingTypeMixedChequePapers.DueDate.Date
                                                    + " </span></div>";
                                                documentDetailsCheque1.CreditorAmount = 0;
                                                documentDetailsCheque1.DebtorAmount = PayingTypeMixedChequePapers.Value;
                                                documentDetailsCheque1.Order = OrderDebtor++;
                                                _context.DocumentDetailses.Add(documentDetailsCheque1);
                                                //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCheque1 = new clsStorehouseReceiptDocumentDetails
                                                //{
                                                //    DocumentDetailsId = documentDetailsCheque1.ID,
                                                //    StorehouseReceiptId = StorehouseReceiptId
                                                //};
                                                //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCheque1);


                                                ///موقعی که جزییات سند درج میگردد، بایستی چک هم به جدول چک های پرداختنی جزییات سند اضافه شود
                                                clsDocumentDetailsChequePaperPaid documentDetailsChequePaperPaid1 = new clsDocumentDetailsChequePaperPaid
                                                {
                                                    InsertDateTime = dateTimeNow,
                                                    CreatorId = gCurrentId,
                                                    IsChequeOfDay = PayingTypeMixedChequePapers.IsChequeOfDay,
                                                    IssuanceDate = PayingTypeMixedChequePapers.IssuanceDate,
                                                    DocumentDetailsId = documentDetailsCheque1.ID,
                                                    Value = PayingTypeMixedChequePapers.Value,
                                                    ChequePaperId = PayingTypeMixedChequePapers.ChequePaperId,
                                                    DueDate = PayingTypeMixedChequePapers.DueDate,
                                                    DocumentDetailsReviewNumber = lngDDReview
                                                };
                                                _context.DocumentDetailsChequePaperPaids.Add(documentDetailsChequePaperPaid1);
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        decimal dAllPriceForSHRReturn = dAllPriceOnProductModel - dOffOnStoreHouseReceipt - dPriceCreditor;
                        if (dAllPriceForSHRReturn != 0)
                        {
                            if (NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRCPMixedT".ToUpper()))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = NewStorehouseReceiptForSHRReturn.AccountingHeadStorehouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRCPMixedT".ToUpper());
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRRCPMixedT".ToUpper()).AccountingHeadId;
                            }


                            clsDocumentDetails documentDetails2 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = NewStorehouseReceiptForSHRReturn.UserInfoId,
                                InsertDateTime = dateTimeNow,
                                Review = lngDDReview,
                                //DocumentReviewNumber=Document.review
                            };
                            documentDetails2.AccountingHeadId = currentAccountingHeadId;
                            //documentDetails2.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetails2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + NewStorehouseReceiptForSHRReturn.Code + "</span></div>";
                            documentDetails2.CreditorAmount = dAllPriceOnProductModel - dOffOnStoreHouseReceipt - dPriceCreditor;
                            documentDetails2.DebtorAmount = 0;
                            documentDetails2.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetails2);
                        }
                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails2 = new clsStorehouseReceiptDocumentDetails
                        //{
                        //    DocumentDetailsId = documentDetails2.ID,
                        //    StorehouseReceiptId = StorehouseReceiptId
                        //};
                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails2);

                        break;
                    }
                default:
                    break;
            }

        };
    }

}
