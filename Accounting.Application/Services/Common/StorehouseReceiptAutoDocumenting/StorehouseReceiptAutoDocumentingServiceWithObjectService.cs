using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;

internal static class StorehouseReceiptAutoDocumentingServiceWithObjectService
{
    public static void StorehouseReceiptAutoDocumentingWithObject(IDataBaseContext _context, clsStoreHouseReceipt storeHouseReceipt, Guid gCurrentId)
    {
        List<clsAccountingHead> lstAccountingHead = _context.AccountingHeads.ToList();
        //clsStoreHouseReceipt storeHouseReceipt1 = _context.StoreHouseReceipts.FirstOrDefault(x => x.ID == StorehouseReceiptId);
        //clsStoreHouseReceipt storeHouseReceipt = _context.StoreHouseReceipts
        //    .Include(x => x.OffOnStoreHouseReceiptType)
        //    .Include(x => x.AccountingHeadStoreHouseReceipts).ThenInclude(x => x.QuestionSetting)
        //    .Include(x => x.StoreHouseReceiptPayingTypeMixeds).ThenInclude(x => x.StoreHouseReceiptPayingTypeMixedChequePapers)
        //    .Include(x => x.StoreHouseReceiptPayingTypeMixeds).ThenInclude(x => x.AccountingHeadStoreHouseReceiptPayingTypeMixeds).ThenInclude(x => x.QuestionSetting)
        //    .Include(x => x.carryPriceType).DefaultIfEmpty()
        //    .Include(x => x.OffOnStoreHouseReceiptType)
        //    .Include(x => x.StorehouseReceiptChequePapers)
        //    .Include(x => x.ProductModelStoreHouseReceipts).ThenInclude(x => x.TaxAndTollType)
        //    .Include(x => x.ProductModelStoreHouseReceipts).ThenInclude(x => x.OffType)
        //    .Include(x => x.ProductModelStoreHouseReceipts).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
        //    .Include(x => x.StoreHouseReceiptPayingType)
        //    .Include(x => x.StoreHouseReceiptType)
        //    .Include(x => x.StoreHouseReceiptOtherCurrencies)
        //    .Include(x => x.UserInfo)
        //    .FirstOrDefault(x => x.ID == StorehouseReceiptId);

        if (storeHouseReceipt != null)
        {
            string UserFullName = "";
            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefaultForRecieptses = _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).ToList();

            clsBaseInfo BaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType)
                .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").FirstOrDefault();
            Guid DocumentTypeId = BaseInfo.ID;
            bool blnCheck = true;
            long number = 0;

            if (storeHouseReceipt.DocumentNumber != null && storeHouseReceipt.DocumentNumber != 0)
            {
                blnCheck = _context.Documents.Any(x => x.Number == storeHouseReceipt.DocumentNumber);
                number = storeHouseReceipt.DocumentNumber.Value;
            }
            if (blnCheck)
            {
                clsDocument lastDocument = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
                if (lastDocument != null)
                    number = lastDocument.Number + 1;
                else
                    number = 1;
            }

            if (storeHouseReceipt.UserInfo == null)
            {
                var UserInfo = _context.UserIdentities.Include(x => x.UserInfo).Where(x => x.UserInfoId == storeHouseReceipt.UserInfoId)
                    .Select(x => new
                    {
                        FullName = x.UserInfo.FirstName + " " + x.UserInfo.LastName
                    }).FirstOrDefault();
                UserFullName = UserInfo.FullName;
            }
            else
            {
                UserFullName = storeHouseReceipt.UserInfo.FirstName + " " + storeHouseReceipt.UserInfo.LastName;
            }

            clsDocument document = new clsDocument
            {
                Comment = "سند حواله انبار به شماره " + storeHouseReceipt.Code + " خرید از "
                    + UserFullName,
                CreatorId = gCurrentId,
                Date = DateTime.Now,
                Type = DocumentTypeId,
                IsTemp = false,
                Number = number,
                FactorCode = storeHouseReceipt.Code,
                IsDeleted = false,
                InsertDateTime = DateTime.Now
            };
            _context.Documents.Add(document);

            Guid currentAccountingHeadId = new Guid();
            decimal dAllPriceOfProductModel = 0;
            bool checkDivideCarryPriceBetweenProducts = false;
            //decimal dCarryPriceOffOnePM = 0;
            if (storeHouseReceipt.IsCarryPriceByOur)
            {
                //چون مقدار نحوه هزینه حمل در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                //نحوه هزینه حمل برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                //carryPriceType
                //نال برگشت میدهد
                //storeHouseReceipt.carryPriceType.Name
                clsBaseInfo BaseInfoCarryPriceType = _context.BaseInfos.FirstOrDefault(x => x.ID == storeHouseReceipt.CarryPriceTypeId);
                string CarryPriceType = BaseInfoCarryPriceType == null ? "" : BaseInfoCarryPriceType.Name;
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

            //چون مقدار نحوه پرداخت حواله در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
            //نحوه نحوه پرداخت حواله برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
            //PayingType
            //نال برگشت میدهد
            //storeHouseReceipt.StoreHouseReceiptPayingType.Name
            clsBaseInfo BaseInfoPayingType = _context.BaseInfos.FirstOrDefault(x => x.ID == storeHouseReceipt.StoreHouseReceiptPayingTypeId);
            string PayingType = BaseInfoPayingType == null ? "" : BaseInfoPayingType.Name;
            //string PayingType = storeHouseReceipt.StoreHouseReceiptPayingType.Name.ToLower();
            switch (PayingType)
            {
                ///بستانکار
                case "creditor":
                    {
                        ///
                        ///طرف بدهکار
                        ///کل اقلام موجود در فاکتور بایستی بدهکار شوند
                        long order = 2;
                        foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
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
                                storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                                storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                            };
                            documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetails1.DebtorAmount = dPriceOfEverProductModel;
                            documentDetails1.CreditorAmount = 0;
                            documentDetails1.Order = order++;
                            _context.DocumentDetailses.Add(documentDetails1);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetails1.ID,
                                StorehouseReceiptId = storeHouseReceipt.ID
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);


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
                                clsDocumentDetails documentDetailsTaxAndToll2 = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                };
                                documentDetailsTaxAndToll2.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsTaxAndToll2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید از " + UserFullName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetailsTaxAndToll2.DebtorAmount = dTaxAndToll;
                                documentDetailsTaxAndToll2.CreditorAmount = 0;
                                documentDetailsTaxAndToll2.Order = order++;
                                _context.DocumentDetailses.Add(documentDetailsTaxAndToll2);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll2 = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsTaxAndToll2.ID,
                                    StorehouseReceiptId = storeHouseReceipt.ID
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsTaxAndToll2);

                                dAllPriceOfProductModel += dTaxAndToll;
                            }
                        }
                        ////بدهکار
                        ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                        if (storeHouseReceipt.OffOnStoreHouseReceipt != 0)
                        {
                            decimal dOffOnStoreHouseReceipt = 0;

                            //چون مقدار نوع تخفیف در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                            //نوع تخفیف برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                            //OffOnStoreHouseReceiptType
                            //نال برگشت میدهد
                            //storeHouseReceipt.OffOnStoreHouseReceiptType.Name
                            clsBaseInfo BaseInfoOffOnStoreHouseReceiptType = _context.BaseInfos.FirstOrDefault(x => x.ID == storeHouseReceipt.OffOnStoreHouseReceiptTypeId);
                            string offOnStoreHouseReceiptTypeName = BaseInfoOffOnStoreHouseReceiptType == null ? "%" : BaseInfoOffOnStoreHouseReceiptType.Name;
                            //string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                                dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;

                            currentAccountingHeadId =
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                            };
                            documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails1.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetails1.DebtorAmount = dOffOnStoreHouseReceipt;
                            documentDetails1.CreditorAmount = 0;
                            documentDetails1.Order = order++;
                            _context.DocumentDetailses.Add(documentDetails1);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetails1.ID,
                                StorehouseReceiptId = storeHouseReceipt.ID
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);
                        }
                        if (storeHouseReceipt.IsCarryPriceByOur)
                        {
                            //چون مقدار نحوه هزینه حمل در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                            //نحوه هزینه حمل برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                            //carryPriceType
                            //نال برگشت میدهد
                            //storeHouseReceipt.carryPriceType.Name
                            clsBaseInfo BaseInfoCarryPriceType = _context.BaseInfos.FirstOrDefault(x => x.ID == storeHouseReceipt.CarryPriceTypeId);
                            string CarryPriceType = BaseInfoCarryPriceType == null ? "" : BaseInfoCarryPriceType.Name;
                            //string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                            ///بدهکار
                            ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                            if (CarryPriceType.ToLower() == "be calculated separately")
                            {
                                currentAccountingHeadId =
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                documentDetails1.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                    "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                                documentDetails1.CreditorAmount = 0;
                                documentDetails1.Order = order;
                                _context.DocumentDetailses.Add(documentDetails1);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetails1.ID,
                                    StorehouseReceiptId = storeHouseReceipt.ID
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                                dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                            }
                        }
                        /////
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        currentAccountingHeadId =
                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = storeHouseReceipt.UserInfoId,
                        };
                        documentDetails.AccountingHeadId = currentAccountingHeadId;
                        documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                        documentDetails.CreditorAmount = dAllPriceOfProductModel;
                        documentDetails.DebtorAmount = 0;
                        documentDetails.Order = 1;
                        _context.DocumentDetailses.Add(documentDetails);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails.ID,
                            StorehouseReceiptId = storeHouseReceipt.ID
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails);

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
                            if (storeHouseReceipt.StorehouseReceiptChequePapers != null)
                            {
                                order += storeHouseReceipt.StorehouseReceiptChequePapers.Count - 1;
                            }
                        }
                        ///
                        ///طرف بدهکار
                        ///کل اقلام موجود در فاکتور بایستی بدهکار شوند
                        foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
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
                                storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                                storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                            clsDocumentDetails documentDetailsTaxAndToll1 = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                            };
                            documentDetailsTaxAndToll1.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsTaxAndToll1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید " + item.ProductModel.Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetailsTaxAndToll1.DebtorAmount = dPriceOfEverProductModel;
                            documentDetailsTaxAndToll1.CreditorAmount = 0;
                            documentDetailsTaxAndToll1.Order = order++;
                            _context.DocumentDetailses.Add(documentDetailsTaxAndToll1);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll1 = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsTaxAndToll1.ID,
                                StorehouseReceiptId = storeHouseReceipt.ID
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
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                };
                                documentDetailsTaxAndToll.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsTaxAndToll.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید از " + UserFullName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetailsTaxAndToll.DebtorAmount = dTaxAndToll;
                                documentDetailsTaxAndToll.CreditorAmount = 0;
                                documentDetailsTaxAndToll.Order = order++;
                                _context.DocumentDetailses.Add(documentDetailsTaxAndToll);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsTaxAndToll.ID,
                                    StorehouseReceiptId = storeHouseReceipt.ID
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsTaxAndToll);

                                dAllPriceOfProductModel += dTaxAndToll;
                            }
                        }
                        ////بدهکار
                        ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                        if (storeHouseReceipt.OffOnStoreHouseReceipt != 0)
                        {
                            decimal dOffOnStoreHouseReceipt = 0;

                            //چون مقدار نوع تخفیف در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                            //نوع تخفیف برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                            //OffOnStoreHouseReceiptType
                            //نال برگشت میدهد
                            //storeHouseReceipt.OffOnStoreHouseReceiptType.Name
                            clsBaseInfo BaseInfoOffOnStoreHouseReceiptType = _context.BaseInfos.FirstOrDefault(x => x.ID == storeHouseReceipt.OffOnStoreHouseReceiptTypeId);
                            string offOnStoreHouseReceiptTypeName = BaseInfoOffOnStoreHouseReceiptType == null ? "%" : BaseInfoOffOnStoreHouseReceiptType.Name;

                            //string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                                dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;

                            currentAccountingHeadId =
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                            clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                            };
                            documentDetailsOff.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOff.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetailsOff.DebtorAmount = dOffOnStoreHouseReceipt;
                            documentDetailsOff.CreditorAmount = 0;
                            documentDetailsOff.Order = order++;
                            _context.DocumentDetailses.Add(documentDetailsOff);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOff = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOff.ID,
                                StorehouseReceiptId = storeHouseReceipt.ID
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOff);
                        }
                        if (storeHouseReceipt.IsCarryPriceByOur)
                        {
                            //چون مقدار نحوه هزینه حمل در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                            //نحوه هزینه حمل برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                            //carryPriceType
                            //نال برگشت میدهد
                            //storeHouseReceipt.carryPriceType.Name
                            clsBaseInfo BaseInfoCarryPriceType = _context.BaseInfos.FirstOrDefault(x => x.ID == storeHouseReceipt.CarryPriceTypeId);
                            string CarryPriceType = BaseInfoCarryPriceType == null ? "" : BaseInfoCarryPriceType.Name;
                            //string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                            ///بدهکار
                            ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                            if (CarryPriceType.ToLower() == "be calculated separately")
                            {
                                currentAccountingHeadId =
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                };
                                documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsCarry.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                    "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetailsCarry.DebtorAmount = storeHouseReceipt.CarryPrice;
                                documentDetailsCarry.CreditorAmount = 0;
                                documentDetailsCarry.Order = order;
                                _context.DocumentDetailses.Add(documentDetailsCarry);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsCarry.ID,
                                    StorehouseReceiptId = storeHouseReceipt.ID
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                            }
                        }
                        /////
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        long order1 = 1;
                        currentAccountingHeadId =
                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = storeHouseReceipt.UserInfoId,
                        };
                        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                        documentDetails1.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                        documentDetails1.CreditorAmount = dAllPriceOfProductModel;
                        documentDetails1.DebtorAmount = 0;
                        documentDetails1.Order = order1++;
                        _context.DocumentDetailses.Add(documentDetails1);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails1.ID,
                            StorehouseReceiptId = storeHouseReceipt.ID
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                        /////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        currentAccountingHeadId =
                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                        clsDocumentDetails documentDetailsAllPrice = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = storeHouseReceipt.UserInfoId,
                        };
                        documentDetailsAllPrice.AccountingHeadId = currentAccountingHeadId;
                        documentDetailsAllPrice.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                        documentDetailsAllPrice.CreditorAmount = 0;
                        documentDetailsAllPrice.DebtorAmount = dAllPriceOfProductModel;
                        documentDetailsAllPrice.Order = order1++;
                        _context.DocumentDetailses.Add(documentDetailsAllPrice);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsAllPrice = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetailsAllPrice.ID,
                            StorehouseReceiptId = storeHouseReceipt.ID
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsAllPrice);
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        //چک
                        if (PayingType == "cheque")
                        {
                            if (storeHouseReceipt.StorehouseReceiptChequePapers != null)
                            {
                                //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بستانکاری ثبت میگردد
                                foreach (var cheque in storeHouseReceipt.StorehouseReceiptChequePapers)
                                {
                                    currentAccountingHeadId =
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ?
                                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                                    clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = storeHouseReceipt.UserInfoId,
                                    };
                                    documentDetailsCheque.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCheque.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span>" + UserFullName + "</span></div>" +
                                        "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>" +
                                        "<div><span> چک به سریال " + cheque.ChequePaper.SerialNumber + " به مبلغ " + cheque.Value + " تاریخ صدور " + cheque.IssuanceDate + " و تاریخ سررسید " + cheque.DueDate
                                        + " </span></div>";
                                    documentDetailsCheque.CreditorAmount = cheque.Value;
                                    documentDetailsCheque.DebtorAmount = 0;
                                    documentDetailsCheque.Order = order1++;
                                    _context.DocumentDetailses.Add(documentDetailsCheque);

                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCheque = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCheque.ID,
                                        StorehouseReceiptId = storeHouseReceipt.ID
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
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ?
                            storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                            lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                            clsDocumentDetails documentDetailsOther = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                            };
                            documentDetailsOther.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOther.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetailsOther.CreditorAmount = dAllPriceOfProductModel;
                            documentDetailsOther.DebtorAmount = 0;
                            documentDetailsOther.Order = order1;
                            _context.DocumentDetailses.Add(documentDetailsOther);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOther = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOther.ID,
                                StorehouseReceiptId = storeHouseReceipt.ID
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOther);

                            break;
                        }
                        break;
                    }
                ///ترکیبی
                case "mixed":
                    {
                        long order = 1000;
                        ///
                        ///طرف بدهکار
                        ///کل اقلام موجود در فاکتور بایستی بدهکار شوند
                        foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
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
                                storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()) ?
                                storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId :
                                lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;
                            clsDocumentDetails documentDetailsMixed = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                            };
                            documentDetailsMixed.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsMixed.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetailsMixed.DebtorAmount = dPriceOfEverProductModel;
                            documentDetailsMixed.CreditorAmount = 0;
                            documentDetailsMixed.Order = order++;
                            _context.DocumentDetailses.Add(documentDetailsMixed);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsMixed = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsMixed.ID,
                                StorehouseReceiptId = storeHouseReceipt.ID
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
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                documentDetails1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> خرید از " + UserFullName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetails1.DebtorAmount = dTaxAndToll;
                                documentDetails1.CreditorAmount = 0;
                                documentDetails1.Order = order++;
                                _context.DocumentDetailses.Add(documentDetails1);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetails1.ID,
                                    StorehouseReceiptId = storeHouseReceipt.ID
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                                dAllPriceOfProductModel += dTaxAndToll;
                            }
                        }
                        ////بدهکار
                        ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                        if (storeHouseReceipt.OffOnStoreHouseReceipt != 0)
                        {
                            decimal dOffOnStoreHouseReceipt = 0;

                            //چون مقدار نوع تخفیف در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                            //نوع تخفیف برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                            //OffOnStoreHouseReceiptType
                            //نال برگشت میدهد
                            //storeHouseReceipt.OffOnStoreHouseReceiptType.Name
                            clsBaseInfo BaseInfoOffOnStoreHouseReceiptType = _context.BaseInfos.FirstOrDefault(x => x.ID == storeHouseReceipt.OffOnStoreHouseReceiptTypeId);
                            string offOnStoreHouseReceiptTypeName = BaseInfoOffOnStoreHouseReceiptType == null ? "%" : BaseInfoOffOnStoreHouseReceiptType.Name;
                            //string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                                dOffOnStoreHouseReceipt = dAllPriceOfProductModel * (storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;
                            currentAccountingHeadId =
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()) ?
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;
                            clsDocumentDetails documentDetails1 = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = storeHouseReceipt.UserInfoId,
                            };
                            documentDetails1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails1.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetails1.DebtorAmount = dOffOnStoreHouseReceipt;
                            documentDetails1.CreditorAmount = 0;
                            documentDetails1.Order = order++;
                            _context.DocumentDetailses.Add(documentDetails1);
                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetails1.ID,
                                StorehouseReceiptId = storeHouseReceipt.ID
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);
                        }
                        if (storeHouseReceipt.IsCarryPriceByOur)
                        {
                            //چون مقدار نحوه هزینه حمل در حین ویرایش ممکن است توسط کاربر تغییر یابد، در نتیجه موقع جوین با بیس اینفو
                            //نحوه هزینه حمل برگشت نمیشود، بایستی دوباره از کانتکس دریافت گردد، طبق آی دی تغییر یافته
                            //موقع استفاده از کد زیر یا خطا مواجه میشود چون 
                            //carryPriceType
                            //نال برگشت میدهد
                            //storeHouseReceipt.carryPriceType.Name
                            clsBaseInfo BaseInfoCarryPriceType = _context.BaseInfos.FirstOrDefault(x => x.ID == storeHouseReceipt.CarryPriceTypeId);
                            string CarryPriceType = BaseInfoCarryPriceType == null ? "" : BaseInfoCarryPriceType.Name;
                            //string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                            ///بدهکار
                            ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                            if (CarryPriceType.ToLower() == "be calculated separately")
                            {
                                currentAccountingHeadId =
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                                    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                                clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                documentDetails1.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                                    "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                                documentDetails1.CreditorAmount = 0;
                                documentDetails1.Order = order;
                                _context.DocumentDetailses.Add(documentDetails1);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetails1.ID,
                                    StorehouseReceiptId = storeHouseReceipt.ID
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                                dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                            }
                        }
                        /////
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        ///
                        long order1 = 1;
                        currentAccountingHeadId =
                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = storeHouseReceipt.UserInfoId,
                        };
                        documentDetails.AccountingHeadId = currentAccountingHeadId;
                        documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                        documentDetails.CreditorAmount = dAllPriceOfProductModel;
                        documentDetails.DebtorAmount = 0;
                        documentDetails.Order = order1++;
                        _context.DocumentDetailses.Add(documentDetails);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails.ID,
                            StorehouseReceiptId = storeHouseReceipt.ID
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails);
                        /////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        currentAccountingHeadId =
                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                        clsDocumentDetails documentDetails2 = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = storeHouseReceipt.UserInfoId,
                        };
                        documentDetails2.AccountingHeadId = currentAccountingHeadId;
                        documentDetails2.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                        documentDetails2.CreditorAmount = 0;
                        documentDetails2.DebtorAmount = dAllPriceOfProductModel;
                        documentDetails2.Order = order1++;
                        _context.DocumentDetailses.Add(documentDetails2);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails2 = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails2.ID,
                            StorehouseReceiptId = storeHouseReceipt.ID
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails2);
                        /////
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        ///چون ترکیبی میباشد در چندین رکورد درج میگردد
                        if (storeHouseReceipt.StoreHouseReceiptPayingTypeMixeds != null)
                        {
                            List<clsStoreHouseReceiptPayingTypeMixed> lstStoreHouseReceiptPayingTypeMixed = storeHouseReceipt.StoreHouseReceiptPayingTypeMixeds.ToList();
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
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                };
                                documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                if (strPayingTypeName == "creditor" || strPayingTypeName == "cash" || strPayingTypeName == "pos" || strPayingTypeName == "carttocart")
                                {
                                    documentDetails1.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span>" + UserFullName + "</span></div>" +
                                        "<div><span> مبلغ " + PayingTypeMixed.ValuePrice + "</span></div>" +
                                        "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetails1.CreditorAmount = PayingTypeMixed.ValuePrice;
                                    documentDetails1.DebtorAmount = 0;
                                    documentDetails1.Order = order1++;
                                    _context.DocumentDetailses.Add(documentDetails1);

                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails1.ID,
                                        StorehouseReceiptId = storeHouseReceipt.ID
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
                                                DocumentId = document.ID,
                                                CreatorId = gCurrentId,
                                                UserInfoId = storeHouseReceipt.UserInfoId,
                                            };
                                            documentDetailsCheque1.Description =
                                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                                "<div><span>" + UserFullName + "</span></div>" +
                                                "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>" +
                                                "<div><span> چک به سریال " + PayingTypeMixedChequePapers.ChequePaper.SerialNumber + " به مبلغ " + PayingTypeMixedChequePapers.Value + " تاریخ صدور " + PayingTypeMixedChequePapers.IssuanceDate + " و تاریخ سررسید " + PayingTypeMixedChequePapers.DueDate
                                                + " </span></div>";
                                            documentDetailsCheque1.CreditorAmount = PayingTypeMixedChequePapers.Value;
                                            documentDetailsCheque1.DebtorAmount = 0;
                                            documentDetailsCheque1.Order = order1++;
                                            _context.DocumentDetailses.Add(documentDetailsCheque1);

                                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCheque1 = new clsStorehouseReceiptDocumentDetails
                                            {
                                                DocumentDetailsId = documentDetailsCheque1.ID,
                                                StorehouseReceiptId = storeHouseReceipt.ID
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
}