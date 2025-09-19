using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Services.Common.StorehouseReceiptAutoDocumentingUpdate;
using Accounting.Application.Services.Common.SellFactorAutoDocumentingUpdate;
using Accounting.Domain.Entities.Product;
using Accounting.Common.Constants;
using Accounting.Domain.Entities.BaseInfo;


namespace Accounting.Application.Services.Common.StorehouseReceiptAutoDocumenting;
public class StorehouseReceiptAutoDocumentingUpdateService
{
    private static List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto>
            GetPropertySubPropertyNames1(List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto> lstPSIds)
    {
        List<GetAllProductModelPropertySubPropertyForSellFactorAutoDto> lstPMPS =
            new List<GetAllProductModelPropertySubPropertyForSellFactorAutoDto>();
        foreach (var item in lstPSIds)
        {
            GetAllProductModelPropertySubPropertyForSellFactorAutoDto? PS
                = new GetAllProductModelPropertySubPropertyForSellFactorAutoDto();

            if (!lstPMPS.Any(x => x.PropertyId == item.PropertyId))
            {
                List<string> str = new List<string>();
                str.Add(item.SubPropertyName);
                PS.PropertyId = item.PropertyId;
                PS.PropertyName = item.PropertyName;
                PS.lstSubPropertyName = str;
                lstPMPS.Add(PS);
            }
            else
            {
                PS = lstPMPS.Where(x => x.PropertyId == item.PropertyId).FirstOrDefault();
                PS.lstSubPropertyName.Add(item.SubPropertyName);
            }
        }

        List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto> lstPMPSString =
            new List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto>();
        foreach (var P in lstPMPS)
        {
            string SubPropertys = "";
            for (int i = 0; i <= P.lstSubPropertyName.Count - 1; i++)
            {
                if ((i + 1) != P.lstSubPropertyName.Count)
                {
                    SubPropertys += P.lstSubPropertyName[i] + " , ";
                }
                else
                    SubPropertys += P.lstSubPropertyName[i];
            }
            GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto PSString =
                new GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto();
            PSString.PropertyName = P.PropertyName;
            PSString.SubPropertyNames = SubPropertys;
            lstPMPSString.Add(PSString);
        }
        return lstPMPSString;
    }

    private static void AddDetailed(IDataBaseContext _context, clsAccountingHead? CurrentAH, clsDocumentDetails documentDetails, DateTime dateTimeNow, Guid gCurrentId,
    decimal dSize, string strPS, clsProductModelStoreHouseReceipt? item, decimal dWeight)
    {
        if (CurrentAH.IsDetailed)
        {
            clsDocumentDetailsRequiredDetailedValue documentDetailsRequiredDetailedValue = new clsDocumentDetailsRequiredDetailedValue
            {
                InsertDateTime = dateTimeNow,
                CreatorId = gCurrentId,
                DocumentDetailsId = documentDetails.ID
            };

            if (CurrentAH.AccountingHeadRequiredDetaileds != null)
            {
                if (CurrentAH.AccountingHeadRequiredDetaileds.IsColor)
                    documentDetailsRequiredDetailedValue.Color = "";
                if (CurrentAH.AccountingHeadRequiredDetaileds.IsSize)
                    documentDetailsRequiredDetailedValue.Size = dSize.ToString();
                if (CurrentAH.AccountingHeadRequiredDetaileds.IsProperties)
                    documentDetailsRequiredDetailedValue.Properties = strPS;
                if (CurrentAH.AccountingHeadRequiredDetaileds.IsProductModelStockCount)
                    documentDetailsRequiredDetailedValue.ProductModelStockCount = item.AllCount;
                if (CurrentAH.AccountingHeadRequiredDetaileds.IsProductModelStock)
                {
                    documentDetailsRequiredDetailedValue.ProductModelStockId = item.ProductModelId;
                    documentDetailsRequiredDetailedValue.ProductName = item.ProductModel.Product.Name + " - " + item.ProductModel.Name;

                }
                if (CurrentAH.AccountingHeadRequiredDetaileds.IsWeight)
                    documentDetailsRequiredDetailedValue.Weight = dWeight.ToString();
                if (CurrentAH.AccountingHeadRequiredDetaileds.IsStorehouse)
                    documentDetailsRequiredDetailedValue.Storehouse = "";
                if (CurrentAH.AccountingHeadRequiredDetaileds.IsAccountNumber)
                    documentDetailsRequiredDetailedValue.AccountingNumber = "";

                _context.DocumentDetailsRequiredDetailedValues.Add(documentDetailsRequiredDetailedValue);
            }
        }
    }

    public static void StorehouseReceiptAutoDocumenting(IDataBaseContext _context, Guid StorehouseReceiptId, clsDocument Document, long lngDDReview,
        string UserFullName, Guid gCurrentId, DateTime _dateTimeNow, Guid LanguageId)
    {

        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        clsBaseInfo BaseInfo =
            _context.BaseInfos.Include(x => x.BaseInfoTranslates).First(x => x.ID == CurrentCurrencyId);
        string CurrentCurrencyName = BaseInfo.Name;

        //در صورتی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
        bool blnIsDoneCurrencyRound = false;
        if (CurrentCurrencyName.ToLower() == "rial")
        {
            blnIsDoneCurrencyRound = true;
        }

        List<clsAccountingHead> lstAccountingHead = _context.AccountingHeads.ToList();
        int OrderCreditor = 1;
        int OrderAllCreditor = 1000;
        int OrderCarryCreditor = 2000;
        int OrderOffOnEverPMC = 3000;
        int OrderCreditorPM = 4000;
        int OrderDebtorPM = 5000;
        int OrderDebtor = 6000;
        int OrderAllDebtor = 7000;
        int OrderCarryDebtor = 8000;
        int OrderOffOnEverPMD = 9000;

        Guid? AccountingHeadUserId = null;

        var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
        var qry = _context.StoreHouseReceipts
                    .Include(x => x.StoreHouseReceiptOtherCurrencies).ThenInclude(x => x.CurrencyType)
                    .Include(x => x.ProductModelStoreHouseReceipts).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
                    .Include(x => x.StorehouseReceiptChequePapers).ThenInclude(x => x.ChequePaper)
                    .Where(x => x.ID == StorehouseReceiptId)
            .Select(x => new StorehouseRecieptClassUpdate
            {
                ID = x.ID,
                Code = x.Code,
                UserInfoId = x.UserInfoId,
                UserInfo = x.UserInfo,
                IsCarryPriceByOur = x.IsCarryPriceByOur,
                carryPriceType = x.carryPriceType,
                CarryPrice = x.CarryPrice,
                CarryPriceInBaseCurrency = x.CarryPriceInBaseCurrency,
                OffOnStoreHouseReceipt = x.OffOnStoreHouseReceipt,
                OffOnStoreHouseReceiptInBaseCurrency = x.OffOnStoreHouseReceiptInBaseCurrency,
                OffOnStoreHouseReceiptTypeId = x.OffOnStoreHouseReceiptTypeId,
                OffOnStoreHouseReceiptType = x.OffOnStoreHouseReceiptType,
                OffOnStoreHouseReceiptTypeName = x.OffOnStoreHouseReceiptType.Name,
                StoreHouseReceiptType = x.StoreHouseReceiptType,
                StoreHouseReceiptPayingTypeId = x.StoreHouseReceiptPayingTypeId,
                StoreHouseReceiptPayingType = x.StoreHouseReceiptPayingType,
                DocumentNumber = x.DocumentNumber,
                NumOfDoc = x.NumOfDoc,
                OtherCurrency = x.StoreHouseReceiptOtherCurrencies.FirstOrDefault(),
                ProductModelStoreHouseReceipts = x.ProductModelStoreHouseReceipts,
                AccountingHeadStoreHouseReceipts = x.AccountingHeadStoreHouseReceipts.ToList(),
                StoreHouseReceiptPayingTypeMixeds = x.StoreHouseReceiptPayingTypeMixeds.Select(PT => new clsStoreHouseReceiptPayingTypeMixed
                {
                    PayingType = PT.PayingType,
                    ValuePrice = PT.ValuePrice,
                    NumOfDoc = PT.NumOfDoc,
                    AccountingHeadStoreHouseReceiptPayingTypeMixeds = PT.AccountingHeadStoreHouseReceiptPayingTypeMixeds.ToList(),
                    StoreHouseReceiptPayingTypeMixedChequePapers = PT.StoreHouseReceiptPayingTypeMixedChequePapers.ToList()
                }).ToList(),
                StoreHouseReceiptOtherCurrencies = x.StoreHouseReceiptOtherCurrencies.ToList(),
                StorehouseReceiptChequePapers = x.StorehouseReceiptChequePapers.ToList()
            }).AsQueryable();

        StorehouseRecieptClassUpdate? storeHouseReceipt = qry.FirstOrDefault();
        if (storeHouseReceipt != null)
        {
            bool blnHasOtherCurrency = false;
            if (storeHouseReceipt.OtherCurrency != null)
            {
                blnHasOtherCurrency = true;
                //string OtherCurrencyName = storeHouseReceipt.OtherCurrency != null ? storeHouseReceipt.OtherCurrency.CurrencyType.Name : "";
                //if (OtherCurrencyName.ToLower() != "rial")
                //{
                //    blnIsDoneCurrencyRound = false;
                //}
                //else if (OtherCurrencyName.ToLower() == "rial")
                //{
                //    blnIsDoneCurrencyRound = true;
                //}
            }

            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefaultForRecieptses = _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).ToList();
            clsAccountingHead CurrentAH = new clsAccountingHead();

            Guid currentAccountingHeadId = Guid.NewGuid();
            decimal dAllPriceOnProductModel = 0;
            decimal dAllBuyPriceOnEverProductModel = 0;
            decimal dSumOffOnEverProductModel = 0;

            bool checkDivideCarryPriceBetweenProducts = false;

            Guid currentAccountingHeadBuyPriceId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCSS").AccountingHeadId;
            bool? blnAnswerBool = _context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

            string PayingType = storeHouseReceipt.StoreHouseReceiptPayingType.Name.ToLower();
            switch (PayingType)
            {
                ///بستانکار
                case "creditor":
                    {
                        ///
                        ///طرف بدهکار
                        ///کل اقلام موجود در فاکتور بایستی بدهکار شوند
                        //long order = 2;
                        decimal dAllTaxAndToll = 0;
                        foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
                        {
                            decimal dCarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            decimal dBuyPrice = item.BuyPrice;
                            decimal dOff = item.Off;
                            if (blnHasOtherCurrency)
                            {
                                dCarryPrice = item.CarryPriceInBaseCurrency == null ? 0 : item.CarryPriceInBaseCurrency.Value;
                                dBuyPrice = item.BuyPriceInBaseCurrency;
                                dOff = item.OffInBaseCurrency;
                            }


                            #region PropertySubPropertyItem
                            List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto> lstPMSPSIds =
                                        item.ProductModel.ProductModelPropertySubProperties == null ?
                                        new List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto>() :
                                        item.ProductModel.ProductModelPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto
                                        {
                                            PropertyId = xx.PropertySubProperty.PropertyId,
                                            PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                                xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                                xx.PropertySubProperty.Property.Name,
                                            SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                                xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                                xx.PropertySubProperty.SubProperty.Name,
                                            InsertDateTime = xx.PropertySubProperty.InsertDateTime
                                        }).OrderBy(x => x.InsertDateTime).ToList();


                            string strPS = "";
                            if (lstPMSPSIds.Count != 0)
                            {
                                List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto> PSIds =
                                    lstPMSPSIds.Count != 0 ? GetPropertySubPropertyNames1(lstPMSPSIds) : new List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto>();
                                if (PSIds.Count != 0)
                                {
                                    foreach (var item1 in PSIds)
                                    {
                                        strPS += item1.PropertyName + " : " + item1.SubPropertyNames;
                                    }
                                }
                            }

                            decimal dSize = 0;
                            decimal dWeight = 0;
                            clsProductModelUnit? PMUnit = item.ProductModel.ProductModelUnits != null ?
                                item.ProductModel.ProductModelUnits.First() : null;

                            if (PMUnit != null)
                            {
                                clsProductModelUnitSize? productModelUnitSize = PMUnit.ProductModelUnitSizes.FirstOrDefault();
                                if (productModelUnitSize != null)
                                {
                                    dSize = productModelUnitSize.length != 0 ? productModelUnitSize.length : 1 *
                                           productModelUnitSize.Width != 0 ? productModelUnitSize.Width : 1 *
                                           productModelUnitSize.Height != 0 ? productModelUnitSize.Height : 1;

                                    dWeight = productModelUnitSize.Weight;
                                }
                            }
                            #endregion

                            //decimal CarryPrice = dCarryPrice; //item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            string ProductName = item.ProductModel.Product.Name;
                            string ProductModelName = item.ProductModel.Name;
                            string PAndPM_Name = ProductName + " - " + ProductModelName;
                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر نشود
                            decimal dPriceOnEverProductModel = dBuyPrice * item.AllCount;
                            decimal dPriceOnEverProductModelWithCarryPrice = 0;


                            //#region DocForAllBuyPrice
                            /////سند بستانکاری
                            /////به موجودی انبار اضافه میشود
                            //decimal dBuyPriceOfEverProductModel = dPriceOnEverProductModel;
                            //clsDocumentDetails documentDetailsBuyPrice2 = new clsDocumentDetails
                            //{
                            //    DocumentId = Document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = storeHouseReceipt.UserInfoId,
                            //    InsertDateTime = dateTimeNow
                            //};
                            //documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                            ////documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                            ////AccountingHeadUserId = null;

                            //documentDetailsBuyPrice2.Description =
                            //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).FirstOrDefault().Name + "</span></div>" +
                            //    "<div><span> موجودی انبار کالای خریداری شده، محصول " + PAndPM_Name + "</span></div>";
                            //documentDetailsBuyPrice2.DebtorAmount = 0;
                            //documentDetailsBuyPrice2.CreditorAmount = dBuyPriceOfEverProductModel;
                            //documentDetailsBuyPrice2.Order = OrderAllCreditor++;
                            //_context.DocumentDetailses.Add(documentDetailsBuyPrice2);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsBuyPrice1 = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsBuyPrice2.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsBuyPrice1);

                            //dAllBuyPriceOnEverProductModel += dBuyPriceOfEverProductModel;

                            //#endregion

                            #region Off
                            decimal dOffEverProductModel = 0;
                            if (blnAnswerBool != null)
                            {
                                ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
                                if (blnAnswerBool.Value)
                                {
                                    if (dOff != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            dPriceOnEverProductModel -= (dBuyPrice * item.AllCount * dOff) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * dOff) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            dPriceOnEverProductModel -= item.AllCount * dOff;
                                            dOffEverProductModel = item.AllCount * dOff;
                                        }
                                    }
                                }
                                ////اگر محاسبه مالیات قبل از اعمال تخفیف باشد
                                else
                                {
                                    if (dOff != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            //dPriceOnEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * dOff) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            //dPriceOnEverProductModel -= item.Off;
                                            dOffEverProductModel = item.AllCount * dOff;
                                        }
                                    }
                                }
                            }


                            //#region DocForOff
                            //currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;

                            //clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                            //{
                            //    DocumentId = Document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = storeHouseReceipt.UserInfoId,
                            //    InsertDateTime = dateTimeNow,
                            //    Review = lngDDReview,
                            //    //DocumentReviewNumber = Document.review

                            //};
                            //documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            ////documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                            ////AccountingHeadUserId = null;
                            //documentDetailsOffOnEverPM.Description =
                            //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            //    "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                            //    "<div><span> بابت تخفیف خرید " + item.AllCount + " " + PAndPM_Name + " به " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //documentDetailsOffOnEverPM.DebtorAmount = dOffEverProductModel;
                            //documentDetailsOffOnEverPM.CreditorAmount = 0;
                            //documentDetailsOffOnEverPM.Order = OrderOffOnEverPMD++;
                            //_context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnEverPM = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnEverPM);

                            ////////
                            /////تفصیلی روی تخفیف
                            ///////
                            //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                            //AddDetailed(_context, CurrentAH, documentDetailsOffOnEverPM, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight);

                            //dSumOffOnEverProductModel += dOffEverProductModel;
                            //#endregion

                            #endregion
                            //مجموع کل بایستی بدون مالیات و هزینه حمل جمع گردد
                            //فقط تخفیف بایستی کسر گردد
                            dAllPriceOnProductModel += dPriceOnEverProductModel;

                            dPriceOnEverProductModelWithCarryPrice = dPriceOnEverProductModel;
                            if (checkDivideCarryPriceBetweenProducts)
                            {
                                dPriceOnEverProductModelWithCarryPrice += dCarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            }

                            #region TaxAndToll
                            ///بدهکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).First(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
                                decimal? dToll = item.TollValue; //_context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                decimal? dTax = item.TaxValue; //_context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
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
                                        dTaxAndToll += item.AllCount * dToll.Value;
                                    if (dTax != null)
                                        dTaxAndToll += item.AllCount * dTax.Value;
                                }

                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dTaxAndToll = Math.Round(dTaxAndToll);
                                }

                                currentAccountingHeadId =
                                    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                                clsDocumentDetails documentDetailsTaxAndToll2 = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsTaxAndToll2.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsTaxAndToll2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span> خرید از " + UserFullName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetailsTaxAndToll2.DebtorAmount = dTaxAndToll;
                                documentDetailsTaxAndToll2.CreditorAmount = 0;
                                documentDetailsTaxAndToll2.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsTaxAndToll2);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll2 = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsTaxAndToll2.ID,
                                    StorehouseReceiptId = StorehouseReceiptId
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsTaxAndToll2);

                                dAllTaxAndToll += dTaxAndToll;
                                dAllPriceOnProductModel += dTaxAndToll;
                            }
                            #endregion


                            //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR1 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //                     && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").ToList();

                            //currentAccountingHeadId =
                            //    lstAHSHR1.Count != 0 ?
                            //    lstAHSHR1.FirstOrDefault().AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                            #region DocForEveryPM
                            if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                            //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;

                            clsDocumentDetails documentDetailsOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetailsOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOnEverPM.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;
                            documentDetailsOnEverPM.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                                dPriceOnEverProductModelWithCarryPrice = Math.Round(dPriceOnEverProductModelWithCarryPrice);
                            }

                            //در صورتی هزینه حمل بر عهده خریدار باشد
                            if (storeHouseReceipt.IsCarryPriceByOur != null)
                            {
                                if (storeHouseReceipt.IsCarryPriceByOur.Value)
                                {
                                    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                    ///بدهکار
                                    ///در صورتی که هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                    {
                                        documentDetailsOnEverPM.DebtorAmount = dPriceOnEverProductModelWithCarryPrice;

                                    }
                                    else
                                    {
                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetailsOnEverPM.DebtorAmount = dPriceOnEverProductModel;

                                    }
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                else
                                {
                                    documentDetailsOnEverPM.DebtorAmount = dPriceOnEverProductModel;
                                }
                            }
                            else
                            {
                                documentDetailsOnEverPM.DebtorAmount = dPriceOnEverProductModel;
                            }
                            documentDetailsOnEverPM.CreditorAmount = 0;
                            documentDetailsOnEverPM.Order = OrderDebtorPM++;
                            _context.DocumentDetailses.Add(documentDetailsOnEverPM);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOnEverPM = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOnEverPM.ID,
                                StorehouseReceiptId = StorehouseReceiptId
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOnEverPM);

                            #endregion

                            //////
                            ///تفصیلی روی محصول
                            /////
                            CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                            AddDetailed(_context, CurrentAH, documentDetailsOnEverPM, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight);


                        }
                        ////
                        ///
                        /// 

                        #region DocForCarry
                        //در صورتی که هزینه حمل داشته باشد
                        if (storeHouseReceipt.IsCarryPriceByOur != null)
                        {
                            decimal dSHCarryPrice = storeHouseReceipt.CarryPrice;
                            if (blnHasOtherCurrency)
                            {
                                dSHCarryPrice = storeHouseReceipt.CarryPriceInBaseCurrency;
                            }
                            //در صورتی هزینه حمل بر عهده خریدار باشد
                            if (storeHouseReceipt.IsCarryPriceByOur.Value)
                            {
                                string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                ///بدهکار
                                ///در صورتی که هزینه حمل، بین محصولات تقسیم شود
                                if (CarryPriceType.ToLower() == "divide between products")
                                {
                                    //سندی اینجا زده نمیشود
                                }
                                else
                                {
                                    //طرف بدهکار
                                    //خریدار
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB").AccountingHeadId;

                                    //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB");
                                    clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //کاربر فروشنده درج میگردد
                                        UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCarry.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarry.DebtorAmount = dSHCarryPrice;//storeHouseReceipt.CarryPrice;
                                    documentDetailsCarry.CreditorAmount = 0;
                                    documentDetailsCarry.Order = OrderCarryDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarry);
                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCarry.ID,
                                        StorehouseReceiptId = StorehouseReceiptId
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                    //////////
                                    ////////////////
                                    ///طرف بستانکار
                                    ///خریدار
                                    ///
                                    if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB"))
                                    {
                                        clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB").AccountingHeadId;
                                    }

                                    clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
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
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarryCreditor.DebtorAmount = 0;
                                    documentDetailsCarryCreditor.CreditorAmount = dSHCarryPrice;//storeHouseReceipt.CarryPrice;
                                    documentDetailsCarryCreditor.Order = OrderCarryCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                        StorehouseReceiptId = StorehouseReceiptId
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                                }
                            }
                            //در صورتی که هزینه حمل بر عهده فروشنده باشد
                            //سندی مجزا زده میشود که سرفصل انتخابی برای وقتی است که هزینه حمل بر عهده فروشنده باشد
                            else
                            {
                                //طرف بدهکار
                                //فروشنده
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS").AccountingHeadId;

                                //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS");
                                clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    //کاربر فروشنده درج میگردد
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsCarry.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                    "<div><span> هزینه حمل " + "</span></div>" +
                                    "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                documentDetailsCarry.DebtorAmount = dSHCarryPrice;//storeHouseReceipt.CarryPrice;
                                documentDetailsCarry.CreditorAmount = 0;
                                documentDetailsCarry.Order = OrderCarryDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsCarry);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsCarry.ID,
                                    StorehouseReceiptId = StorehouseReceiptId
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                //////////
                                ////////////////
                                ///طرف بستانکار
                                ///فروشنده
                                ///
                                if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS"))
                                {
                                    clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS").AccountingHeadId;
                                }

                                clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    //UserInfoId = storeHouseReceipt.UserInfoId,
                                    InsertDateTime = DateTime.Now,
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
                                    "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                documentDetailsCarryCreditor.DebtorAmount = 0;
                                documentDetailsCarryCreditor.CreditorAmount = dSHCarryPrice;//storeHouseReceipt.CarryPrice;
                                documentDetailsCarryCreditor.Order = OrderCarryCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                    StorehouseReceiptId = StorehouseReceiptId
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                            }
                        }
                        #endregion



                        //#region AllBuyPrice
                        ///////
                        ////////جمع کل بهای تمام شده بدهکار میشود
                        /////
                        //Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDSP").AccountingHeadId;
                        //clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                        //{
                        //    DocumentId = Document.ID,
                        //    CreatorId = gCurrentId,
                        //    //UserInfoId = sellFactor.UserBuyerId,
                        //    InsertDateTime = dateTimeNow
                        //};
                        //documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                        ////documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                        ////AccountingHeadUserId = null;

                        //documentDetailsBuyPrice.Description =
                        //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).FirstOrDefault().Name + "</span></div>" +
                        //    "<div><span> تامین کنندگان، برای فاکتور شماره " + storeHouseReceipt.Code + "</span></div>";
                        //documentDetailsBuyPrice.CreditorAmount = 0;
                        //documentDetailsBuyPrice.DebtorAmount = dAllBuyPriceOnEverProductModel;
                        //documentDetailsBuyPrice.Order = OrderAllDebtor++;
                        //_context.DocumentDetailses.Add(documentDetailsBuyPrice);

                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsBuyPrice = new clsStorehouseReceiptDocumentDetails
                        //{
                        //    DocumentDetailsId = documentDetailsBuyPrice.ID,
                        //    StorehouseReceiptId = StorehouseReceiptId
                        //};
                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsBuyPrice);

                        //#endregion

                        //#region SumOffOnEverPM
                        /////جمع کل تخفیفات بستانکار میشود
                        /////
                        //if (dSumOffOnEverProductModel != 0)
                        //{
                        //    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND").AccountingHeadId;
                        //    clsDocumentDetails documentDetailsAllOffOnEverPM = new clsDocumentDetails
                        //    {
                        //        DocumentId = Document.ID,
                        //        CreatorId = gCurrentId,
                        //        UserInfoId = storeHouseReceipt.UserInfoId,
                        //        InsertDateTime = dateTimeNow,
                        //        Review = lngDDReview,
                        //        //DocumentReviewNumber = Document.review

                        //    };
                        //    documentDetailsAllOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                        //    documentDetailsAllOffOnEverPM.Description =
                        //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                        //    "<div><span>" + UserFullName + "</span></div>" +
                        //    "<div><span> بابت جمع تخفیفات فروش به شماره " + storeHouseReceipt.Code + "</span></div>";
                        //    documentDetailsAllOffOnEverPM.DebtorAmount = dSumOffOnEverProductModel;
                        //    documentDetailsAllOffOnEverPM.CreditorAmount = 0;
                        //    documentDetailsAllOffOnEverPM.Order = OrderOffOnEverPMC;
                        //    _context.DocumentDetailses.Add(documentDetailsAllOffOnEverPM);

                        //    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsAllOffOnEverPM = new clsStorehouseReceiptDocumentDetails
                        //    {
                        //        DocumentDetailsId = documentDetailsAllOffOnEverPM.ID,
                        //        StorehouseReceiptId = StorehouseReceiptId
                        //    };
                        //    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsAllOffOnEverPM);

                        //}
                        //#endregion

                        #region OffOnFactor
                        //میزان تخفیف برروی فاکتور از هزینه کل کسر میشود
                        if (storeHouseReceipt.OffOnStoreHouseReceipt != 0)
                        {
                            decimal dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;
                            if (blnHasOtherCurrency)
                            {
                                dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceiptInBaseCurrency;
                            }
                            string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                            {
                                dOffOnStoreHouseReceipt = dAllPriceOnProductModel * (dOffOnStoreHouseReceipt / 100);//(storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                                }
                            }
                            //else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                            //dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;

                            dAllPriceOnProductModel -= dOffOnStoreHouseReceipt;

                            if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;
                            }


                            ///سند آن بایستی در بستانکاری ثبت گردد
                            //currentAccountingHeadId =
                            //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC") ?
                            //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId :
                            //        lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;

                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                            }
                            clsDocumentDetails documentDetailsOffOnFactorCreditor = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = storeHouseReceipt.UserInfoId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber=Document.review
                            };
                            documentDetailsOffOnFactorCreditor.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsOffOnFactorCreditor.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsOffOnFactorCreditor.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetailsOffOnFactorCreditor.DebtorAmount = 0;
                            documentDetailsOffOnFactorCreditor.CreditorAmount = dOffOnStoreHouseReceipt;
                            documentDetailsOffOnFactorCreditor.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetailsOffOnFactorCreditor);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorCreditor = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOffOnFactorCreditor.ID,
                                StorehouseReceiptId = StorehouseReceiptId
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorCreditor);

                            ///تخفیف روی فاکتور بدهکاری
                            //if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND"))
                            //{
                            //    clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND");
                            //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //    AccountingHeadUserId = currentAccountingHead.UserId;
                            //}
                            //else
                            //{
                            //    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND").AccountingHeadId;
                            //}

                            //clsDocumentDetails documentDetailsOffOnFactorDebtor = new clsDocumentDetails
                            //{
                            //    DocumentId = Document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = storeHouseReceipt.UserInfoId,
                            //    InsertDateTime = DateTime.Now,
                            //    Review = lngDDReview,
                            //    //DocumentReviewNumber=Document.review
                            //};
                            //documentDetailsOffOnFactorDebtor.AccountingHeadId = currentAccountingHeadId;
                            //documentDetails1.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            //documentDetailsOffOnFactorDebtor.Description =
                            //"<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            //"<div><span>" + UserFullName + "</span></div>" +
                            //"<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //documentDetailsOffOnFactorDebtor.DebtorAmount = dOffOnStoreHouseReceipt;
                            //documentDetailsOffOnFactorDebtor.CreditorAmount = 0;
                            //documentDetailsOffOnFactorDebtor.Order = OrderDebtor++;
                            //_context.DocumentDetailses.Add(documentDetailsOffOnFactorDebtor);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorDebtor = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsOffOnFactorDebtor.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorDebtor);
                        }
                        #endregion

                        ///وقتی هزینه حمل برعهده فروشنده است
                        //if (!storeHouseReceipt.IsCarryPriceByOur)
                        //{

                        //}
                        /////وقتی هزینه حمل برعهده خریدار است
                        //else
                        //{
                        //    ////هزینه حمل بدهکار میشود
                        //    if (storeHouseReceipt.CarryPrice != 0)
                        //    {
                        //        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD"))
                        //        {
                        //            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD");
                        //            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                        //            AccountingHeadUserId = currentAccountingHead.UserId;
                        //        }
                        //        else
                        //        {
                        //            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                        //        }

                        //        //currentAccountingHeadId =
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                        //        //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;

                        //        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        //        {
                        //            DocumentId = Document.ID,
                        //            CreatorId = gCurrentId,
                        //            UserInfoId = null,
                        //            InsertDateTime = dateTimeNow,
                        //            Review = lngDDReview,
                        //            //DocumentReviewNumber = Document.review
                        //        };
                        //        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                        //        documentDetails1.UserInfoId = AccountingHeadUserId;
                        //        AccountingHeadUserId = null;
                        //        documentDetails1.Description =
                        //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                        //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                        //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                        //        documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                        //        documentDetails1.CreditorAmount = 0;
                        //        documentDetails1.Order = OrderDebtor++;
                        //        _context.DocumentDetailses.Add(documentDetails1);

                        //        ////هزینه حمل بستانکار میشود
                        //        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC"))
                        //        {
                        //            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC");
                        //            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                        //            AccountingHeadUserId = currentAccountingHead.UserId;
                        //        }
                        //        else
                        //        {
                        //            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                        //        }


                        //        //currentAccountingHeadId =
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                        //        //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                        //        clsDocumentDetails documentDetails2 = new clsDocumentDetails
                        //        {
                        //            DocumentId = Document.ID,
                        //            CreatorId = gCurrentId,
                        //            //UserInfoId = storeHouseReceipt.UserInfoId,
                        //            InsertDateTime = dateTimeNow,
                        //            Review = lngDDReview,
                        //            //DocumentReviewNumber = Document.review
                        //        };
                        //        documentDetails2.AccountingHeadId = currentAccountingHeadId;
                        //        documentDetails2.UserInfoId = AccountingHeadUserId;
                        //        AccountingHeadUserId = null;
                        //        documentDetails2.Description =
                        //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                        //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                        //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                        //        documentDetails2.DebtorAmount = 0;
                        //        documentDetails2.CreditorAmount = storeHouseReceipt.CarryPrice;
                        //        documentDetails2.Order = OrderCreditor++;
                        //        _context.DocumentDetailses.Add(documentDetails2);
                        //    }
                        //    //dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                        //}


                        ///
                        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP"))
                        {
                            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP");
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                        }

                        //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                        if (blnIsDoneCurrencyRound)
                        {
                            dAllPriceOnProductModel = Math.Round(dAllPriceOnProductModel);
                        }
                        //currentAccountingHeadId =
                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;

                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = storeHouseReceipt.UserInfoId,
                            InsertDateTime = DateTime.Now,
                            Review = lngDDReview,
                            //DocumentReviewNumber = Document.review
                        };
                        documentDetails.AccountingHeadId = currentAccountingHeadId;
                        //documentDetails.UserInfoId = AccountingHeadUserId;

                        documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                        ///بایستی بدون هزینه به حساب فروشنده ثبت گردد
                        documentDetails.CreditorAmount = dAllPriceOnProductModel;
                        documentDetails.DebtorAmount = 0;
                        documentDetails.Order = OrderCreditor++;
                        _context.DocumentDetailses.Add(documentDetails);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails.ID,
                            StorehouseReceiptId = StorehouseReceiptId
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
                        foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
                        {
                            #region PropertySubPropertyItem
                            List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto> lstPMSPSIds =
                                        item.ProductModel.ProductModelPropertySubProperties == null ?
                                        new List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto>() :
                                        item.ProductModel.ProductModelPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto
                                        {
                                            PropertyId = xx.PropertySubProperty.PropertyId,
                                            PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                                xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                                xx.PropertySubProperty.Property.Name,
                                            SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                                xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                                xx.PropertySubProperty.SubProperty.Name,
                                            InsertDateTime = xx.PropertySubProperty.InsertDateTime
                                        }).OrderBy(x => x.InsertDateTime).ToList();


                            string strPS = "";
                            if (lstPMSPSIds.Count != 0)
                            {
                                List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto> PSIds =
                                    lstPMSPSIds.Count != 0 ? GetPropertySubPropertyNames1(lstPMSPSIds) : new List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto>();
                                if (PSIds.Count != 0)
                                {
                                    foreach (var item1 in PSIds)
                                    {
                                        strPS += item1.PropertyName + " : " + item1.SubPropertyNames;
                                    }
                                }
                            }

                            decimal dSize = 0;
                            decimal dWeight = 0;
                            clsProductModelUnit? PMUnit = item.ProductModel.ProductModelUnits != null ?
                                item.ProductModel.ProductModelUnits.First() : null;
                            if (PMUnit != null)
                            {
                                clsProductModelUnitSize? productModelUnitSize = PMUnit.ProductModelUnitSizes.First();
                                if (productModelUnitSize != null)
                                {
                                    dSize = productModelUnitSize.length != 0 ? productModelUnitSize.length : 1 *
                                           productModelUnitSize.Width != 0 ? productModelUnitSize.Width : 1 *
                                           productModelUnitSize.Height != 0 ? productModelUnitSize.Height : 1;

                                    dWeight = productModelUnitSize.Weight;
                                }
                            }
                            #endregion

                            decimal dCarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            decimal dBuyPrice = item.BuyPrice;
                            decimal dOff = item.Off;
                            if (blnHasOtherCurrency)
                            {
                                dCarryPrice = item.CarryPriceInBaseCurrency == null ? 0 : item.CarryPriceInBaseCurrency.Value;
                                dBuyPrice = item.BuyPriceInBaseCurrency;
                                dOff = item.OffInBaseCurrency;
                            }


                            //decimal CarryPrice = dCarryPrice; //item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            string ProductName = item.ProductModel.Product.Name;
                            string ProductModelName = item.ProductModel.Name;
                            string PAndPM_Name = ProductName + " - " + ProductModelName;
                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر نشود
                            decimal dPriceOnEverProductModel = dBuyPrice * item.AllCount;
                            decimal dPriceOfEverProductModelWithCarryPrice = 0;


                            //#region DocForAllBuyPrice
                            /////سند بستانکاری
                            /////به موجودی انبار اضافه میشود
                            //decimal dBuyPriceOfEverProductModel = dPriceOnEverProductModel;
                            //clsDocumentDetails documentDetailsBuyPrice2 = new clsDocumentDetails
                            //{
                            //    DocumentId = Document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = storeHouseReceipt.UserInfoId,
                            //    InsertDateTime = dateTimeNow
                            //};
                            //documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                            ////documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                            ////AccountingHeadUserId = null;

                            //documentDetailsBuyPrice2.Description =
                            //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).FirstOrDefault().Name + "</span></div>" +
                            //    "<div><span> موجودی انبار کالای خریداری شده، محصول " + item.ProductModel.Name + "</span></div>";
                            //documentDetailsBuyPrice2.DebtorAmount = 0;
                            //documentDetailsBuyPrice2.CreditorAmount = dBuyPriceOfEverProductModel;
                            //documentDetailsBuyPrice2.Order = OrderAllCreditor++;
                            //_context.DocumentDetailses.Add(documentDetailsBuyPrice2);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsBuyPrice2 = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsBuyPrice2.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsBuyPrice2);

                            //dAllBuyPriceOnEverProductModel += dBuyPriceOfEverProductModel;

                            //#endregion


                            #region Off

                            decimal dOffEverProductModel = 0;
                            if (blnAnswerBool != null)
                            {
                                ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
                                if (blnAnswerBool.Value)
                                {
                                    if (dOff != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            dPriceOnEverProductModel -= (dBuyPrice * item.AllCount * dOff) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * item.Off) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            dPriceOnEverProductModel -= item.AllCount * dOff;
                                            dOffEverProductModel = item.AllCount * dOff;
                                        }
                                    }
                                }
                                ////اگر محاسبه مالیات قبل از اعمال تخفیف باشد
                                else
                                {
                                    if (dOff != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            //dPriceOnEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * dOff) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            //dPriceOnEverProductModel -= item.Off;
                                            dOffEverProductModel = item.AllCount * dOff;
                                        }
                                    }
                                }
                            }


                            //#region DocForOff
                            //currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;

                            //clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                            //{
                            //    DocumentId = Document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = storeHouseReceipt.UserInfoId,
                            //    InsertDateTime = dateTimeNow,
                            //    Review = lngDDReview,
                            //    //DocumentReviewNumber = Document.review

                            //};
                            //documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;
                            //documentDetailsOffOnEverPM.Description =
                            //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            //    "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                            //    "<div><span> بابت تخفیف خرید " + item.AllCount + " " + PAndPM_Name + " به " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //documentDetailsOffOnEverPM.DebtorAmount = 0;
                            //documentDetailsOffOnEverPM.CreditorAmount = dOffEverProductModel;
                            //documentDetailsOffOnEverPM.Order = OrderOffOnEverPMD++;
                            //_context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnEverPM = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnEverPM);

                            ////////
                            /////تفصیلی روی تخفیف
                            ///////
                            //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                            //AddDetailed(_context, CurrentAH, documentDetailsOffOnEverPM, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight);

                            //dSumOffOnEverProductModel += dOffEverProductModel;
                            //#endregion

                            #endregion

                            //مجموع کل بایستی بدون مالیات و هزینه حمل جمع گردد
                            //فقط تخفیف بایستی کسر گردد
                            dAllPriceOnProductModel += dPriceOnEverProductModel;

                            dPriceOfEverProductModelWithCarryPrice = dPriceOnEverProductModel;
                            if (checkDivideCarryPriceBetweenProducts)
                            {
                                dPriceOfEverProductModelWithCarryPrice += dCarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            }

                            #region TaxAndToll
                            ///بدهکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).First(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
                                decimal? dToll = item.TollValue; //_context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                decimal? dTax = item.TaxValue; //_context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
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
                                        dTaxAndToll += item.AllCount * dToll.Value;
                                    if (dTax != null)
                                        dTaxAndToll += item.AllCount * dTax.Value;
                                }

                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dTaxAndToll = Math.Round(dTaxAndToll);
                                }

                                currentAccountingHeadId =
                                    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                                clsDocumentDetails documentDetailsTaxAndToll2 = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsTaxAndToll2.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsTaxAndToll2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span> خرید از " + UserFullName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetailsTaxAndToll2.DebtorAmount = dTaxAndToll;
                                documentDetailsTaxAndToll2.CreditorAmount = 0;
                                documentDetailsTaxAndToll2.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsTaxAndToll2);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll2 = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsTaxAndToll2.ID,
                                    StorehouseReceiptId = StorehouseReceiptId
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsTaxAndToll2);

                                dAllTaxAndToll += dTaxAndToll;
                                dAllPriceOnProductModel += dTaxAndToll;
                            }
                            #endregion


                            //currentAccountingHeadId =
                            //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                            //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                            #region DocForEverPM
                            if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                            }

                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                                dPriceOfEverProductModelWithCarryPrice = Math.Round(dPriceOfEverProductModelWithCarryPrice);
                            }

                            clsDocumentDetails documentDetails_1 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetails_1.AccountingHeadId = currentAccountingHeadId;
                            documentDetails_1.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;
                            documentDetails_1.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                            //در صورتی هزینه حمل بر عهده خریدار باشد
                            if (storeHouseReceipt.IsCarryPriceByOur != null)
                            {
                                if (storeHouseReceipt.IsCarryPriceByOur.Value)
                                {
                                    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                    ///بدهکار
                                    ///در صورتی که سند حسابداری هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                        documentDetails_1.DebtorAmount = dPriceOfEverProductModelWithCarryPrice;
                                    else
                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetails_1.DebtorAmount = dPriceOnEverProductModel;
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                else
                                    documentDetails_1.DebtorAmount = dPriceOfEverProductModelWithCarryPrice;
                            }
                            else
                            {
                                documentDetails_1.DebtorAmount = dPriceOnEverProductModel;
                            }
                            documentDetails_1.CreditorAmount = 0;
                            documentDetails_1.Order = OrderDebtorPM++;
                            _context.DocumentDetailses.Add(documentDetails_1);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails_1 = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetails_1.ID,
                                StorehouseReceiptId = StorehouseReceiptId
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails_1);

                            //////
                            ///تفصیلی روی محصول
                            /////
                            CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId) != null ?
                                lstAccountingHead.First(x => x.ID == currentAccountingHeadId) : new clsAccountingHead();
                            AddDetailed(_context, CurrentAH, documentDetails_1, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight);
                            #endregion
                        }

                        #region DocForCarry
                        //در صورتی هزینه حمل بر عهده خریدار باشد
                        if (storeHouseReceipt.IsCarryPriceByOur != null)
                        {
                            decimal dSHCarryPrice = storeHouseReceipt.CarryPrice;
                            if (blnHasOtherCurrency)
                            {
                                dSHCarryPrice = storeHouseReceipt.CarryPriceInBaseCurrency;
                            }
                            if (storeHouseReceipt.IsCarryPriceByOur.Value)
                            {
                                string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                ///بدهکار
                                ///در صورتی که هزینه حمل، بین محصولات تقسیم شود
                                if (CarryPriceType.ToLower() == "divide between products")
                                {
                                    //سندی اینجا زده نمیشود
                                }
                                else
                                {
                                    //طرف بدهکار
                                    //خریدار
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB").AccountingHeadId;

                                    //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB");
                                    clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //کاربر فروشنده درج میگردد
                                        UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCarry.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarry.DebtorAmount = dSHCarryPrice; //storeHouseReceipt.CarryPrice;
                                    documentDetailsCarry.CreditorAmount = 0;
                                    documentDetailsCarry.Order = OrderCarryDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarry);
                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCarry.ID,
                                        StorehouseReceiptId = StorehouseReceiptId
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                    //////////
                                    ////////////////
                                    ///طرف بستانکار
                                    ///خریدار
                                    ///
                                    if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB"))
                                    {
                                        clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB").AccountingHeadId;
                                    }

                                    clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarryCreditor.AccountingHeadId = currentAccountingHeadId;
                                    //بایستی کاربر انتخابی از کلاینت ارسال گردد
                                    documentDetailsCarryCreditor.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    documentDetailsCarryCreditor.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarryCreditor.DebtorAmount = 0;
                                    documentDetailsCarryCreditor.CreditorAmount = dSHCarryPrice; //storeHouseReceipt.CarryPrice;
                                    documentDetailsCarryCreditor.Order = OrderCarryCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                        StorehouseReceiptId = StorehouseReceiptId
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                                }
                            }
                            //در صورتی که هزینه حمل بر عهده فروشنده باشد
                            //سندی مجزا زده میشود که سرفصل انتخابی برای وقتی است که هزینه حمل بر عهده فروشنده باشد
                            else
                            {
                                //طرف بدهکار
                                //فروشنده
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS").AccountingHeadId;

                                //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS");
                                clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    //کاربر فروشنده درج میگردد
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsCarry.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                    "<div><span> هزینه حمل " + "</span></div>" +
                                    "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                documentDetailsCarry.DebtorAmount = dSHCarryPrice; //storeHouseReceipt.CarryPrice;
                                documentDetailsCarry.CreditorAmount = 0;
                                documentDetailsCarry.Order = OrderCarryDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsCarry);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsCarry.ID,
                                    StorehouseReceiptId = StorehouseReceiptId
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                //////////
                                ////////////////
                                ///طرف بستانکار
                                ///فروشنده
                                ///
                                if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS"))
                                {
                                    clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS").AccountingHeadId;
                                }

                                clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    //UserInfoId = storeHouseReceipt.UserInfoId,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsCarryCreditor.AccountingHeadId = currentAccountingHeadId;
                                //بایستی کاربر انتخابی از کلاینت ارسال گردد
                                documentDetailsCarryCreditor.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                documentDetailsCarryCreditor.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                    "<div><span> هزینه حمل " + "</span></div>" +
                                    "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                documentDetailsCarryCreditor.DebtorAmount = 0;
                                documentDetailsCarryCreditor.CreditorAmount = dSHCarryPrice; //storeHouseReceipt.CarryPrice;
                                documentDetailsCarryCreditor.Order = OrderCarryCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                    StorehouseReceiptId = StorehouseReceiptId
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                            }
                        }
                        #endregion

                        //#region AllBuyPrice
                        ///////
                        ////////جمع کل بهای تمام شده بدهکار میشود
                        /////
                        //Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDSP").AccountingHeadId;
                        //clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                        //{
                        //    DocumentId = Document.ID,
                        //    CreatorId = gCurrentId,
                        //    //UserInfoId = sellFactor.UserBuyerId,
                        //    InsertDateTime = dateTimeNow
                        //};
                        //documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                        ////documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                        ////AccountingHeadUserId = null;

                        //documentDetailsBuyPrice.Description =
                        //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).FirstOrDefault().Name + "</span></div>" +
                        //    "<div><span> تامین کنندگان، برای فاکتور شماره " + storeHouseReceipt.Code + "</span></div>";
                        //documentDetailsBuyPrice.CreditorAmount = 0;
                        //documentDetailsBuyPrice.DebtorAmount = dAllBuyPriceOnEverProductModel;
                        //documentDetailsBuyPrice.Order = OrderAllDebtor++;
                        //_context.DocumentDetailses.Add(documentDetailsBuyPrice);

                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsBuyPrice = new clsStorehouseReceiptDocumentDetails
                        //{
                        //    DocumentDetailsId = documentDetailsBuyPrice.ID,
                        //    StorehouseReceiptId = StorehouseReceiptId
                        //};
                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsBuyPrice);

                        //#endregion


                        #region OffOnFactor
                        //میزان تخفیف برروی فاکتور از هزینه کل کسر میشود
                        decimal dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;
                        if (blnHasOtherCurrency)
                        {
                            dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceiptInBaseCurrency;
                        }
                        if (dOffOnStoreHouseReceipt != 0)
                        {
                            string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                            {
                                dOffOnStoreHouseReceipt = dAllPriceOnProductModel * (dOffOnStoreHouseReceipt / 100);//(storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                                }
                            }
                            //else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                            //   dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;

                            dAllPriceOnProductModel -= dOffOnStoreHouseReceipt;

                            if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;
                            }


                            ///سند آن بایستی در بستانکاری ثبت گردد
                            //currentAccountingHeadId =
                            //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC") ?
                            //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId :
                            //        lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;

                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                            }

                            clsDocumentDetails documentDetailsOffOnFactorCreditor = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = storeHouseReceipt.UserInfoId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber=Document.review
                            };
                            documentDetailsOffOnFactorCreditor.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsOffOnFactorCreditor.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsOffOnFactorCreditor.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetailsOffOnFactorCreditor.DebtorAmount = 0;
                            documentDetailsOffOnFactorCreditor.CreditorAmount = dOffOnStoreHouseReceipt;
                            documentDetailsOffOnFactorCreditor.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetailsOffOnFactorCreditor);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorCreditor = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOffOnFactorCreditor.ID,
                                StorehouseReceiptId = StorehouseReceiptId
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorCreditor);

                            ///تخفیف روی فاکتور بدهکاری
                            //if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND"))
                            //{
                            //    clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND");
                            //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //    AccountingHeadUserId = currentAccountingHead.UserId;
                            //}
                            //else
                            //{
                            //    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND").AccountingHeadId;
                            //}

                            //clsDocumentDetails documentDetailsOffOnFactorDebtor = new clsDocumentDetails
                            //{
                            //    DocumentId = Document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = storeHouseReceipt.UserInfoId,
                            //    InsertDateTime = DateTime.Now,
                            //    Review = lngDDReview,
                            //    //DocumentReviewNumber=Document.review
                            //};
                            //documentDetailsOffOnFactorDebtor.AccountingHeadId = currentAccountingHeadId;
                            ////documentDetails1.UserInfoId = AccountingHeadUserId;
                            ////AccountingHeadUserId = null;

                            //documentDetailsOffOnFactorDebtor.Description =
                            //"<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            //"<div><span>" + UserFullName + "</span></div>" +
                            //"<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //documentDetailsOffOnFactorDebtor.DebtorAmount = dOffOnStoreHouseReceipt;
                            //documentDetailsOffOnFactorDebtor.CreditorAmount = 0;
                            //documentDetailsOffOnFactorDebtor.Order = OrderDebtor++;
                            //_context.DocumentDetailses.Add(documentDetailsOffOnFactorDebtor);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorDebtor = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsOffOnFactorDebtor.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorDebtor);
                        }
                        #endregion

                        /////وقتی هزینه حمل برعهده فروشنده است
                        //if (!storeHouseReceipt.IsCarryPriceByOur)
                        //{

                        //}
                        /////وقتی هزینه حمل برعهده خریدار است
                        //else
                        //{
                        //    if (storeHouseReceipt.CarryPrice != 0)
                        //    {

                        //        ////هزینه حمل بدهکار میشود

                        //        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD"))
                        //        {
                        //            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD");
                        //            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                        //            AccountingHeadUserId = currentAccountingHead.UserId;
                        //        }
                        //        else
                        //        {
                        //            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                        //        }
                        //        //currentAccountingHeadId =
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                        //        //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                        //        clsDocumentDetails documentDetailsCarryPrice = new clsDocumentDetails
                        //        {
                        //            DocumentId = Document.ID,
                        //            CreatorId = gCurrentId,
                        //            //UserInfoId = storeHouseReceipt.UserInfoId,
                        //            InsertDateTime = dateTimeNow,
                        //            Review = lngDDReview,
                        //            //DocumentReviewNumber = Document.review
                        //        };
                        //        documentDetailsCarryPrice.AccountingHeadId = currentAccountingHeadId;
                        //        documentDetailsCarryPrice.UserInfoId = AccountingHeadUserId;
                        //        AccountingHeadUserId = null;
                        //        documentDetailsCarryPrice.Description =
                        //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                        //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                        //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                        //        documentDetailsCarryPrice.DebtorAmount = storeHouseReceipt.CarryPrice;
                        //        documentDetailsCarryPrice.CreditorAmount = 0;
                        //        documentDetailsCarryPrice.Order = OrderDebtor++;
                        //        _context.DocumentDetailses.Add(documentDetailsCarryPrice);

                        //        ////هزینه حمل بستانکار میشود
                        //        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC"))
                        //        {
                        //            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC");
                        //            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                        //            AccountingHeadUserId = currentAccountingHead.UserId;
                        //        }
                        //        else
                        //        {
                        //            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                        //        }

                        //        //currentAccountingHeadId =
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                        //        //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                        //        clsDocumentDetails documentDetails2 = new clsDocumentDetails
                        //        {
                        //            DocumentId = Document.ID,
                        //            CreatorId = gCurrentId,
                        //            //UserInfoId = storeHouseReceipt.UserInfoId,
                        //            InsertDateTime = dateTimeNow,
                        //            Review = lngDDReview,
                        //            //DocumentReviewNumber = Document.review
                        //        };
                        //        documentDetails2.AccountingHeadId = currentAccountingHeadId;
                        //        documentDetails2.UserInfoId = AccountingHeadUserId;
                        //        AccountingHeadUserId = null;
                        //        documentDetails2.Description =
                        //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                        //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                        //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                        //        documentDetails2.DebtorAmount = 0;
                        //        documentDetails2.CreditorAmount = storeHouseReceipt.CarryPrice;
                        //        documentDetails2.Order = OrderCreditor++;
                        //        _context.DocumentDetailses.Add(documentDetails2);
                        //    }
                        //    //dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                        //}


                        /////
                        ///طرف بستانکار
                        ////جمع کل فاکتور بستانکار میشود
                        //long order1 = 1;

                        //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR1 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                        //            && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").ToList();

                        //currentAccountingHeadId =
                        //    lstAHSHR1.Count != 0 ?
                        //    lstAHSHR1.FirstOrDefault().AccountingHeadId :
                        //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;

                        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP"))
                        {
                            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP");
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                        }


                        //currentAccountingHeadId =
                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;

                        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = storeHouseReceipt.UserInfoId,
                            InsertDateTime = DateTime.Now,
                            Review = lngDDReview,
                            //DocumentReviewNumber = Document.review
                        };
                        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                        //documentDetails1.UserInfoId = AccountingHeadUserId;
                        //AccountingHeadUserId = null;

                        documentDetails1.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                        documentDetails1.CreditorAmount = dAllPriceOnProductModel;
                        documentDetails1.DebtorAmount = 0;
                        documentDetails1.Order = OrderCreditor++;
                        _context.DocumentDetailses.Add(documentDetails1);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails1.ID,
                            StorehouseReceiptId = StorehouseReceiptId
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails1);

                        /////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود

                        //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                        //            && x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").ToList();

                        //currentAccountingHeadId =
                        //    lstAHSHR.Count != 0 ?
                        //    lstAHSHR.FirstOrDefault().AccountingHeadId :
                        //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;

                        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText))
                        {
                            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText);
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId;
                        }


                        //currentAccountingHeadId =
                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText) ?
                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strDebtorText).AccountingHeadId;

                        clsDocumentDetails documentDetailsAllPrice = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = storeHouseReceipt.UserInfoId,
                            InsertDateTime = DateTime.Now,
                            Review = lngDDReview,
                            //DocumentReviewNumber = Document.review
                        };
                        documentDetailsAllPrice.AccountingHeadId = currentAccountingHeadId;
                        //documentDetailsAllPrice.UserInfoId = AccountingHeadUserId;
                        //AccountingHeadUserId = null;

                        documentDetailsAllPrice.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                        documentDetailsAllPrice.CreditorAmount = 0;
                        documentDetailsAllPrice.DebtorAmount = dAllPriceOnProductModel - dOffOnStoreHouseReceipt;
                        documentDetailsAllPrice.Order = OrderDebtor++;
                        _context.DocumentDetailses.Add(documentDetailsAllPrice);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsAllPrice = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetailsAllPrice.ID,
                            StorehouseReceiptId = StorehouseReceiptId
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
                                    decimal ChequeValue = cheque.Value;
                                    if (blnHasOtherCurrency)
                                    {
                                        ChequeValue = cheque.ValueInBaseCurrency;
                                    }
                                    //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR2 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                                    //        && x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).ToList();

                                    //currentAccountingHeadId =
                                    //    lstAHSHR2.Count != 0 ?
                                    //    lstAHSHR2.FirstOrDefault().AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;

                                    if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText))
                                    {
                                        clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText);
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ?
                                    //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;

                                    clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };

                                    documentDetailsCheque.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCheque.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    //جمع کل چک ها برابر با مقدار زیر بایستی باشد
                                    //در بخش ثبت سند بایستی بررسی شده باشد که مقدار چکها درست باشد
                                    //دیگه در اینجا این مقدار بررسی نشده است
                                    //var CurrenctValueCheque = dAllPriceOnProductModel - dOffOnStoreHouseReceipt;

                                    documentDetailsCheque.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span>" + UserFullName + "</span></div>" +
                                        "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>" +
                                        "<div><span> چک به سریال " + cheque.ChequePaper.SerialNumber + " به مبلغ " + ChequeValue + " تاریخ صدور " + cheque.IssuanceDate + " و تاریخ سررسید " + cheque.DueDate
                                        + " </span></div>";

                                    documentDetailsCheque.CreditorAmount = ChequeValue; //dAllPriceOnProductModel - dOffOnStoreHouseReceipt; //cheque.Value;
                                    documentDetailsCheque.DebtorAmount = 0;
                                    documentDetailsCheque.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsCheque);

                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCheque = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCheque.ID,
                                        StorehouseReceiptId = StorehouseReceiptId
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCheque);

                                    ///موقعی که جزییات سند درج میگردد، بایستی چک هم به جدول چک های پرداختنی جزییات سند اضافه شود
                                    clsDocumentDetailsChequePaperPaid documentDetailsChequePaperPaid = new clsDocumentDetailsChequePaperPaid
                                    {
                                        InsertDateTime = DateTime.Now,
                                        CreatorId = gCurrentId,
                                        IsChequeOfDay = cheque.IsChequeOfDay,
                                        IssuanceDate = cheque.IssuanceDate,
                                        DocumentDetailsId = documentDetailsCheque.ID,
                                        Value = cheque.Value,
                                        ValueInBaseCurrency = cheque.ValueInBaseCurrency,
                                        ChequePaperId = cheque.ChequePaperId,
                                        DueDate = cheque.DueDate,
                                        DocumentDetailsReviewNumber = lngDDReview
                                    };
                                    _context.DocumentDetailsChequePaperPaids.Add(documentDetailsChequePaperPaid);
                                }
                            }
                        }
                        /////
                        ///حساب های نفد - کارت به کارت - کارت خوان
                        ///
                        else if (PayingType == "cash" || PayingType == "pos" || PayingType == "carttocart")
                        {
                            //List<clsAccountingHeadStoreHouseReceipt> lstAHSHR2 = _context.AccountingHeadStoreHouseReceipts.Where(x => x.StoreHouseReceiptId == StorehouseReceiptId
                            //    && x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).ToList();

                            //currentAccountingHeadId =
                            //    lstAHSHR2.Count != 0 ?
                            //    lstAHSHR2.FirstOrDefault().AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;

                            if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText);
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ?
                            //storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;

                            clsDocumentDetails documentDetailsOther = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = null,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetailsOther.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOther.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            documentDetailsOther.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span>" + UserFullName + "</span></div>" +
                                "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetailsOther.CreditorAmount = dAllPriceOnProductModel - dOffOnStoreHouseReceipt;
                            documentDetailsOther.DebtorAmount = 0;
                            documentDetailsOther.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetailsOther);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOther = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOther.ID,
                                StorehouseReceiptId = StorehouseReceiptId
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOther);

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
                        foreach (var item in storeHouseReceipt.ProductModelStoreHouseReceipts)
                        {

                            decimal dCarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            decimal dBuyPrice = item.BuyPrice;
                            decimal dOff = item.Off;
                            if (blnHasOtherCurrency)
                            {
                                dCarryPrice = item.CarryPriceInBaseCurrency == null ? 0 : item.CarryPriceInBaseCurrency.Value;
                                dBuyPrice = item.BuyPriceInBaseCurrency;
                                dOff = item.OffInBaseCurrency;
                            }

                            #region PropertySubPropertyItem
                            List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto> lstPMSPSIds =
                                        item.ProductModel.ProductModelPropertySubProperties == null ?
                                        new List<GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto>() :
                                        item.ProductModel.ProductModelPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForStorehouseReceiptAutoDto
                                        {
                                            PropertyId = xx.PropertySubProperty.PropertyId,
                                            PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                                xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                                xx.PropertySubProperty.Property.Name,
                                            SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                                xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                                xx.PropertySubProperty.SubProperty.Name,
                                            InsertDateTime = xx.PropertySubProperty.InsertDateTime
                                        }).OrderBy(x => x.InsertDateTime).ToList();


                            string strPS = "";
                            if (lstPMSPSIds.Count != 0)
                            {
                                List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto> PSIds =
                                    lstPMSPSIds.Count != 0 ? GetPropertySubPropertyNames1(lstPMSPSIds) : new List<GetAllProductModelPropertySubPropertyStringForStorehouseReceiptAutoDto>();
                                if (PSIds.Count != 0)
                                {
                                    foreach (var item1 in PSIds)
                                    {
                                        strPS += item1.PropertyName + " : " + item1.SubPropertyNames;
                                    }
                                }
                            }

                            decimal dSize = 0;
                            decimal dWeight = 0;
                            clsProductModelUnit? PMUnit = item.ProductModel.ProductModelUnits != null ?
                                item.ProductModel.ProductModelUnits.First() : null;
                            if (PMUnit != null)
                            {
                                clsProductModelUnitSize productModelUnitSize = PMUnit.ProductModelUnitSizes.First();
                                if (productModelUnitSize != null)
                                {
                                    dSize = productModelUnitSize.length != 0 ? productModelUnitSize.length : 1 *
                                           productModelUnitSize.Width != 0 ? productModelUnitSize.Width : 1 *
                                           productModelUnitSize.Height != 0 ? productModelUnitSize.Height : 1;

                                    dWeight = productModelUnitSize.Weight;
                                }
                            }
                            #endregion


                            //decimal CarryPrice = item.CarryPrice == null ? 0 : item.CarryPrice.Value;
                            string ProductName = item.ProductModel.Product.Name;
                            string ProductModelName = item.ProductModel.Name;
                            string PAndPM_Name = ProductName + " - " + ProductModelName;
                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر نشود
                            decimal dPriceOnEverProductModel = dBuyPrice * item.AllCount;
                            decimal dPriceOfEverProductModelWithCarryPrice = 0;

                            //#region DocForAllBuyPrice
                            /////سند بستانکاری
                            /////به موجودی انبار اضافه میشود
                            //decimal dBuyPriceOfEverProductModel = dPriceOnEverProductModel;
                            //clsDocumentDetails documentDetailsBuyPrice2 = new clsDocumentDetails
                            //{
                            //    DocumentId = Document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = storeHouseReceipt.UserInfoId,
                            //    InsertDateTime = dateTimeNow
                            //};
                            //documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                            ////documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                            ////AccountingHeadUserId = null;

                            //documentDetailsBuyPrice2.Description =
                            //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).FirstOrDefault().Name + "</span></div>" +
                            //    "<div><span> موجودی انبار کالای خریداری شده، محصول " + item.ProductModel.Name + "</span></div>";
                            //documentDetailsBuyPrice2.DebtorAmount = 0;
                            //documentDetailsBuyPrice2.CreditorAmount = dBuyPriceOfEverProductModel;
                            //documentDetailsBuyPrice2.Order = OrderAllCreditor++;
                            //_context.DocumentDetailses.Add(documentDetailsBuyPrice2);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsBuyPrice2 = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsBuyPrice2.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsBuyPrice2);

                            //dAllBuyPriceOnEverProductModel += dBuyPriceOfEverProductModel;

                            //#endregion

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
                                            dPriceOnEverProductModel -= (dBuyPrice * item.AllCount * dOff) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * dOff) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            dPriceOnEverProductModel -= item.AllCount * dOff;
                                            dOffEverProductModel = item.AllCount * dOff;
                                        }
                                    }
                                }
                                ////اگر محاسبه مالیات قبل از اعمال تخفیف باشد
                                else
                                {
                                    if (dOff != 0)
                                    {
                                        if (item.OffType.Name == "%")
                                        {
                                            //dPriceOnEverProductModel -= (item.BuyPrice * item.AllCount * item.Off) / 100;
                                            dOffEverProductModel = (dPriceOnEverProductModel * dOff) / 100;
                                        }
                                        else if (item.OffType.Name.ToLower() == "currency")
                                        {
                                            //dPriceOnEverProductModel -= item.Off;
                                            dOffEverProductModel = item.AllCount * dOff;
                                        }
                                    }
                                }
                            }

                            //#region DocForOff
                            //currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;

                            //clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                            //{
                            //    DocumentId = Document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = storeHouseReceipt.UserInfoId,
                            //    InsertDateTime = dateTimeNow,
                            //    Review = lngDDReview,
                            //    //DocumentReviewNumber = Document.review

                            //};
                            //documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;
                            //documentDetailsOffOnEverPM.Description =
                            //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            //    "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                            //    "<div><span> بابت تخفیف خرید " + item.AllCount + " " + PAndPM_Name + " به " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //documentDetailsOffOnEverPM.DebtorAmount = 0;
                            //documentDetailsOffOnEverPM.CreditorAmount = dOffEverProductModel;
                            //documentDetailsOffOnEverPM.Order = OrderOffOnEverPMD++;
                            //_context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnEverPM = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnEverPM);

                            ////////
                            /////تفصیلی روی تخفیف
                            ///////
                            //CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                            //AddDetailed(_context, CurrentAH, documentDetailsOffOnEverPM, dateTimeNow, gCurrentId, dSize, strPS, item, dWeight);

                            //dSumOffOnEverProductModel += dOffEverProductModel;
                            //#endregion

                            #endregion


                            //مجموع کل بایستی بدون مالیات و هزینه حمل جمع گردد
                            //فقط تخفیف بایستی کسر گردد
                            dAllPriceOnProductModel += dPriceOnEverProductModel;

                            dPriceOfEverProductModelWithCarryPrice = dPriceOnEverProductModel;
                            if (checkDivideCarryPriceBetweenProducts)
                            {
                                dPriceOfEverProductModelWithCarryPrice += dCarryPrice; //item.AllCount * dCarryPriceOffOnePM;
                            }

                            #region TaxAndToll
                            ///بدهکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                string AnswerValueTypeName = item.TaxAndTollType.Name; //_context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).First(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
                                decimal? dToll = item.TollValue; //_context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper()).AnswerValue;
                                decimal? dTax = item.TaxValue; //_context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper()).AnswerValue;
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
                                        dTaxAndToll += item.AllCount * dToll.Value;
                                    if (dTax != null)
                                        dTaxAndToll += item.AllCount * dTax.Value;
                                }
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dTaxAndToll = Math.Round(dTaxAndToll);
                                }
                                currentAccountingHeadId =
                                    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                                clsDocumentDetails documentDetailsTaxAndToll2 = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsTaxAndToll2.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsTaxAndToll2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span> خرید از " + UserFullName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + PAndPM_Name + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                                documentDetailsTaxAndToll2.DebtorAmount = dTaxAndToll;
                                documentDetailsTaxAndToll2.CreditorAmount = 0;
                                documentDetailsTaxAndToll2.Order = OrderDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsTaxAndToll2);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsTaxAndToll2 = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsTaxAndToll2.ID,
                                    StorehouseReceiptId = StorehouseReceiptId
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsTaxAndToll2);

                                dAllTaxAndToll += dTaxAndToll;
                                dAllPriceOnProductModel += dTaxAndToll;
                            }
                            #endregion

                            #region DocForEveryPM

                            if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;
                            }

                            //currentAccountingHeadId =
                            //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD".ToUpper()) ?//"CAHSRDPMixedT".ToUpper()) ?
                            //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD".ToUpper()).AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD".ToUpper()).AccountingHeadId;

                            clsDocumentDetails documentDetailsOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetailsOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOnEverPM.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                                dPriceOfEverProductModelWithCarryPrice = Math.Round(dPriceOfEverProductModelWithCarryPrice);
                            }

                            documentDetailsOnEverPM.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span> خرید " + PAndPM_Name + "</span></div>" +
                                "<div><span> بابت خرید " + item.AllCount + " " + PAndPM_Name + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //در صورتی هزینه حمل بر عهده خریدار باشد
                            if (storeHouseReceipt.IsCarryPriceByOur != null)
                            {
                                if (storeHouseReceipt.IsCarryPriceByOur.Value)
                                {
                                    string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                    ///بدهکار
                                    ///در صورتی که سند حسابداری هزینه حمل، بین محصولات تقسیم شود
                                    if (CarryPriceType.ToLower() == "divide between products")
                                        documentDetailsOnEverPM.DebtorAmount = dPriceOfEverProductModelWithCarryPrice;
                                    else
                                        ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                        documentDetailsOnEverPM.DebtorAmount = dPriceOnEverProductModel;
                                }
                                //در صورتی که هزینه حمل بر عهده فروشنده باشد
                                else
                                    documentDetailsOnEverPM.DebtorAmount = dPriceOfEverProductModelWithCarryPrice;
                            }
                            else
                            {
                                documentDetailsOnEverPM.DebtorAmount = dPriceOnEverProductModel;
                            }
                            documentDetailsOnEverPM.CreditorAmount = 0;
                            documentDetailsOnEverPM.Order = OrderDebtorPM++;
                            _context.DocumentDetailses.Add(documentDetailsOnEverPM);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOnEverPM = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOnEverPM.ID,
                                StorehouseReceiptId = StorehouseReceiptId
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOnEverPM);
                            #endregion
                        }

                        #region DocForCarry
                        //در صورتی هزینه حمل بر عهده خریدار باشد
                        if (storeHouseReceipt.IsCarryPriceByOur != null)
                        {
                            decimal dSHCarryPrice = storeHouseReceipt.CarryPrice;
                            if (blnHasOtherCurrency)
                            {
                                dSHCarryPrice = storeHouseReceipt.CarryPriceInBaseCurrency;
                            }
                            if (storeHouseReceipt.IsCarryPriceByOur.Value)
                            {
                                string CarryPriceType = storeHouseReceipt.carryPriceType == null ? "" : storeHouseReceipt.carryPriceType.Name;
                                ///بدهکار
                                ///در صورتی که هزینه حمل، بین محصولات تقسیم شود
                                if (CarryPriceType.ToLower() == "divide between products")
                                {
                                    //سندی اینجا زده نمیشود
                                }
                                else
                                {
                                    //طرف بدهکار
                                    //خریدار
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB").AccountingHeadId;

                                    //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDB");
                                    clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //کاربر فروشنده درج میگردد
                                        UserInfoId = storeHouseReceipt.UserInfoId,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCarry.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarry.DebtorAmount = dSHCarryPrice;
                                    documentDetailsCarry.CreditorAmount = 0;
                                    documentDetailsCarry.Order = OrderCarryDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarry);
                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCarry.ID,
                                        StorehouseReceiptId = StorehouseReceiptId
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                    //////////
                                    ////////////////
                                    ///طرف بستانکار
                                    ///خریدار
                                    ///
                                    if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB"))
                                    {
                                        clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCB").AccountingHeadId;
                                    }

                                    clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCarryCreditor.AccountingHeadId = currentAccountingHeadId;
                                    //بایستی کاربر انتخابی از کلاینت ارسال گردد
                                    documentDetailsCarryCreditor.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    documentDetailsCarryCreditor.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span> هزینه حمل " + "</span></div>" +
                                        "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    documentDetailsCarryCreditor.DebtorAmount = 0;
                                    documentDetailsCarryCreditor.CreditorAmount = dSHCarryPrice;
                                    documentDetailsCarryCreditor.Order = OrderCarryCreditor++;
                                    _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                        StorehouseReceiptId = StorehouseReceiptId
                                    };
                                    _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                                }
                            }
                            //در صورتی که هزینه حمل بر عهده فروشنده باشد
                            //سندی مجزا زده میشود که سرفصل انتخابی برای وقتی است که هزینه حمل بر عهده فروشنده باشد
                            else
                            {
                                //طرف بدهکار
                                //فروشنده
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS").AccountingHeadId;

                                //clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPDS");
                                clsDocumentDetails documentDetailsCarry = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    //کاربر فروشنده درج میگردد
                                    UserInfoId = storeHouseReceipt.UserInfoId,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsCarry.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsCarry.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                    "<div><span> هزینه حمل " + "</span></div>" +
                                    "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                documentDetailsCarry.DebtorAmount = dSHCarryPrice;
                                documentDetailsCarry.CreditorAmount = 0;
                                documentDetailsCarry.Order = OrderCarryDebtor++;
                                _context.DocumentDetailses.Add(documentDetailsCarry);

                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarry = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsCarry.ID,
                                    StorehouseReceiptId = StorehouseReceiptId
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarry);

                                //////////
                                ////////////////
                                ///طرف بستانکار
                                ///فروشنده
                                ///
                                if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS"))
                                {
                                    clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPCS").AccountingHeadId;
                                }

                                clsDocumentDetails documentDetailsCarryCreditor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    //UserInfoId = storeHouseReceipt.UserInfoId,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsCarryCreditor.AccountingHeadId = currentAccountingHeadId;
                                //بایستی کاربر انتخابی از کلاینت ارسال گردد
                                documentDetailsCarryCreditor.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                documentDetailsCarryCreditor.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                    "<div><span> هزینه حمل " + "</span></div>" +
                                    "<div><span> بابت خرید " + " از " + UserFullName + " به شماره " + storeHouseReceipt.Code + "</span></div>";

                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                documentDetailsCarryCreditor.DebtorAmount = 0;
                                documentDetailsCarryCreditor.CreditorAmount = dSHCarryPrice;
                                documentDetailsCarryCreditor.Order = OrderCarryCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsCarryCreditor);
                                clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCarryCreditor = new clsStorehouseReceiptDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsCarryCreditor.ID,
                                    StorehouseReceiptId = StorehouseReceiptId
                                };
                                _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCarryCreditor);
                            }
                        }
                        #endregion


                        //#region AllBuyPrice
                        ///////
                        ////////جمع کل بهای تمام شده بدهکار میشود
                        /////
                        //Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDSP").AccountingHeadId;
                        //clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                        //{
                        //    DocumentId = Document.ID,
                        //    CreatorId = gCurrentId,
                        //    //UserInfoId = sellFactor.UserBuyerId,
                        //    InsertDateTime = dateTimeNow
                        //};
                        //documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                        ////documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                        ////AccountingHeadUserId = null;

                        //documentDetailsBuyPrice.Description =
                        //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).FirstOrDefault().Name + "</span></div>" +
                        //    "<div><span> تامین کنندگان، برای فاکتور شماره " + storeHouseReceipt.Code + "</span></div>";
                        //documentDetailsBuyPrice.CreditorAmount = 0;
                        //documentDetailsBuyPrice.DebtorAmount = dAllBuyPriceOnEverProductModel;
                        //documentDetailsBuyPrice.Order = OrderAllDebtor++;
                        //_context.DocumentDetailses.Add(documentDetailsBuyPrice);

                        //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsBuyPrice = new clsStorehouseReceiptDocumentDetails
                        //{
                        //    DocumentDetailsId = documentDetailsBuyPrice.ID,
                        //    StorehouseReceiptId = StorehouseReceiptId
                        //};
                        //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsBuyPrice);


                        //#endregion


                        #region OffOnFactor
                        decimal dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;
                        if (blnHasOtherCurrency)
                        {
                            dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceiptInBaseCurrency;
                        }
                        //میزان تخفیف برروی فاکتور از هزینه کل کسر میشود
                        if (storeHouseReceipt.OffOnStoreHouseReceipt != 0)
                        {
                            string offOnStoreHouseReceiptTypeName = storeHouseReceipt.OffOnStoreHouseReceiptType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                            {
                                dOffOnStoreHouseReceipt = dAllPriceOnProductModel * (dOffOnStoreHouseReceipt / 100);//(storeHouseReceipt.OffOnStoreHouseReceipt / 100);
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dOffOnStoreHouseReceipt = Math.Round(dOffOnStoreHouseReceipt);
                                }
                            }
                            //else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                            //dOffOnStoreHouseReceipt = storeHouseReceipt.OffOnStoreHouseReceipt;

                            dAllPriceOnProductModel -= dOffOnStoreHouseReceipt;

                            if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC"))
                            {
                                clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;
                            }


                            ///سند آن بایستی در بستانکاری ثبت گردد
                            //currentAccountingHeadId =
                            //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC") ?
                            //        storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId :
                            //        lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHONC").AccountingHeadId;

                            clsDocumentDetails documentDetailsOffOnFactorCreditor = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = storeHouseReceipt.UserInfoId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber=Document.review
                            };
                            documentDetailsOffOnFactorCreditor.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsOffOnFactorCreditor.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsOffOnFactorCreditor.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            documentDetailsOffOnFactorCreditor.DebtorAmount = 0;
                            documentDetailsOffOnFactorCreditor.CreditorAmount = dOffOnStoreHouseReceipt;
                            documentDetailsOffOnFactorCreditor.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetailsOffOnFactorCreditor);

                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorCreditor = new clsStorehouseReceiptDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOffOnFactorCreditor.ID,
                                StorehouseReceiptId = StorehouseReceiptId
                            };
                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorCreditor);

                            ///تخفیف روی فاکتور بدهکاری
                            //if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND"))
                            //{
                            //    clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND");
                            //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //    AccountingHeadUserId = currentAccountingHead.UserId;
                            //}
                            //else
                            //{
                            //    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHOND").AccountingHeadId;
                            //}

                            //clsDocumentDetails documentDetailsOffOnFactorDebtor = new clsDocumentDetails
                            //{
                            //    DocumentId = Document.ID,
                            //    CreatorId = gCurrentId,
                            //    UserInfoId = storeHouseReceipt.UserInfoId,
                            //    InsertDateTime = DateTime.Now,
                            //    Review = lngDDReview,
                            //    //DocumentReviewNumber=Document.review
                            //};
                            //documentDetailsOffOnFactorDebtor.AccountingHeadId = currentAccountingHeadId;
                            ////documentDetails1.UserInfoId = AccountingHeadUserId;
                            ////AccountingHeadUserId = null;

                            //documentDetailsOffOnFactorDebtor.Description =
                            //"<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            //"<div><span>" + UserFullName + "</span></div>" +
                            //"<div><span> بابت تخفیف روی حواله خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                            //documentDetailsOffOnFactorDebtor.DebtorAmount = dOffOnStoreHouseReceipt;
                            //documentDetailsOffOnFactorDebtor.CreditorAmount = 0;
                            //documentDetailsOffOnFactorDebtor.Order = OrderDebtor++;
                            //_context.DocumentDetailses.Add(documentDetailsOffOnFactorDebtor);

                            //clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsOffOnFactorDebtor = new clsStorehouseReceiptDocumentDetails
                            //{
                            //    DocumentDetailsId = documentDetailsOffOnFactorDebtor.ID,
                            //    StorehouseReceiptId = StorehouseReceiptId
                            //};
                            //_context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsOffOnFactorDebtor);
                        }
                        #endregion

                        /////وقتی هزینه حمل برعهده فروشنده است
                        //if (!storeHouseReceipt.IsCarryPriceByOur)
                        //{

                        //}
                        /////وقتی هزینه حمل برعهده خریدار است
                        //else
                        //{
                        //    if (storeHouseReceipt.CarryPrice != 0)
                        //    {
                        //        ////هزینه حمل بدهکار میشود
                        //        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD"))
                        //        {
                        //            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD");
                        //            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                        //            AccountingHeadUserId = currentAccountingHead.UserId;
                        //        }
                        //        else
                        //        {
                        //            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;
                        //        }


                        //        //currentAccountingHeadId =
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD") ?
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId :
                        //        //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPD").AccountingHeadId;

                        //        clsDocumentDetails documentDetails1 = new clsDocumentDetails
                        //        {
                        //            DocumentId = Document.ID,
                        //            CreatorId = gCurrentId,
                        //            //UserInfoId = storeHouseReceipt.UserInfoId,
                        //            InsertDateTime = dateTimeNow,
                        //            Review = lngDDReview,
                        //            //DocumentReviewNumber=Document.review
                        //        };
                        //        documentDetails1.AccountingHeadId = currentAccountingHeadId;
                        //        documentDetails1.UserInfoId = AccountingHeadUserId;
                        //        AccountingHeadUserId = null;

                        //        documentDetails1.Description =
                        //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                        //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                        //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                        //        documentDetails1.DebtorAmount = storeHouseReceipt.CarryPrice;
                        //        documentDetails1.CreditorAmount = 0;
                        //        documentDetails1.Order = OrderDebtor++;
                        //        _context.DocumentDetailses.Add(documentDetails1);

                        //        ////هزینه حمل بستانکار میشود

                        //        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC"))
                        //        {
                        //            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC");
                        //            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                        //            AccountingHeadUserId = currentAccountingHead.UserId;
                        //        }
                        //        else
                        //        {
                        //            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;
                        //        }


                        //        //currentAccountingHeadId =
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC") ?
                        //        //    storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId :
                        //        //    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSHCPC").AccountingHeadId;

                        //        clsDocumentDetails documentDetails4 = new clsDocumentDetails
                        //        {
                        //            DocumentId = Document.ID,
                        //            CreatorId = gCurrentId,
                        //            //UserInfoId = storeHouseReceipt.UserInfoId,
                        //            InsertDateTime = dateTimeNow,
                        //            Review = lngDDReview,
                        //            //DocumentReviewNumber=Document.review
                        //        };
                        //        documentDetails4.AccountingHeadId = currentAccountingHeadId;
                        //        documentDetails4.UserInfoId = AccountingHeadUserId;
                        //        AccountingHeadUserId = null;

                        //        documentDetails4.Description =
                        //            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                        //            "<div><span> هزینه حمل خرید از " + UserFullName + "</span></div>" +
                        //            "<div><span> بابت هزینه حمل به شماره " + storeHouseReceipt.Code + "</span></div>";
                        //        documentDetails4.DebtorAmount = 0;
                        //        documentDetails4.CreditorAmount = storeHouseReceipt.CarryPrice;
                        //        documentDetails4.Order = OrderCreditor++;
                        //        _context.DocumentDetailses.Add(documentDetails4);
                        //    }
                        //    //dAllPriceOfProductModel += storeHouseReceipt.CarryPrice;
                        //}




                        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP"))
                        {
                            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP");
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;
                        }

                        //currentAccountingHeadId =
                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP") ?
                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRCNP").AccountingHeadId;

                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = storeHouseReceipt.UserInfoId,
                            InsertDateTime = DateTime.Now,
                            Review = lngDDReview,
                            //DocumentReviewNumber=Document.review
                        };
                        documentDetails.AccountingHeadId = currentAccountingHeadId;
                        documentDetails.UserInfoId = AccountingHeadUserId;
                        AccountingHeadUserId = null;

                        documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                        documentDetails.CreditorAmount = dAllPriceOnProductModel;
                        documentDetails.DebtorAmount = 0;
                        documentDetails.Order = OrderCreditor++;
                        _context.DocumentDetailses.Add(documentDetails);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails.ID,
                            StorehouseReceiptId = StorehouseReceiptId
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails);

                        /////
                        ///طرف بستانکار
                        //////جمع کل فاکتور بستانکار میشود
                        ///چون ترکیبی میباشد در چندین رکورد درج میگردد
                        decimal dPriceCreditor = 0;
                        List<clsStoreHouseReceiptPayingTypeMixed> lstStoreHouseReceiptPayingTypeMixed =
                            _context.StoreHouseReceiptPayingTypeMixeds.Include(x => x.StoreHouseReceiptPayingTypeMixedChequePapers).ThenInclude(x => x.ChequePaper).Where(x => x.StoreHouseReceiptId == storeHouseReceipt.ID).ToList();
                        if (lstStoreHouseReceiptPayingTypeMixed.Count != 0)
                        //if (storeHouseReceipt.StoreHouseReceiptPayingTypeMixeds != null)
                        {
                            //List<clsStoreHouseReceiptPayingTypeMixed> lstStoreHouseReceiptPayingTypeMixed = storeHouseReceipt.StoreHouseReceiptPayingTypeMixeds.ToList();
                            string strQuestionAbb = "";
                            foreach (var PayingTypeMixed in lstStoreHouseReceiptPayingTypeMixed)
                            {
                                decimal dPayingTypeMixedValuePrice = PayingTypeMixed.ValuePrice;
                                if (blnHasOtherCurrency)
                                {
                                    dPayingTypeMixedValuePrice = PayingTypeMixed.ValuePriceInBaseCurrency;
                                }

                                string strPayingTypeName = PayingTypeMixed.PayingType.Name.ToLower();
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

                                currentAccountingHeadId = PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds != null ? PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb) ?
                                    PayingTypeMixed.AccountingHeadStoreHouseReceiptPayingTypeMixeds.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId :
                                    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId
                                    : lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId;

                                if (strPayingTypeName == "creditor")
                                {
                                    //Guid currentAccountingHeadId1 =
                                    //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD") ?
                                    //storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId :
                                    //lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRD").AccountingHeadId;

                                    dPriceCreditor = dPayingTypeMixedValuePrice;//PayingTypeMixed.ValuePrice;
                                    ////بایستی یک سند بدهکاری برایش ثبت گردد

                                }
                                if (strPayingTypeName == "cash" || strPayingTypeName == "pos" || strPayingTypeName == "carttocart")
                                {
                                    clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber=Document.review
                                    };
                                    documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails1.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span>" + UserFullName + "</span></div>" +
                                        "<div><span> مبلغ " + dPayingTypeMixedValuePrice + "</span></div>" +
                                        "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                                    documentDetails1.CreditorAmount = dPayingTypeMixedValuePrice;//PayingTypeMixed.ValuePrice;
                                    documentDetails1.DebtorAmount = 0;
                                    documentDetails1.Order = OrderCreditor++;
                                    _context.DocumentDetailses.Add(documentDetails1);

                                    clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails1 = new clsStorehouseReceiptDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails1.ID,
                                        StorehouseReceiptId = StorehouseReceiptId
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
                                            decimal PayingTypeMixedChequePapersValue = PayingTypeMixedChequePapers.Value;
                                            if (blnHasOtherCurrency)
                                            {
                                                PayingTypeMixedChequePapersValue = PayingTypeMixedChequePapers.ValueInBaseCurrency;
                                            }
                                            clsDocumentDetails documentDetailsCheque1 = new clsDocumentDetails
                                            {
                                                DocumentId = Document.ID,
                                                CreatorId = gCurrentId,
                                                UserInfoId = null,
                                                InsertDateTime = DateTime.Now,
                                                Review = lngDDReview,
                                                //DocumentReviewNumber=Document.review
                                            };
                                            documentDetailsCheque1.AccountingHeadId = currentAccountingHeadId;
                                            documentDetailsCheque1.Description =
                                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                                "<div><span>" + UserFullName + "</span></div>" +
                                                "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>" +
                                                "<div><span> چک به سریال " + PayingTypeMixedChequePapers.ChequePaper.SerialNumber + " به مبلغ " + PayingTypeMixedChequePapersValue + " تاریخ صدور " + PayingTypeMixedChequePapers.IssuanceDate.Date + " و تاریخ سررسید " + PayingTypeMixedChequePapers.DueDate.Date
                                                + " </span></div>";
                                            documentDetailsCheque1.CreditorAmount = PayingTypeMixedChequePapersValue; //PayingTypeMixedChequePapers.Value;
                                            documentDetailsCheque1.DebtorAmount = 0;
                                            documentDetailsCheque1.Order = OrderCreditor++;
                                            _context.DocumentDetailses.Add(documentDetailsCheque1);

                                            clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetailsCheque1 = new clsStorehouseReceiptDocumentDetails
                                            {
                                                DocumentDetailsId = documentDetailsCheque1.ID,
                                                StorehouseReceiptId = StorehouseReceiptId
                                            };
                                            _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetailsCheque1);


                                            ///موقعی که جزییات سند درج میگردد، بایستی چک هم به جدول چک های پرداختنی جزییات سند اضافه شود
                                            clsDocumentDetailsChequePaperPaid documentDetailsChequePaperPaid1 = new clsDocumentDetailsChequePaperPaid
                                            {
                                                InsertDateTime = DateTime.Now,
                                                CreatorId = gCurrentId,
                                                IsChequeOfDay = PayingTypeMixedChequePapers.IsChequeOfDay,
                                                IssuanceDate = PayingTypeMixedChequePapers.IssuanceDate,
                                                DocumentDetailsId = documentDetailsCheque1.ID,
                                                Value = PayingTypeMixedChequePapers.Value,
                                                ValueInBaseCurrency = PayingTypeMixedChequePapers.ValueInBaseCurrency,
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

                        if (storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()))
                        {
                            clsAccountingHeadStoreHouseReceipt currentAccountingHead = storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper());
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;
                        }

                        //currentAccountingHeadId =
                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()) ?
                        //storeHouseReceipt.AccountingHeadStoreHouseReceipts.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSRDPMixedT".ToUpper()).AccountingHeadId;

                        clsDocumentDetails documentDetails2 = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = storeHouseReceipt.UserInfoId,
                            InsertDateTime = DateTime.Now,
                            Review = lngDDReview,
                            //DocumentReviewNumber=Document.review
                        };
                        documentDetails2.AccountingHeadId = currentAccountingHeadId;
                        //documentDetails2.UserInfoId = AccountingHeadUserId;
                        //AccountingHeadUserId = null;

                        documentDetails2.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + UserFullName + "</span></div>" +
                            "<div><span> بابت خرید به شماره " + storeHouseReceipt.Code + "</span></div>";
                        documentDetails2.CreditorAmount = 0;
                        documentDetails2.DebtorAmount = dAllPriceOnProductModel - dOffOnStoreHouseReceipt - dPriceCreditor;
                        documentDetails2.Order = OrderDebtor++;
                        _context.DocumentDetailses.Add(documentDetails2);

                        clsStorehouseReceiptDocumentDetails StorehouseReceiptDocumentDetails2 = new clsStorehouseReceiptDocumentDetails
                        {
                            DocumentDetailsId = documentDetails2.ID,
                            StorehouseReceiptId = StorehouseReceiptId
                        };
                        _context.StorehouseReceiptDocumentDetailses.Add(StorehouseReceiptDocumentDetails2);

                        break;
                    }
                default:
                    break;
            }
        };
    }
}
