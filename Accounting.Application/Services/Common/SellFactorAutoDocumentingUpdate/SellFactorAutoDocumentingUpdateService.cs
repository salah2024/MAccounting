using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Constants;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Microsoft.EntityFrameworkCore;
using Recurly.Resources;

namespace Accounting.Application.Services.Common.SellFactorAutoDocumentingUpdate;

public class SellFactorAutoDocumentingUpdateService
{

    private static List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto>
    GetPropertySubPropertyNames1(List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto> lstPSIds)
    {
        List<GetAllProductModelPropertySubPropertyForSellFactorAutoDto> lstPMPS =
            new List<GetAllProductModelPropertySubPropertyForSellFactorAutoDto>();
        foreach (var item in lstPSIds)
        {
            GetAllProductModelPropertySubPropertyForSellFactorAutoDto PS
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

        List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto> lstPMPSString =
            new List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto>();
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
            GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto PSString =
                new GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto();
            PSString.PropertyName = P.PropertyName;
            PSString.SubPropertyNames = SubPropertys;
            lstPMPSString.Add(PSString);
        }
        return lstPMPSString;
    }

    private static void AddDetailed(IDataBaseContext _context, clsAccountingHead? CurrentAH, clsDocumentDetails documentDetails, DateTime dateTimeNow, Guid gCurrentId,
        decimal dSize, string strPS, clsProductModelStockSellFactor? item, decimal dWeight, Guid? CustomerPlaceInfoId, string? CustomerPlaceInfoName)
    {
        if (CurrentAH != null)
        {
            if (CurrentAH.IsDetailed)
            {
                clsDocumentDetailsRequiredDetailedValue documentDetailsRequiredDetailedValue = new clsDocumentDetailsRequiredDetailedValue
                {
                    InsertDateTime = DateTime.Now,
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
                        documentDetailsRequiredDetailedValue.ProductModelStockCount = item.Count;
                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsProductModelStock)
                    {
                        documentDetailsRequiredDetailedValue.ProductModelStockId = item.ProductModelStockId;
                        documentDetailsRequiredDetailedValue.ProductName = item.ProductModelStock.ProductModel.Product.Name + " - " + item.ProductModelStock.ProductModel.Name;
                    }
                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsCustomerPlaceInfo)
                    {
                        documentDetailsRequiredDetailedValue.CustomerPlaceInfoId = CustomerPlaceInfoId;
                        documentDetailsRequiredDetailedValue.CustomerPlaceName = CustomerPlaceInfoName;
                    }
                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsWeight)
                        documentDetailsRequiredDetailedValue.Weight = dWeight.ToString();
                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsStorehouse)
                        documentDetailsRequiredDetailedValue.Storehouse = item.ProductModelStock.Storehouse.Name;
                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsAccountNumber)
                        documentDetailsRequiredDetailedValue.AccountingNumber = "";

                    _context.DocumentDetailsRequiredDetailedValues.Add(documentDetailsRequiredDetailedValue);
                }
            }
        }
    }

    public static void SellFactorAutoDocumenting(IDataBaseContext _context, Guid SellFactorId, clsDocument Document, long lngDDReview,
        string UserFullName, Guid gCurrentId, DateTime _dateTimeNow, Guid LanguageId, bool? blnAnswerBool)
    {
        decimal? dTax = ConstantKeys.SystemTax;
        decimal? dToll = ConstantKeys.SystemToll;
        string AnswerValueTypeName = ConstantKeys.SystemTollAndTaxTypeName;

        var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();

        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        clsBaseInfo BaseInfo = AllBaseInfo.First(x => x.ID == CurrentCurrencyId);

        string CurrentCurrencyName = BaseInfo.Name;

        //در صورتی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
        bool blnIsDoneCurrencyRound = false;
        if (CurrentCurrencyName.ToLower() == "rial")
        {
            blnIsDoneCurrencyRound = true;
        }

        List<clsAccountingHead> lstAccountingHead = _context.AccountingHeads.Include(x => x.AccountingHeadRequiredDetaileds).ToList();
        clsAccountingHead CurrentAH = new clsAccountingHead();

        var AllQuestionSetting = _context.QuestionSettings.ToList();
        var qry = _context.SellFactors.Include(x => x.ProductModelSellFactors).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
                                      .Include(x => x.SellFactorOtherCurrencies).ThenInclude(x => x.CurrencyType)
                                      .Include(x => x.ProductModelSellFactors).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModel).ThenInclude(x => x.ProductModelUnits).ThenInclude(x => x.ProductModelUnitSizes)
                                      .Include(x => x.ProductModelSellFactors).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.Storehouse)
                                      .Include(x => x.ProductModelSellFactors).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModelStockPropertySubProperties).ThenInclude(x => x.PropertySubProperty).ThenInclude(x => x.Property).ThenInclude(x => x.PropertyTranslates)
                                      .Include(x => x.ProductModelSellFactors).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModelStockPropertySubProperties).ThenInclude(x => x.PropertySubProperty).ThenInclude(x => x.SubProperty).ThenInclude(x => x.SubPropertyTranslates)
                                      .Include(x => x.CustomerPlaceInfo)
                                      .Where(x => x.ID == SellFactorId)
            .Select(x => new SellFactorClass
            {
                ID = x.ID,
                Code = x.Code,
                UserBuyerId = x.BuyerId,
                UserBuyer = x.UserBuyer,
                CustomerPlaceInfoId = x.CustomerPlaceInfoId,
                CustomerPlaceInfo = x.CustomerPlaceInfo,
                VisitorId = x.VisitorId,
                OffOnSellFactor = x.OffOnSellFactor,
                OffOnSellFactorInBaseCurrency = x.OffOnSellFactorInBaseCurrency,
                OffOnSellFactorTypeId = x.OffOnSellFactorTypeId,
                OffOnSellFactorType = x.OffOnSellFactorType,
                OffOnSellFactorTypeName = x.OffOnSellFactorType.Name,
                IsCarryPriceByOur = x.IsCarryPriceByOur,
                carryPriceType = x.carryPriceType,
                CarryPrice = x.CarryPrice,
                CarryPriceInBaseCurrency = x.CarryPriceInBaseCurrency,
                SellFactorType = x.SellFactorType,
                SellFactorPayingTypeId = x.SellFactorPayingTypeId,
                SellFactorPayingType = x.SellFactorPayingType,
                DocumentNumber = x.DocumentNumber,
                NumOfDoc = x.NumOfDoc,
                OtherCurrency = x.SellFactorOtherCurrencies.FirstOrDefault(),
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

        SellFactorClass? sellFactor = qry.FirstOrDefault();
        Guid? VisitorId = sellFactor.VisitorId;
        string CustomerPlaceInfoName = sellFactor.CustomerPlaceInfo != null ? sellFactor.CustomerPlaceInfo.Name : "";
        Guid? CustomerPlaceInfoId = sellFactor.CustomerPlaceInfo != null ? sellFactor.CustomerPlaceInfo.ID : null;
        clsSetting? Setting = _context.Settings.Include(x => x.QuestionSetting).FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CPPM");
        Guid? CPPMId = new Guid();
        if (Setting != null)
        {
            CPPMId = Setting.AnswerInBaseInfoId;
        }

        if (sellFactor != null)
        {
            bool blnHasOtherCurrency = false;
            //string OtherCurrencyName = "";
            if (sellFactor.OtherCurrency != null)
            {
                blnHasOtherCurrency = true;
                //    OtherCurrencyName = sellFactor.OtherCurrency.CurrencyType.Name;
                //    if (OtherCurrencyName.ToLower() != "rial")
                //    {
                //        blnIsDoneCurrencyRound = false;
                //    }
                //    else if (OtherCurrencyName.ToLower() == "rial")
                //    {
                //        blnIsDoneCurrencyRound = true;
                //    }
            }

            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefaultForRecieptses = _context.AccountingHeadDefaultForRecieptses.ToList();
            Guid SFId = Guid.NewGuid();

            //Guid DocumentTypeId = AllBaseInfo
            //    .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").Select(x => x.ID).FirstOrDefault();

            //bool blnCheck = true;
            //long number = 0;

            //if (DocNumber != 0)
            //{
            //    number = DocNumber;
            //}
            //else
            //{
            //    if (sellFactor.DocumentNumber != null && sellFactor.DocumentNumber != 0)
            //    {
            //        blnCheck = _context.Documents.Any(x => x.Number == sellFactor.DocumentNumber);
            //        number = sellFactor.DocumentNumber.Value;
            //    }
            //    if (blnCheck)
            //    {
            //        clsDocument lastDocument = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
            //        if (lastDocument != null)
            //            number = lastDocument.Number + 1;
            //        else
            //            number = 1;
            //    }
            //}
            //clsDocument document = new clsDocument
            //{
            //    Comment = "سند فاکتور فروش به شماره " + sellFactor.Code + " فروش به "
            //        + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName,
            //    ID = SFId,
            //    factorType = FactorType.SellFactor,
            //    RecordId = sellFactor.ID,
            //    CreatorId = gCurrentId,
            //    Date = DateTime.Now,
            //    Type = DocumentTypeId,
            //    IsTemp = false,
            //    Number = number,
            //    FactorCode = sellFactor.Code,
            //    InsertDateTime = DateTime.Now
            //};
            //_context.Documents.Add(document);

            Guid currentAccountingHeadId = new Guid();
            decimal dAllPriceOfProductModel = 0;
            decimal dAllBuyPriceOfEverProductModel = 0;
            //bool checkDivideCarryPriceBetweenProducts = false;
            //decimal dCarryPriceOffOnePM = 0;
            string CarryPriceType = "be calculated separately";//sellFactor.carryPriceType.Name;
            //if (sellFactor.IsCarryPriceByOur)
            //{
            //    ///در صورتی که سند حسابداری هزینه حمل بصورت جدا ثبت نگردد و هزینه حمل در بین محصولات فاکتور تقسیم گردد
            //    if (CarryPriceType.ToLower() == "divide between products")
            //    {
            //        checkDivideCarryPriceBetweenProducts = true;
            //        long AllProductCountInSHR = 0;
            //        ///کل اقلام موجود در فاکتور جمع میگردد تا هزینه حمل هر کدام از محصولات بدست آید
            //        foreach (var item in sellFactor.ProductModelStockSellFactors)
            //        {
            //            AllProductCountInSHR += item.Count;
            //        }
            //        dCarryPriceOffOnePM = sellFactor.CarryPrice / AllProductCountInSHR;
            //    }
            //}

            int OrderDebtor = 1;
            int OrderAllDebtor = 1000;
            int OrderCarryPriceD = 2000;
            int OrderOffOnEverPMD = 3000;
            int OrderPoorsantVisitorD = 4000;
            //////
            int OrderCreditor = 5000;
            int OrderAllCreditor = 6000;
            int OrderCarryPriceC = 7000;
            int OrderOffOnEverPMC = 8000;
            int OrderPoorsantVisitorC = 9000;

            Guid? AccountingHeadUserId = null;
            string PayingType = sellFactor.SellFactorPayingType.Name.ToLower();
            string PricingTypeName = AllBaseInfo.FirstOrDefault(x => x.ID == CPPMId) != null ? AllBaseInfo.First(x => x.ID == CPPMId).Name : "";
            Guid currentAccountingHeadBuyPriceId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDTPSI") != null ?
                                                   lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDTPSI").AccountingHeadId : new Guid();

            decimal dSumPoorsantVisitor = 0;
            decimal dSumOffOnEverProductModel = 0;
            string strProductFullName = "";
            switch (PayingType)
            {
                ///بدهکار
                case "debtor":
                    {
                        ///
                        ///طرف بستانکار
                        ///کل اقلام موجود در فاکتور بایستی بستانکار شوند
                        //long order = 2;
                        foreach (var item in sellFactor.ProductModelSellFactors)
                        {
                            decimal dSellPrice = item.SellPrice;
                            decimal dOff = item.Off;
                            decimal dVisitorPoorsant = item.VisitorPoorsant;
                            decimal dMainSellPrice = item.ProductModelStock.MainSellPrice;
                            if (blnHasOtherCurrency)
                            {
                                dSellPrice = item.SellPriceInBaseCurrency;
                                dOff = item.OffInBaseCurrency;
                                dVisitorPoorsant = item.VisitorPoorsantInBaseCurrency;
                                dMainSellPrice = item.ProductModelStock.MainSellPriceInBaseCurrency;
                            }

                            strProductFullName = item.ProductModelStock.ProductModel.Product.Name + " - " + item.ProductModelStock.ProductModel.Name;
                            #region PropertySubPropertyItem
                            List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto> lstPMSPSIds =
                                        item.ProductModelStock.ProductModelStockPropertySubProperties == null ?
                                        new List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto>() :
                                        item.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto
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
                                List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto> PSIds =
                                    lstPMSPSIds.Count != 0 ? GetPropertySubPropertyNames1(lstPMSPSIds) : new List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto>();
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
                            clsProductModelUnit? PMUnit = item.ProductModelStock.ProductModel.ProductModelUnits != null ?
                                item.ProductModelStock.ProductModel.ProductModelUnits.FirstOrDefault() : null;
                            if (PMUnit != null)
                            {
                                clsProductModelUnitSize productModelUnitSize = PMUnit.ProductModelUnitSizes.FirstOrDefault();
                                if (productModelUnitSize != null)
                                {
                                    dSize = productModelUnitSize.length != 0 ? productModelUnitSize.length : 1 *
                                           productModelUnitSize.Width != 0 ? productModelUnitSize.Width : 1 *
                                           productModelUnitSize.Height != 0 ? productModelUnitSize.Height : 1;

                                    dWeight = productModelUnitSize.Weight;
                                }
                            }
                            #endregion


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
                                InsertDateTime = DateTime.Now
                            };
                            documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                            //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsBuyPrice2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span> بهای تمام شده کالای فروش رفته محصول " + strProductFullName + "</span></div>";
                            documentDetailsBuyPrice2.DebtorAmount = dBuyPriceOnEverProductModel;
                            documentDetailsBuyPrice2.CreditorAmount = 0;
                            documentDetailsBuyPrice2.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetailsBuyPrice2);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsBuyPrice1 = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsBuyPrice2.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsBuyPrice1);

                            //////
                            ///تفصیلی
                            /////
                            CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadBuyPriceId) != null ?
                                lstAccountingHead.First(x => x.ID == currentAccountingHeadBuyPriceId) : new clsAccountingHead();
                            AddDetailed(_context, CurrentAH, documentDetailsBuyPrice2, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                            dAllBuyPriceOfEverProductModel += dBuyPriceOnEverProductModel;

                            #endregion

                            #region Off
                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف، نبایستی تخفیف کسر شود

                            decimal dPriceOnEverProductModel = dSellPrice * item.Count; //!= 0 ? dSellPrice : dMainSellPrice) * item.Count; //item.SellPrice * item.Count;
                            decimal dOffEverProductModel = 0;
                            //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                            if (item.Off != 0)
                            {
                                if (item.OffType.Name == "%")
                                {
                                    //dPriceOnEverProductModel -= dPriceOnEverProductModel * (item.Off / 100);
                                    //dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                                    if (item.HasTaxAndToll)
                                    {
                                        decimal dTaxAndToll = 0;
                                        if (blnAnswerBool != null)
                                        {
                                            //در صورتی که مالیات قبل از تخفیف حساب شود
                                            if (!blnAnswerBool.Value)
                                            {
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
                                                        dTaxAndToll += item.Count * dToll.Value;
                                                    if (dTax != null)
                                                        dTaxAndToll += item.Count * dTax.Value;
                                                }

                                                dOffEverProductModel = (dPriceOnEverProductModel + dTaxAndToll) * (dOff / 100);
                                            }
                                            else
                                            {
                                                dOffEverProductModel = dPriceOnEverProductModel * (dOff / 100);
                                            }
                                        }
                                        else
                                        {
                                            dOffEverProductModel = dPriceOnEverProductModel * (dOff / 100);
                                        }
                                    }
                                    else
                                    {
                                        dOffEverProductModel = dPriceOnEverProductModel * (dOff / 100); //(item.Off / 100);
                                    }
                                }
                                else if (item.OffType.Name.ToLower() == "currency")
                                {
                                    //dPriceOnEverProductModel -= item.Off;
                                    dOffEverProductModel = dOff * item.Count; //item.Off;
                                }

                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dOffEverProductModel = Math.Round(dOffEverProductModel);
                                }
                                #region DocForOff

                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND") != null ?
                                                          lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId
                                                          : new Guid();

                                clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = sellFactor.UserBuyerId,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                documentDetailsOffOnEverPM.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                    "<div><span> فروش " + strProductFullName + "</span></div>" +
                                    "<div><span> بابت تخفیف فروش " + item.Count + " " + strProductFullName + " به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsOffOnEverPM.DebtorAmount = dOffEverProductModel;
                                documentDetailsOffOnEverPM.CreditorAmount = 0;
                                documentDetailsOffOnEverPM.Order = OrderOffOnEverPMD++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnEverPM = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnEverPM);


                                //////
                                ///تفصیلی روی تخفیف
                                /////
                                CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                AddDetailed(_context, CurrentAH, documentDetailsOffOnEverPM, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dSumOffOnEverProductModel += dOffEverProductModel;
                                #endregion

                            }
                            #endregion

                            #region PoorsantVisitor
                            ////پورسانت ویزیتور برایش سند جداگانه ثبت میگردد
                            ///
                            decimal dPriceOfPoorsantVisitor = 0;
                            if (item.VisitorPoorsant != 0)
                            {
                                if (item.VisitorPoorsantType.Name == "%")
                                {
                                    dPriceOfPoorsantVisitor = dPriceOnEverProductModel * (dVisitorPoorsant / 100); //(item.VisitorPoorsant / 100);
                                    //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                    if (blnIsDoneCurrencyRound)
                                    {
                                        dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                    }
                                }
                                else if (item.VisitorPoorsantType.Name.ToLower() == "currency")
                                {
                                    dPriceOfPoorsantVisitor = item.Count * dVisitorPoorsant; //item.VisitorPoorsant;
                                }
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                }
                                dSumPoorsantVisitor += dPriceOfPoorsantVisitor;


                                //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP"))
                                //{
                                //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP");
                                //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                //    AccountingHeadUserId = currentAccountingHead.UserId;
                                //}
                                //else
                                //{
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP").AccountingHeadId;
                                //}

                                clsDocumentDetails documentDetailsPoorsantVisitor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    //UserInfoId = VisitorId,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsPoorsantVisitor.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsPoorsantVisitor.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;
                                documentDetailsPoorsantVisitor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsPoorsantVisitor.DebtorAmount = dPriceOfPoorsantVisitor;
                                documentDetailsPoorsantVisitor.CreditorAmount = 0;
                                documentDetailsPoorsantVisitor.Order = OrderPoorsantVisitorD++;
                                _context.DocumentDetailses.Add(documentDetailsPoorsantVisitor);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsPoorsantVisitor = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsPoorsantVisitor.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsPoorsantVisitor);

                                //////
                                ///تفصیلی
                                /////
                                CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                AddDetailed(_context, CurrentAH, documentDetailsPoorsantVisitor, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                            }
                            #endregion
                            //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                            //if (checkDivideCarryPriceBetweenProducts)
                            //{
                            //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                            //}

                            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP"))
                            {
                                clsAccountingHeadSellFactor? currentAccountingHead = sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                            }

                            //currentAccountingHeadId =
                            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?
                            //    sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;

                            clsDocumentDetails documentDetailsdebtor = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review
                            };
                            documentDetailsdebtor.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsdebtor.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;
                            //var aaa = lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault();
                            documentDetailsdebtor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span> فروش " + strProductFullName + "</span></div>" +
                                "<div><span> بابت فروش " + item.Count + " " + strProductFullName + " به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsdebtor.DebtorAmount = 0;
                            documentDetailsdebtor.CreditorAmount = dPriceOnEverProductModel;
                            documentDetailsdebtor.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetailsdebtor);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsDebtor = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsdebtor.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsDebtor);

                            //////
                            ///تفصیلی
                            /////
                            ///

                            CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);

                            AddDetailed(_context, CurrentAH, documentDetailsdebtor, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                            dAllPriceOfProductModel += dPriceOnEverProductModel;
                            ///بستانکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                //string AnswerValueTypeName = _context.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper()).Answer.Name;
                                //decimal? dToll = _context.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper())?.AnswerValue;
                                //decimal? dTax = _context.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper())?.AnswerValue;


                                if (AnswerValueTypeName == "%")
                                {
                                    if (blnAnswerBool != null)
                                    {
                                        //در صورتی که تخفیف قبل از مالیات حساب شود
                                        if (blnAnswerBool.Value)
                                        {
                                            decimal dPriceOnEverProductModelWithOff = dPriceOnEverProductModel - dOffEverProductModel;
                                            if (dToll != null)
                                                dTaxAndToll += dPriceOnEverProductModelWithOff * (dToll.Value / 100);
                                            if (dTax != null)
                                                dTaxAndToll += dPriceOnEverProductModelWithOff * (dTax.Value / 100);
                                        }
                                        //در صورتی که مالیات قبل از تخفیف حساب شود
                                        else
                                        {
                                            if (dToll != null)
                                                dTaxAndToll += dPriceOnEverProductModel * (dToll.Value / 100);
                                            if (dTax != null)
                                                dTaxAndToll += dPriceOnEverProductModel * (dTax.Value / 100);
                                        }
                                    }
                                }
                                else if (AnswerValueTypeName.ToLower() == "currency")
                                {
                                    if (dToll != null)
                                        dTaxAndToll += item.Count * dToll.Value;
                                    if (dTax != null)
                                        dTaxAndToll += item.Count * dTax.Value;
                                }


                                currentAccountingHeadId =
                                    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dTaxAndToll = Math.Round(dTaxAndToll);
                                }
                                documentDetailsdebtor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review
                                };
                                documentDetailsdebtor.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsdebtor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span> فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + strProductFullName + " به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsdebtor.DebtorAmount = 0;
                                documentDetailsdebtor.CreditorAmount = dTaxAndToll;
                                documentDetailsdebtor.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsdebtor);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsDebtor1 = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsdebtor.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsDebtor1);

                                //////
                                ///تفصیلی
                                /////
                                CurrentAH = lstAccountingHead.First(x => x.ID == currentAccountingHeadId);
                                AddDetailed(_context, CurrentAH, documentDetailsdebtor, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dAllPriceOfProductModel += dTaxAndToll;
                            }
                        }


                        ////AllPoorsantVisitor
                        #region PoorsantVisitor

                        if (dSumPoorsantVisitor != 0)
                        {
                            //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP"))
                            //{
                            //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP");
                            //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //    AccountingHeadUserId = currentAccountingHead.UserId;
                            //}
                            //else
                            //{
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP").AccountingHeadId;
                            //}

                            clsDocumentDetails documentDetailsVisitorPoorsant = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = VisitorId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsVisitorPoorsant.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsVisitorPoorsant.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;
                            documentDetailsVisitorPoorsant.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> جمع کل پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsVisitorPoorsant.DebtorAmount = 0;
                            documentDetailsVisitorPoorsant.CreditorAmount = dSumPoorsantVisitor;
                            documentDetailsVisitorPoorsant.Order = OrderPoorsantVisitorC++;
                            _context.DocumentDetailses.Add(documentDetailsVisitorPoorsant);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsVisitorPoorsant = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsVisitorPoorsant.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsVisitorPoorsant);

                        }
                        #endregion
                        #region AllBuyPrice
                        /////
                        ///طرف بستانکار
                        //////جمع کل بهای تمام شده بستانکار میشود
                        ///
                        Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCTPSI").AccountingHeadId;
                        clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = DateTime.Now
                        };
                        documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                        //documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                        //AccountingHeadUserId = null;

                        documentDetailsBuyPrice.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).FirstOrDefault().Name + "</span></div>" +
                            "<div><span> بهای تمام شده کالاها، برای فاکتور شماره " + sellFactor.Code + "</span></div>";
                        documentDetailsBuyPrice.CreditorAmount = dAllBuyPriceOfEverProductModel;
                        documentDetailsBuyPrice.DebtorAmount = 0;
                        documentDetailsBuyPrice.Order = OrderAllCreditor++;
                        _context.DocumentDetailses.Add(documentDetailsBuyPrice);

                        clsSellFactorDocumentDetails SellFactorDocumentDetailsBuyPrice = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetailsBuyPrice.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsBuyPrice);

                        #endregion

                        ////بدهکار
                        ///
                        #region SumOffOnEverPM
                        ///جمع کل تخفیفات بستانکار میشود
                        ///
                        if (dSumOffOnEverProductModel != 0)
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                            clsDocumentDetails documentDetailsAllOffOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsAllOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsAllOffOnEverPM.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت جمع تخفیفات فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsAllOffOnEverPM.DebtorAmount = 0;
                            documentDetailsAllOffOnEverPM.CreditorAmount = dSumOffOnEverProductModel;
                            documentDetailsAllOffOnEverPM.Order = OrderOffOnEverPMC;
                            documentDetailsAllOffOnEverPM.OrderForReport = 2;
                            _context.DocumentDetailses.Add(documentDetailsAllOffOnEverPM);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnSellFactor = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsAllOffOnEverPM.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnSellFactor);
                        }
                        #endregion

                        ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                        decimal dOffOnSellFactor = sellFactor.OffOnSellFactor;
                        if (blnHasOtherCurrency)
                        {
                            dOffOnSellFactor = sellFactor.OffOnSellFactorInBaseCurrency;
                        }

                        if (dOffOnSellFactor != 0)
                        {
                            string offOnStoreHouseReceiptTypeName = sellFactor.OffOnSellFactorType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                            {
                                dOffOnSellFactor = (dAllPriceOfProductModel - dSumOffOnEverProductModel) * (dOffOnSellFactor / 100); //(sellFactor.OffOnSellFactor / 100);
                            }
                            //else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                            // dOffOnSellFactor = dOffOnSellFactor;//sellFactor.OffOnSellFactor;

                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                dOffOnSellFactor = Math.Round(dOffOnSellFactor);
                            }

                            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND"))
                            {
                                clsAccountingHeadSellFactor? currentAccountingHead = sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //        sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND") ?
                            //        sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId :
                            //        lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;
                            clsDocumentDetails documentDetailsOffOnSellFactor = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsOffOnSellFactor.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOffOnSellFactor.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsOffOnSellFactor.DebtorAmount = dOffOnSellFactor;
                            documentDetailsOffOnSellFactor.CreditorAmount = 0;
                            documentDetailsOffOnSellFactor.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetailsOffOnSellFactor);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnSellFactor = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOffOnSellFactor.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnSellFactor);

                            ///تخفیف روی فاکتور بستانکار میشود
                            ///

                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                            clsDocumentDetails documentDetailsAllOffCreditor = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsAllOffCreditor.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsAllOffCreditor.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsAllOffCreditor.DebtorAmount = 0;
                            documentDetailsAllOffCreditor.CreditorAmount = dOffOnSellFactor;
                            documentDetailsAllOffCreditor.Order = OrderCreditor++;
                            documentDetailsAllOffCreditor.OrderForReport = 3;
                            _context.DocumentDetailses.Add(documentDetailsAllOffCreditor);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnSellFactorCreditor = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsAllOffCreditor.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnSellFactorCreditor);
                        }
                        if (sellFactor.IsCarryPriceByOur)
                        {
                            decimal dCarryPrice = sellFactor.CarryPrice;
                            if (blnHasOtherCurrency)
                            {
                                dCarryPrice = sellFactor.CarryPriceInBaseCurrency != null ? sellFactor.CarryPriceInBaseCurrency.Value : 0;
                            }
                            if (dCarryPrice != 0)
                            {
                                ///بستانکار
                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                if (CarryPriceType.ToLower() == "be calculated separately")
                                {
                                    //هزینه حمل بستانکار میشود

                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                                    //    sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;

                                    clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails1.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    documentDetails1.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetails1.DebtorAmount = 0;
                                    documentDetails1.CreditorAmount = dCarryPrice; //sellFactor.CarryPrice;
                                    documentDetails1.Order = OrderCarryPriceC++;
                                    _context.DocumentDetailses.Add(documentDetails1);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetails2 = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails1.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails2);

                                    //هزینه حمل بدهکار میشود

                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                    }
                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                                    //    sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;

                                    clsDocumentDetails documentDetails2 = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetails2.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails2.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;
                                    documentDetails2.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetails2.DebtorAmount = dCarryPrice; //sellFactor.CarryPrice;
                                    documentDetails2.CreditorAmount = 0;
                                    documentDetails2.Order = OrderCarryPriceD++;
                                    _context.DocumentDetailses.Add(documentDetails2);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetails3 = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails2.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails3);

                                    //dAllPriceOfProductModel += sellFactor.CarryPrice;
                                }
                            }
                        }
                        /////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود

                        if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD"))
                        {
                            clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD");
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        }


                        //currentAccountingHeadId =
                        //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                        //sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;

                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = DateTime.Now,
                            Review = lngDDReview,
                            //DocumentReviewNumber = Document.review

                        };
                        documentDetails.AccountingHeadId = currentAccountingHeadId;
                        documentDetails.UserInfoId = AccountingHeadUserId;
                        AccountingHeadUserId = null;

                        documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                        documentDetails.CreditorAmount = 0;
                        documentDetails.DebtorAmount = dAllPriceOfProductModel; //- dOffOnSellFactor;
                        documentDetails.Order = OrderAllDebtor++;
                        documentDetails.OrderForReport = 1;
                        _context.DocumentDetailses.Add(documentDetails);

                        clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetails.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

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
                        else if (PayingType == "online")
                        {
                            strCreditorText = "CAHSFCPON";
                            strDeptorText = "CAHSFDPON";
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
                        foreach (var item in sellFactor.ProductModelSellFactors)
                        {
                            decimal dSellPrice = item.SellPrice;
                            decimal dOff = item.Off;
                            decimal dVisitorPoorsant = item.VisitorPoorsant;
                            decimal dMainSellPrice = item.ProductModelStock.MainSellPrice;
                            if (blnHasOtherCurrency)
                            {
                                dSellPrice = item.SellPriceInBaseCurrency;
                                dOff = item.OffInBaseCurrency;
                                dVisitorPoorsant = item.VisitorPoorsantInBaseCurrency;
                                dMainSellPrice = item.ProductModelStock.MainSellPriceInBaseCurrency;
                            }

                            strProductFullName = item.ProductModelStock.ProductModel.Product.Name + " - " + item.ProductModelStock.ProductModel.Name;

                            #region PropertySubPropertyItem
                            List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto> lstPMSPSIds =
                                        item.ProductModelStock.ProductModelStockPropertySubProperties == null ?
                                        new List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto>() :
                                        item.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto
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
                                List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto> PSIds =
                                    lstPMSPSIds.Count != 0 ? GetPropertySubPropertyNames1(lstPMSPSIds) : new List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto>();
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
                            clsProductModelUnit? PMUnit = item.ProductModelStock.ProductModel.ProductModelUnits != null ?
                                item.ProductModelStock.ProductModel.ProductModelUnits.FirstOrDefault() : null;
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


                            #region DocForAllBuyPrice

                            if (item.ProductModelStock.ProductModel.PricingTypeId != null)
                            {
                                PricingTypeName = item.ProductModelStock.ProductModel.PricingType.Name;
                            }

                            decimal dBuyPriceOfEverProductModel = 0;
                            switch (PricingTypeName.ToUpper())
                            {
                                case "FIFO":
                                    {
                                        dBuyPriceOfEverProductModel = item.ProductModelStock.FIFOPrice * item.Count;
                                        break;
                                    }
                                case "LIFO":
                                    {
                                        dBuyPriceOfEverProductModel = item.ProductModelStock.LIFOPrice * item.Count;
                                        break;
                                    }
                                case "MANUAL":
                                    {
                                        dBuyPriceOfEverProductModel = item.ProductModelStock.ManualPrice * item.Count;
                                        break;
                                    }
                                case "AVERAGE":
                                    {
                                        dBuyPriceOfEverProductModel = item.ProductModelStock.AVGPrice * item.Count;
                                        break;
                                    }
                                default:
                                    {
                                        dBuyPriceOfEverProductModel = item.ProductModelStock.FIFOPrice * item.Count;
                                        break;
                                    }
                            }


                            clsDocumentDetails documentDetailsBuyPrice2 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = DateTime.Now
                            };
                            documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                            //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsBuyPrice2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span> بهای تمام شده کالای فروش رفته محصول " + strProductFullName + "</span></div>";
                            documentDetailsBuyPrice2.DebtorAmount = dBuyPriceOfEverProductModel;
                            documentDetailsBuyPrice2.CreditorAmount = 0;
                            documentDetailsBuyPrice2.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetailsBuyPrice2);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsBuyPrice1 = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsBuyPrice2.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsBuyPrice1);

                            //////
                            ///تفصیلی
                            /////
                            CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadBuyPriceId);
                            AddDetailed(_context, CurrentAH, documentDetailsBuyPrice2, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                            dAllBuyPriceOfEverProductModel += dBuyPriceOfEverProductModel;

                            #endregion

                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف، نبایستی تخفیف کسر شود
                            decimal dPriceOnEverProductModel = dSellPrice * item.Count; //!= 0 ? dSellPrice : dMainSellPrice) * item.Count;
                            decimal dOffEverProductModel = 0;
                            //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                            if (dOff != 0)
                            {
                                if (item.OffType.Name == "%")
                                {

                                    //dPriceOnEverProductModel -= dPriceOnEverProductModel * (item.Off / 100);
                                    //dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                                    if (item.HasTaxAndToll)
                                    {
                                        decimal dTaxAndToll = 0;
                                        if (blnAnswerBool != null)
                                        {
                                            //در صورتی که مالیات قبل از تخفیف حساب شود
                                            if (!blnAnswerBool.Value)
                                            {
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
                                                        dTaxAndToll += item.Count * dToll.Value;
                                                    if (dTax != null)
                                                        dTaxAndToll += item.Count * dTax.Value;
                                                }

                                                dOffEverProductModel = (dPriceOnEverProductModel + dTaxAndToll) * (dOff / 100);
                                            }
                                            else
                                            {
                                                dOffEverProductModel = dPriceOnEverProductModel * (dOff / 100);
                                            }
                                        }
                                        else
                                        {
                                            dOffEverProductModel = dPriceOnEverProductModel * (dOff / 100);
                                        }
                                    }
                                    else
                                    {
                                        dOffEverProductModel = dPriceOnEverProductModel * (dOff / 100);
                                    }
                                }
                                else if (item.OffType.Name.ToLower() == "currency")
                                {
                                    //dPriceOnEverProductModel -= item.Off;
                                    dOffEverProductModel = dOff * item.Count;
                                }
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dOffEverProductModel = Math.Round(dOffEverProductModel);
                                }
                                #region DocForOff
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;

                                clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = sellFactor.UserBuyerId,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                documentDetailsOffOnEverPM.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                    "<div><span> فروش " + strProductFullName + "</span></div>" +
                                    "<div><span> بابت تخفیف فروش " + item.Count + " " + strProductFullName + " به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsOffOnEverPM.DebtorAmount = dOffEverProductModel;
                                documentDetailsOffOnEverPM.CreditorAmount = 0;
                                documentDetailsOffOnEverPM.Order = OrderOffOnEverPMD++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnEverPM = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnEverPM);


                                //////
                                ///تفصیلی روی تخفیف
                                /////
                                CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                AddDetailed(_context, CurrentAH, documentDetailsOffOnEverPM, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dSumOffOnEverProductModel += dOffEverProductModel;
                                #endregion
                                //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                                //if (checkDivideCarryPriceBetweenProducts)
                                //{
                                //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                                //}
                            }

                            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP"))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?
                            //    sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                            clsDocumentDetails documentDetailsOnEverProductModel = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsOnEverProductModel.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsOnEverProductModel.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            documentDetailsOnEverProductModel.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span> فروش " + strProductFullName + "</span></div>" +
                                "<div><span> بابت فروش " + item.Count + " " + strProductFullName + " به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsOnEverProductModel.DebtorAmount = 0;
                            documentDetailsOnEverProductModel.CreditorAmount = dPriceOnEverProductModel;
                            documentDetailsOnEverProductModel.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetailsOnEverProductModel);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOnEverProductModel = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOnEverProductModel.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOnEverProductModel);

                            //////
                            ///تفصیلی
                            /////
                            CurrentAH = lstAccountingHead.First(x => x.ID == currentAccountingHeadId);
                            AddDetailed(_context, CurrentAH, documentDetailsOnEverProductModel, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                            dAllPriceOfProductModel += dPriceOnEverProductModel;
                            //}
                            //else
                            //    dAllPriceOfProductModel += dPriceOnEverProductModel;


                            #region PoorsantVisitor
                            ////پورسانت ویزیتور برایش سند جداگانه ثبت میگردد
                            ///
                            decimal dPriceOfPoorsantVisitor = 0;
                            if (item.VisitorPoorsant != 0)
                            {
                                if (item.VisitorPoorsantType.Name == "%")
                                {
                                    dPriceOfPoorsantVisitor = dPriceOnEverProductModel * (item.VisitorPoorsant / 100);
                                    //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                    if (blnIsDoneCurrencyRound)
                                    {
                                        dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                    }
                                }
                                else if (item.VisitorPoorsantType.Name.ToLower() == "currency")
                                {
                                    dPriceOfPoorsantVisitor = item.Count * item.VisitorPoorsant;
                                }
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                }
                                dSumPoorsantVisitor += dPriceOfPoorsantVisitor;


                                if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP"))
                                {
                                    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP");
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP").AccountingHeadId;
                                }

                                clsDocumentDetails documentDetailsPoorsantVisitor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsPoorsantVisitor.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsPoorsantVisitor.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                documentDetailsPoorsantVisitor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsPoorsantVisitor.DebtorAmount = dPriceOfPoorsantVisitor;
                                documentDetailsPoorsantVisitor.CreditorAmount = 0;
                                documentDetailsPoorsantVisitor.Order = OrderPoorsantVisitorD++;
                                _context.DocumentDetailses.Add(documentDetailsPoorsantVisitor);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsPoorsantVisitor = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsPoorsantVisitor.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsPoorsantVisitor);

                                //////
                                ///تفصیلی
                                /////
                                CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                AddDetailed(_context, CurrentAH, documentDetailsPoorsantVisitor, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                            }
                            #endregion

                            ///بستانکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                //string AnswerValueTypeName = _context.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper()).Answer.Name;
                                //decimal? dToll = _context.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper())?.AnswerValue;
                                //decimal? dTax = _context.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper())?.AnswerValue;
                                if (AnswerValueTypeName == "%")
                                {
                                    if (blnAnswerBool != null)
                                    {
                                        //در صورتی که تخفیف قبل از مالیات حساب شود
                                        if (blnAnswerBool.Value)
                                        {
                                            decimal dPriceOnEverProductModelWithOff = dPriceOnEverProductModel - dOffEverProductModel;
                                            if (dToll != null)
                                                dTaxAndToll += dPriceOnEverProductModelWithOff * (dToll.Value / 100);
                                            if (dTax != null)
                                                dTaxAndToll += dPriceOnEverProductModelWithOff * (dTax.Value / 100);
                                        }
                                        //در صورتی که مالیات قبل از تخفیف حساب شود
                                        else
                                        {
                                            if (dToll != null)
                                                dTaxAndToll += dPriceOnEverProductModel * (dToll.Value / 100);
                                            if (dTax != null)
                                                dTaxAndToll += dPriceOnEverProductModel * (dTax.Value / 100);
                                        }
                                    }
                                }
                                else if (AnswerValueTypeName.ToLower() == "currency")
                                {
                                    if (dToll != null)
                                        dTaxAndToll += item.Count * dToll.Value;
                                    if (dTax != null)
                                        dTaxAndToll += item.Count * dTax.Value;
                                }
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dTaxAndToll = Math.Round(dTaxAndToll);
                                }
                                currentAccountingHeadId =
                                    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATC").AccountingHeadId;
                                clsDocumentDetails documentDetailsTT = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsTT.AccountingHeadId = currentAccountingHeadId;


                                documentDetailsTT.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span> فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + strProductFullName + " به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsTT.DebtorAmount = 0;
                                documentDetailsTT.CreditorAmount = dTaxAndToll;
                                documentDetailsTT.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsTT);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsTT = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsTT.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsTT);

                                //////
                                ///تفصیلی
                                /////
                                CurrentAH = lstAccountingHead.First(x => x.ID == currentAccountingHeadId);
                                AddDetailed(_context, CurrentAH, documentDetailsTT, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dAllPriceOfProductModel += dTaxAndToll;
                            }
                        }
                        ////AllPoorsantVisitor
                        #region PoorsantVisitor

                        if (dSumPoorsantVisitor != 0)
                        {
                            //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP"))
                            //{
                            //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP");
                            //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //    AccountingHeadUserId = currentAccountingHead.UserId;
                            //}
                            //else
                            //{
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP").AccountingHeadId;
                            //}

                            clsDocumentDetails documentDetailsVisitorPoorsant = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = VisitorId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsVisitorPoorsant.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsVisitorPoorsant.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;
                            documentDetailsVisitorPoorsant.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> جمع کل پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsVisitorPoorsant.DebtorAmount = 0;
                            documentDetailsVisitorPoorsant.CreditorAmount = dSumPoorsantVisitor;
                            documentDetailsVisitorPoorsant.Order = OrderPoorsantVisitorC++;
                            _context.DocumentDetailses.Add(documentDetailsVisitorPoorsant);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsVisitorPoorsant = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsVisitorPoorsant.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsVisitorPoorsant);

                        }
                        #endregion

                        #region AllBuyPrice
                        /////
                        ///طرف بستانکار
                        //////جمع کل بهای تمام شده بستانکار میشود
                        ///
                        Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCTPSI").AccountingHeadId;
                        clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = DateTime.Now
                        };
                        documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                        //documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                        //AccountingHeadUserId = null;

                        documentDetailsBuyPrice.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).FirstOrDefault().Name + "</span></div>" +
                            "<div><span> بهای تمام شده کالاها، برای فاکتور شماره " + sellFactor.Code + "</span></div>";
                        documentDetailsBuyPrice.CreditorAmount = dAllBuyPriceOfEverProductModel;
                        documentDetailsBuyPrice.DebtorAmount = 0;
                        documentDetailsBuyPrice.Order = OrderCreditor++;
                        _context.DocumentDetailses.Add(documentDetailsBuyPrice);

                        clsSellFactorDocumentDetails SellFactorDocumentDetailsBuyPrice = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetailsBuyPrice.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsBuyPrice);

                        #endregion

                        ////بدهکار

                        #region SumOffOnEverPM
                        ///جمع کل تخفیفات بستانکار میشود
                        ///
                        if (dSumOffOnEverProductModel != 0)
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                            clsDocumentDetails documentDetailsAllOffOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsAllOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsAllOffOnEverPM.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت جمع تخفیفات فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsAllOffOnEverPM.DebtorAmount = 0;
                            documentDetailsAllOffOnEverPM.CreditorAmount = dSumOffOnEverProductModel;
                            documentDetailsAllOffOnEverPM.Order = OrderOffOnEverPMC;
                            documentDetailsAllOffOnEverPM.OrderForReport = 2;
                            _context.DocumentDetailses.Add(documentDetailsAllOffOnEverPM);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnSellFactor = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsAllOffOnEverPM.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnSellFactor);

                        }
                        #endregion


                        ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                        decimal dOffOnSellFactor = sellFactor.OffOnSellFactor;
                        if (blnHasOtherCurrency)
                        {
                            dOffOnSellFactor = sellFactor.OffOnSellFactorInBaseCurrency;
                        }
                        if (dOffOnSellFactor != 0)
                        {
                            string offOnSellFactorTypeName = sellFactor.OffOnSellFactorType.Name;
                            if (offOnSellFactorTypeName == "%")
                            {
                                dOffOnSellFactor = (dAllPriceOfProductModel - dSumOffOnEverProductModel) * (dOffOnSellFactor / 100);
                            }
                            //else if (offOnSellFactorTypeName.ToLower() == "currency")
                            //    dOffOnSellFactor = sellFactor.OffOnSellFactor;


                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                dOffOnSellFactor = Math.Round(dOffOnSellFactor);
                            }

                            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND"))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;
                            }

                            //currentAccountingHeadId =
                            //        sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND") ?
                            //        sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId :
                            //        lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;

                            clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsOff.AccountingHeadId = currentAccountingHeadId;

                            documentDetailsOff.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsOff.DebtorAmount = dOffOnSellFactor;
                            documentDetailsOff.CreditorAmount = 0;
                            documentDetailsOff.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetailsOff);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOff = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOff.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOff);


                        }
                        if (sellFactor.IsCarryPriceByOur)
                        {
                            decimal dCarryPrice = sellFactor.CarryPrice;
                            if (blnHasOtherCurrency)
                            {
                                dCarryPrice = sellFactor.CarryPriceInBaseCurrency != null ? sellFactor.CarryPriceInBaseCurrency.Value : 0;
                            }
                            if (dCarryPrice != 0)
                            {
                                if (CarryPriceType.ToLower() == "be calculated separately")
                                {
                                    ///بستانکار
                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    ///

                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                                    //    sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;

                                    clsDocumentDetails documentDetailsCarryPrice = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetailsCarryPrice.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCarryPrice.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetailsCarryPrice.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetailsCarryPrice.DebtorAmount = 0;
                                    documentDetailsCarryPrice.CreditorAmount = dCarryPrice;
                                    documentDetailsCarryPrice.Order = OrderCarryPriceC++;
                                    _context.DocumentDetailses.Add(documentDetailsCarryPrice);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetailsCarryPrice = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCarryPrice.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCarryPrice);


                                    ///بدهکار
                                    ///
                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                                    //    sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;

                                    clsDocumentDetails documentDetailsCPDeptor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetailsCPDeptor.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCPDeptor.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetailsCPDeptor.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetailsCPDeptor.DebtorAmount = dCarryPrice;
                                    documentDetailsCPDeptor.CreditorAmount = 0;
                                    documentDetailsCPDeptor.Order = OrderCarryPriceD++;
                                    _context.DocumentDetailses.Add(documentDetailsCPDeptor);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetailsCPDeptor = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCPDeptor.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCPDeptor);

                                }
                            }
                        }
                        /////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        //long order1 = 1;

                        if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD"))
                        {
                            clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD");
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        }

                        //currentAccountingHeadId =
                        //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                        //sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        clsDocumentDetails documentDetails_1 = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = DateTime.Now,
                            Review = lngDDReview,
                            //DocumentReviewNumber = Document.review

                        };
                        documentDetails_1.AccountingHeadId = currentAccountingHeadId;
                        documentDetails_1.UserInfoId = AccountingHeadUserId;
                        AccountingHeadUserId = null;
                        documentDetails_1.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                        documentDetails_1.CreditorAmount = 0;
                        documentDetails_1.DebtorAmount = dAllPriceOfProductModel; //- dOffOnSellFactor;
                        documentDetails_1.Order = OrderAllDebtor++;
                        _context.DocumentDetailses.Add(documentDetails_1);

                        clsSellFactorDocumentDetails SellFactorDocumentDetails_1 = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetails_1.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails_1);


                        ///////////////////
                        ////////////////////
                        ////////////////////
                        ///////////////////////
                        ///////////////////////
                        //////////////////////
                        ///////
                        /////طرف بستانکار
                        ////////جمع کل فاکتور بستانکار میشود

                        if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText))
                        {
                            clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText);
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                        }


                        //currentAccountingHeadId =
                        //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ? //"CAHSFCNP") ?
                        //sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;

                        clsDocumentDetails documentDetails_2 = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = DateTime.Now,
                            Review = lngDDReview,
                            //DocumentReviewNumber = Document.review

                        };
                        documentDetails_2.AccountingHeadId = currentAccountingHeadId;
                        //documentDetails.UserInfoId = AccountingHeadUserId;
                        AccountingHeadUserId = null;
                        documentDetails_2.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                        documentDetails_2.CreditorAmount = dAllPriceOfProductModel - dSumOffOnEverProductModel;//);(dOffOnSellFactor
                        documentDetails_2.DebtorAmount = 0;
                        documentDetails_2.Order = OrderAllCreditor++;
                        documentDetails_2.OrderForReport = 2;
                        _context.DocumentDetailses.Add(documentDetails_2);

                        clsSellFactorDocumentDetails SellFactorDocumentDetails_2 = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetails_2.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails_2);

                        //////////////////////
                        ///////////////////////
                        ////////////////////////
                        ////////////////////////
                        //////////////////////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        //چک
                        if (PayingType == "cheque")
                        {
                            if (sellFactor.SellFactorChequePapers != null)
                            {
                                //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بدهکاری ثبت میگردد
                                foreach (var cheque in sellFactor.SellFactorChequePapers)
                                {
                                    decimal dchequeValue = cheque.Value;
                                    if (blnHasOtherCurrency)
                                    {
                                        dchequeValue = cheque.ValueInBaseCurrency;
                                    }

                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText);
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                                    //    sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;

                                    clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        //UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetailsCheque.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCheque.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetailsCheque.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>" +
                                        "<div><span> چک به سریال " + cheque.SerialNumber + " به مبلغ " + dchequeValue + " تاریخ صدور " + cheque.IssuanceDate + " و تاریخ سررسید " + cheque.DueDate
                                        + " </span></div>";
                                    documentDetailsCheque.CreditorAmount = 0;
                                    documentDetailsCheque.DebtorAmount = dchequeValue; //- dOffOnSellFactor;
                                    documentDetailsCheque.Order = OrderAllDebtor++;
                                    documentDetailsCheque.OrderForReport = 1;
                                    _context.DocumentDetailses.Add(documentDetailsCheque);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetailsCheque = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCheque.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCheque);

                                    ///موقعی که جزییات سند درج میگردد، بایستی چک هم به جدول چک های دریافتنی جزییات سند اضافه شود
                                    clsDocumentDetailsChequePaperReceived documentDetailsChequePaperReceived = new clsDocumentDetailsChequePaperReceived
                                    {
                                        InsertDateTime = DateTime.Now,
                                        CreatorId = gCurrentId,
                                        IssuanceDate = cheque.IssuanceDate,
                                        DocumentDetailsId = documentDetailsCheque.ID,
                                        Value = cheque.Value,
                                        ValueInBaseCurrency = cheque.ValueInBaseCurrency,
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
                            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText);
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                            }

                            //currentAccountingHeadId =
                            //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                            //sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;

                            clsDocumentDetails documentDetailsCash = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsCash.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsCash.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            documentDetailsCash.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsCash.CreditorAmount = 0;
                            documentDetailsCash.DebtorAmount = dAllPriceOfProductModel - (dOffOnSellFactor + dSumOffOnEverProductModel);
                            documentDetailsCash.Order = OrderAllDebtor++;
                            documentDetailsCash.OrderForReport = 1;
                            _context.DocumentDetailses.Add(documentDetailsCash);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsCash = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsCash.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCash);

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
                        foreach (var item in sellFactor.ProductModelSellFactors)
                        {
                            decimal dSellPrice = item.SellPrice;
                            decimal dOff = item.Off;
                            decimal dVisitorPoorsant = item.VisitorPoorsant;
                            decimal dMainSellPrice = item.ProductModelStock.MainSellPrice;
                            if (blnHasOtherCurrency)
                            {
                                dSellPrice = item.SellPriceInBaseCurrency;
                                dOff = item.OffInBaseCurrency;
                                dVisitorPoorsant = item.VisitorPoorsantInBaseCurrency;
                                dMainSellPrice = item.ProductModelStock.MainSellPriceInBaseCurrency;
                            }

                            strProductFullName = item.ProductModelStock.ProductModel.Product.Name + " - " + item.ProductModelStock.ProductModel.Name;

                            #region PropertySubPropertyItem
                            List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto> lstPMSPSIds =
                                        item.ProductModelStock.ProductModelStockPropertySubProperties == null ?
                                        new List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto>() :
                                        item.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto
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
                                List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto> PSIds =
                                    lstPMSPSIds.Count != 0 ? GetPropertySubPropertyNames1(lstPMSPSIds) : new List<GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto>();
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
                            clsProductModelUnit PMUnit = item.ProductModelStock.ProductModel.ProductModelUnits != null ?
                                item.ProductModelStock.ProductModel.ProductModelUnits.FirstOrDefault() : null;
                            if (PMUnit != null)
                            {
                                clsProductModelUnitSize productModelUnitSize = PMUnit.ProductModelUnitSizes.FirstOrDefault();
                                if (productModelUnitSize != null)
                                {
                                    dSize = productModelUnitSize.length != 0 ? productModelUnitSize.length : 1 *
                                           productModelUnitSize.Width != 0 ? productModelUnitSize.Width : 1 *
                                           productModelUnitSize.Height != 0 ? productModelUnitSize.Height : 1;

                                    dWeight = productModelUnitSize.Weight;
                                }
                            }
                            #endregion


                            #region DocForAllBuyPrice

                            if (item.ProductModelStock.ProductModel.PricingTypeId != null)
                            {
                                PricingTypeName = item.ProductModelStock.ProductModel.PricingType.Name;
                            }

                            decimal dBuyPriceOfEverProductModel = 0;
                            switch (PricingTypeName.ToUpper())
                            {
                                case "FIFO":
                                    {
                                        dBuyPriceOfEverProductModel = item.ProductModelStock.FIFOPrice * item.Count;
                                        break;
                                    }
                                case "LIFO":
                                    {
                                        dBuyPriceOfEverProductModel = item.ProductModelStock.LIFOPrice * item.Count;
                                        break;
                                    }
                                case "MANUAL":
                                    {
                                        dBuyPriceOfEverProductModel = item.ProductModelStock.ManualPrice * item.Count;
                                        break;
                                    }
                                case "AVERAGE":
                                    {
                                        dBuyPriceOfEverProductModel = item.ProductModelStock.AVGPrice * item.Count;
                                        break;
                                    }
                                default:
                                    {
                                        dBuyPriceOfEverProductModel = item.ProductModelStock.FIFOPrice * item.Count;
                                        break;
                                    }
                            }


                            clsDocumentDetails documentDetailsBuyPrice2 = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = DateTime.Now
                            };
                            documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                            //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsBuyPrice2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span> بهای تمام شده کالای فروش رفته محصول " + strProductFullName + "</span></div>";
                            documentDetailsBuyPrice2.DebtorAmount = dBuyPriceOfEverProductModel;
                            documentDetailsBuyPrice2.CreditorAmount = 0;
                            documentDetailsBuyPrice2.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetailsBuyPrice2);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsBuyPrice1 = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsBuyPrice2.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsBuyPrice1);

                            //////
                            ///تفصیلی
                            /////

                            CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadBuyPriceId);
                            AddDetailed(_context, CurrentAH, documentDetailsBuyPrice2, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                            dAllBuyPriceOfEverProductModel += dBuyPriceOfEverProductModel;
                            #endregion


                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر نمیشود
                            //برای هر کدام از اقلام جداگانه برای تخفیف سند زده میشود
                            decimal dPriceOnEverProductModel = dSellPrice * item.Count;// != 0 ? dSellPrice : dMainSellPrice) * item.Count; //item.SellPrice * item.Count;
                            decimal dOffEverProductModel = 0;
                            //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                            if (dOff != 0)
                            {
                                if (item.OffType.Name == "%")
                                {

                                    //dPriceOfEverProductModel -= dPriceOfEverProductModel * (item.Off / 100);
                                    //dPriceOfEverProductModel = Math.Round(dPriceOfEverProductModel);
                                    if (item.HasTaxAndToll)
                                    {
                                        decimal dTaxAndToll = 0;
                                        if (blnAnswerBool != null)
                                        {
                                            //در صورتی که مالیات قبل از تخفیف حساب شود
                                            if (!blnAnswerBool.Value)
                                            {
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
                                                        dTaxAndToll += item.Count * dToll.Value;
                                                    if (dTax != null)
                                                        dTaxAndToll += item.Count * dTax.Value;
                                                }

                                                dOffEverProductModel = (dPriceOnEverProductModel + dTaxAndToll) * (dOff / 100);
                                            }
                                            else
                                            {
                                                dOffEverProductModel = dPriceOnEverProductModel * (dOff / 100);
                                            }
                                        }
                                        else
                                        {
                                            dOffEverProductModel = dPriceOnEverProductModel * (dOff / 100);
                                        }
                                    }
                                    else
                                    {
                                        dOffEverProductModel = dPriceOnEverProductModel * (dOff / 100);
                                    }
                                }
                                else if (item.OffType.Name.ToLower() == "currency")
                                {
                                    //dPriceOfEverProductModel -= item.Off;
                                    dOffEverProductModel = dOff * item.Count;
                                }
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dOffEverProductModel = Math.Round(dOffEverProductModel);
                                }

                                #region DocForOff
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;

                                clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = sellFactor.UserBuyerId,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                documentDetailsOffOnEverPM.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                    "<div><span> فروش " + strProductFullName + "</span></div>" +
                                    "<div><span> بابت تخفیف فروش " + item.Count + " " + strProductFullName + " به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsOffOnEverPM.DebtorAmount = dOffEverProductModel;
                                documentDetailsOffOnEverPM.CreditorAmount = 0;
                                documentDetailsOffOnEverPM.Order = OrderOffOnEverPMD++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnEverPM = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnEverPM);


                                //////
                                ///تفصیلی روی تخفیف
                                /////
                                CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                AddDetailed(_context, CurrentAH, documentDetailsOffOnEverPM, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dSumOffOnEverProductModel += dOffEverProductModel;
                                #endregion
                            }

                            #region PoorsantVisitor
                            ////پورسانت ویزیتور برایش سند جداگانه ثبت میگردد
                            ///

                            decimal dPriceOfPoorsantVisitor = 0;
                            if (item.VisitorPoorsant != 0)
                            {
                                if (item.VisitorPoorsantType.Name == "%")
                                {
                                    dPriceOfPoorsantVisitor = dPriceOnEverProductModel * (dVisitorPoorsant / 100);
                                    //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                    if (blnIsDoneCurrencyRound)
                                    {
                                        dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                    }
                                }
                                else if (item.VisitorPoorsantType.Name.ToLower() == "currency")
                                {
                                    dPriceOfPoorsantVisitor = item.Count * item.VisitorPoorsant;
                                }
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                }
                                dSumPoorsantVisitor += dPriceOfPoorsantVisitor;


                                //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP"))
                                //{
                                //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP");
                                //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                //    AccountingHeadUserId = currentAccountingHead.UserId;
                                //}
                                //else
                                //{
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP").AccountingHeadId;
                                //}

                                clsDocumentDetails documentDetailsPoorsantVisitor = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsPoorsantVisitor.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsPoorsantVisitor.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;
                                documentDetailsPoorsantVisitor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsPoorsantVisitor.DebtorAmount = dPriceOfPoorsantVisitor;
                                documentDetailsPoorsantVisitor.CreditorAmount = 0;
                                documentDetailsPoorsantVisitor.Order = OrderPoorsantVisitorD++;
                                _context.DocumentDetailses.Add(documentDetailsPoorsantVisitor);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsPoorsantVisitor = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsPoorsantVisitor.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsPoorsantVisitor);


                                //////
                                ///تفصیلی روی تخفیف
                                /////
                                CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                                AddDetailed(_context, CurrentAH, documentDetailsPoorsantVisitor, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                            }
                            #endregion

                            //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                            //if (checkDivideCarryPriceBetweenProducts)
                            //{
                            //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                            //}

                            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP"))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                            }

                            //currentAccountingHeadId =
                            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?//"CAHSFCPMixedT".ToUpper()) ?
                            //    sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP".ToUpper()).AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP".ToUpper()).AccountingHeadId;
                            clsDocumentDetails documentDetails = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                //UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetails.AccountingHeadId = currentAccountingHeadId;
                            //documentDetails.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span> فروش " + strProductFullName + "</span></div>" +
                                "<div><span> بابت فروش " + item.Count + " " + strProductFullName
                                + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                            documentDetails.DebtorAmount = 0;
                            documentDetails.CreditorAmount = dPriceOnEverProductModel;
                            documentDetails.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetails);

                            clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetails.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);


                            //////
                            ///تفصیلی 
                            /////
                            CurrentAH = lstAccountingHead.First(x => x.ID == currentAccountingHeadId);
                            AddDetailed(_context, CurrentAH, documentDetails, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);


                            dAllPriceOfProductModel += dPriceOnEverProductModel;
                            ///بستانکار
                            ///در صورتی که محصول دارای مالیات و ارزش افزوده باشد، سند جدا برایش ثبت میگردد
                            if (item.HasTaxAndToll)
                            {
                                decimal dTaxAndToll = 0;
                                //string AnswerValueTypeName = _context.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CTATType".ToUpper()).Answer.Name;
                                //decimal? dToll = _context.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "EToll".ToUpper())?.AnswerValue;
                                //decimal? dTax = _context.Settings.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "ETax".ToUpper())?.AnswerValue;
                                if (AnswerValueTypeName == "%")
                                {
                                    if (blnAnswerBool != null)
                                    {
                                        //در صورتی که تخفیف قبل از مالیات حساب شود
                                        if (blnAnswerBool.Value)
                                        {
                                            decimal dPriceOnEverProductModelWithOff = dPriceOnEverProductModel - dOffEverProductModel;
                                            if (dToll != null)
                                                dTaxAndToll += dPriceOnEverProductModelWithOff * (dToll.Value / 100);
                                            if (dTax != null)
                                                dTaxAndToll += dPriceOnEverProductModelWithOff * (dTax.Value / 100);
                                        }
                                        //در صورتی که مالیات قبل از تخفیف حساب شود
                                        else
                                        {
                                            if (dToll != null)
                                                dTaxAndToll += dPriceOnEverProductModel * (dToll.Value / 100);
                                            if (dTax != null)
                                                dTaxAndToll += dPriceOnEverProductModel * (dTax.Value / 100);
                                        }
                                    }
                                }
                                else if (AnswerValueTypeName.ToLower() == "currency")
                                {
                                    if (dToll != null)
                                        dTaxAndToll += item.Count * dToll.Value;
                                    if (dTax != null)
                                        dTaxAndToll += item.Count * dTax.Value;
                                }
                                //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                                if (blnIsDoneCurrencyRound)
                                {
                                    dTaxAndToll = Math.Round(dTaxAndToll);
                                }
                                currentAccountingHeadId =
                                    lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHTATD").AccountingHeadId;
                                clsDocumentDetails documentDetailsTT = new clsDocumentDetails
                                {
                                    DocumentId = Document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = DateTime.Now,
                                    Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsTT.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsTT.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                "<div><span> فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + strProductFullName + " به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsTT.DebtorAmount = 0;
                                documentDetailsTT.CreditorAmount = dTaxAndToll;
                                documentDetailsTT.Order = OrderCreditor++;
                                _context.DocumentDetailses.Add(documentDetailsTT);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsTT = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsTT.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsTT);

                                //////
                                ///تفصیلی 
                                /////
                                CurrentAH = lstAccountingHead.First(x => x.ID == currentAccountingHeadId);
                                AddDetailed(_context, CurrentAH, documentDetailsTT, DateTime.Now, gCurrentId, dSize, strPS, item, dWeight, CustomerPlaceInfoId, CustomerPlaceInfoName);

                                dAllPriceOfProductModel += dTaxAndToll;
                            }
                        }
                        ////AllPoorsantVisitor
                        #region PoorsantVisitor

                        if (dSumPoorsantVisitor != 0)
                        {
                            //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP"))
                            //{
                            //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP");
                            //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            //    AccountingHeadUserId = currentAccountingHead.UserId;
                            //}
                            //else
                            //{
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP").AccountingHeadId;
                            //}

                            clsDocumentDetails documentDetailsVisitorPoorsant = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = VisitorId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsVisitorPoorsant.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsVisitorPoorsant.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;
                            documentDetailsVisitorPoorsant.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> جمع کل پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsVisitorPoorsant.DebtorAmount = 0;
                            documentDetailsVisitorPoorsant.CreditorAmount = dSumPoorsantVisitor;
                            documentDetailsVisitorPoorsant.Order = OrderPoorsantVisitorC++;
                            _context.DocumentDetailses.Add(documentDetailsVisitorPoorsant);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsVisitorPoorsant = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsVisitorPoorsant.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsVisitorPoorsant);
                        }
                        #endregion

                        #region AllBuyPrice
                        /////
                        ///طرف بستانکار
                        //////جمع کل بهای تمام شده بستانکار میشود
                        ///
                        Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCTPSI").AccountingHeadId;
                        clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = DateTime.Now
                        };
                        documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                        //documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                        //AccountingHeadUserId = null;

                        documentDetailsBuyPrice.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).FirstOrDefault().Name + "</span></div>" +
                            "<div><span> بهای تمام شده کالاها، برای فاکتور شماره " + sellFactor.Code + "</span></div>";
                        documentDetailsBuyPrice.CreditorAmount = dAllBuyPriceOfEverProductModel;
                        documentDetailsBuyPrice.DebtorAmount = 0;
                        documentDetailsBuyPrice.Order = OrderCreditor++;
                        _context.DocumentDetailses.Add(documentDetailsBuyPrice);

                        clsSellFactorDocumentDetails SellFactorDocumentDetailsBuyPrice = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetailsBuyPrice.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsBuyPrice);

                        #endregion

                        ////بدهکار

                        #region SumOffOnEverPM
                        ///جمع کل تخفیفات بستانکار میشود
                        ///
                        if (dSumOffOnEverProductModel != 0)
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                            clsDocumentDetails documentDetailsAllOffOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsAllOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsAllOffOnEverPM.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت جمع تخفیفات فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsAllOffOnEverPM.DebtorAmount = 0;
                            documentDetailsAllOffOnEverPM.CreditorAmount = dSumOffOnEverProductModel;
                            documentDetailsAllOffOnEverPM.Order = OrderOffOnEverPMC;
                            documentDetailsAllOffOnEverPM.OrderForReport = 2;
                            _context.DocumentDetailses.Add(documentDetailsAllOffOnEverPM);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnSellFactor = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsAllOffOnEverPM.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnSellFactor);
                        }
                        #endregion

                        ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                        decimal dOffOnSellFactor = sellFactor.OffOnSellFactor;
                        if (blnHasOtherCurrency)
                        {
                            dOffOnSellFactor = sellFactor.OffOnSellFactorInBaseCurrency;
                        }
                        if (dOffOnSellFactor != 0)
                        {
                            string offOnStoreHouseReceiptTypeName = sellFactor.OffOnSellFactorType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                            {
                                dOffOnSellFactor = (dAllPriceOfProductModel - dSumOffOnEverProductModel) * (dOffOnSellFactor / 100);
                            }
                            //else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                            //    dOffOnSellFactor = sellFactor.OffOnSellFactor;

                            //در صورتی که ارز ریال باشد، مبالغ رند میگردند
                            if (blnIsDoneCurrencyRound)
                            {
                                dOffOnSellFactor = Math.Round(dOffOnSellFactor);
                            }

                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;



                            //currentAccountingHeadId =
                            //        sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND".ToUpper()) ?
                            //        sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND".ToUpper()).AccountingHeadId :
                            //        lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND".ToUpper()).AccountingHeadId;
                            clsDocumentDetails documentDetails = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetails.AccountingHeadId = currentAccountingHeadId;

                            documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetails.DebtorAmount = dOffOnSellFactor;
                            documentDetails.CreditorAmount = 0;
                            documentDetails.Order = OrderDebtor++;
                            _context.DocumentDetailses.Add(documentDetails);

                            clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetails.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

                            //بستانکاری
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                            clsDocumentDetails documentDetailsCreditor = new clsDocumentDetails
                            {
                                DocumentId = Document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = DateTime.Now,
                                Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsCreditor.AccountingHeadId = currentAccountingHeadId;

                            documentDetailsCreditor.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsCreditor.DebtorAmount = 0;
                            documentDetailsCreditor.CreditorAmount = dOffOnSellFactor;
                            documentDetailsCreditor.Order = OrderDebtor++;
                            documentDetailsCreditor.OrderForReport = 3;
                            _context.DocumentDetailses.Add(documentDetailsCreditor);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsCreditor = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsCreditor.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCreditor);
                        }
                        if (sellFactor.IsCarryPriceByOur)
                        {
                            decimal dCarryPrice = sellFactor.CarryPrice;
                            if (dCarryPrice != 0)
                            {
                                if (blnHasOtherCurrency)
                                {
                                    dCarryPrice = sellFactor.CarryPriceInBaseCurrency != null ? sellFactor.CarryPriceInBaseCurrency.Value : 0;
                                }
                                ///بستانکار
                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                if (CarryPriceType.ToLower() == "be calculated separately")
                                {

                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                                    //    sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                    clsDocumentDetails documentDetails = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetails.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetails.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetails.DebtorAmount = 0;
                                    documentDetails.CreditorAmount = dCarryPrice;
                                    documentDetails.Order = OrderCarryPriceC++;
                                    _context.DocumentDetailses.Add(documentDetails);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

                                    ///بدهکار
                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                                    //    sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                    clsDocumentDetails documentDetailsCPDeptor = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetailsCPDeptor.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCPDeptor.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetailsCPDeptor.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetailsCPDeptor.DebtorAmount = dCarryPrice;
                                    documentDetailsCPDeptor.CreditorAmount = 0;
                                    documentDetailsCPDeptor.Order = OrderCarryPriceD++;
                                    _context.DocumentDetailses.Add(documentDetailsCPDeptor);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetailsCPDeptor = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCPDeptor.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCPDeptor);
                                }
                            }
                        }
                        ////////////////////////////////////
                        ///////////////////////////////////
                        ///////////////////////////////////
                        ///////////////////////////////////
                        //////////////////////////////////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        //long order1 = 1;

                        if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD"))
                        {
                            clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD");
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        }


                        //currentAccountingHeadId =
                        //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                        //sellFactor.AccountingHeadSellFactors.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        clsDocumentDetails documentDetailsAll = new clsDocumentDetails
                        {
                            DocumentId = Document.ID,
                            CreatorId = gCurrentId,
                            UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = DateTime.Now,
                            Review = lngDDReview,
                            //DocumentReviewNumber = Document.review

                        };
                        documentDetailsAll.AccountingHeadId = currentAccountingHeadId;
                        //documentDetailsAll.UserInfoId = AccountingHeadUserId;
                        AccountingHeadUserId = null;

                        documentDetailsAll.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                        documentDetailsAll.CreditorAmount = 0;
                        documentDetailsAll.DebtorAmount = dAllPriceOfProductModel; //- dOffOnSellFactor;
                        documentDetailsAll.Order = OrderAllDebtor++;
                        documentDetailsAll.OrderForReport = 1;
                        _context.DocumentDetailses.Add(documentDetailsAll);

                        clsSellFactorDocumentDetails SellFactorDocumentDetailsAll = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetailsAll.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsAll);

                        ///////////////////////////////
                        //////////////////////////////
                        //////////////////////////////////
                        //////////////////////////////////
                        /////////////////////////////////
                        /////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        ///چون ترکیبی میباشد در چندین رکورد درج میگردد
                        ///
                        decimal dPriceDeptor = 0;
                        if (sellFactor.SellFactorPayingTypeMixeds != null)
                        {
                            List<clsSellFactorPayingTypeMixed> lstSellFactorPayingTypeMixed = sellFactor.SellFactorPayingTypeMixeds.ToList();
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


                                if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb))
                                {
                                    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb);
                                    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                    AccountingHeadUserId = currentAccountingHead.UserId;
                                }
                                else
                                {
                                    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId;
                                }


                                //currentAccountingHeadId = PayingTypeMixed.AccountingHeadSellFactorPayingTypeMixeds.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb) ?
                                //    PayingTypeMixed.AccountingHeadSellFactorPayingTypeMixeds.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId :
                                //    lstAccountingHeadDefaultForRecieptses.FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb).AccountingHeadId;

                                if (strPayingTypeName == "debtor")
                                {
                                    dPriceDeptor = PayingTypeMixed.ValuePrice;
                                    //clsDocumentDetails documentDetailsD = new clsDocumentDetails
                                    //{
                                    //    DocumentId = Document.ID,
                                    //    CreatorId = gCurrentId,
                                    //    UserInfoId = null,
                                    //    InsertDateTime = DateTime.Now
                                    //};
                                    //documentDetailsD.AccountingHeadId = currentAccountingHeadId;
                                    //documentDetailsD.UserInfoId = AccountingHeadUserId;
                                    //AccountingHeadUserId = null;

                                    //documentDetailsD.Description =
                                    //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault().Name + "</span></div>" +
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
                                    string strPayingTypeNameFarsi = "";
                                    if (strPayingTypeName == "cash")
                                    {
                                        strPayingTypeNameFarsi = "نقد";
                                    }
                                    else if(strPayingTypeName == "pos")
                                    {
                                        strPayingTypeNameFarsi = "کارتخوان";
                                    }
                                    else if(strPayingTypeName == "carttocart")
                                    {
                                        strPayingTypeNameFarsi = "کارت به کارت";
                                    }

                                    //طرف بدهکار
                                    decimal dPayingTypeMixedValuePrice = PayingTypeMixed.ValuePrice;
                                    if (blnHasOtherCurrency)
                                    {
                                        dPayingTypeMixedValuePrice = PayingTypeMixed.ValuePriceInBaseCurrency;
                                    }
                                    clsDocumentDetails documentDetails = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = sellFactor.UserBuyerId,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review

                                    };
                                    documentDetails.AccountingHeadId = currentAccountingHeadId;
                                    //documentDetails.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetails.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> مبلغ " + dPayingTypeMixedValuePrice + "</span></div>" +
                                        "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetails.CreditorAmount = 0;
                                    documentDetails.DebtorAmount = dPayingTypeMixedValuePrice;//PayingTypeMixed.ValuePrice;
                                    documentDetails.Order = OrderAllDebtor++;
                                    _context.DocumentDetailses.Add(documentDetails);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

                                    //طرف بستانکار
                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper());
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()).AccountingHeadId;
                                    }

                                    clsDocumentDetails documentDetails2 = new clsDocumentDetails
                                    {
                                        DocumentId = Document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = sellFactor.UserBuyerId,
                                        InsertDateTime = DateTime.Now,
                                        Review = lngDDReview,
                                        //DocumentReviewNumber = Document.review
                                    };
                                    documentDetails2.AccountingHeadId = currentAccountingHeadId;
                                    //documentDetails2.UserInfoId = AccountingHeadUserId;
                                    //AccountingHeadUserId = null;
                                    documentDetails2.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                        "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>" +
                                        "<div><span> پرداخت بصورت " + strPayingTypeNameFarsi + "</span></div>";
                                    documentDetails2.CreditorAmount = dPayingTypeMixedValuePrice;// - dOffOnSellFactor;
                                    documentDetails2.DebtorAmount = 0;
                                    documentDetails2.Order = OrderAllCreditor++;
                                    documentDetails2.OrderForReport = 4;
                                    _context.DocumentDetailses.Add(documentDetails2);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetails3 = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails2.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails3);

                                }
                                //در صورتی که نوع پرداخت چک باشد، به تعداد چکها بدهکاری ثبت میگردد
                                else if (strPayingTypeName == "cheque")
                                {
                                    if (PayingTypeMixed.SellFactorPayingTypeMixedChequePapers != null)
                                    {
                                        foreach (var PayingTypeMixedChequePapers in PayingTypeMixed.SellFactorPayingTypeMixedChequePapers)
                                        {
                                            decimal dPayingTypeMixedChequePapersValue = PayingTypeMixedChequePapers.Value;
                                            if (blnHasOtherCurrency)
                                            {
                                                dPayingTypeMixedChequePapersValue = PayingTypeMixedChequePapers.ValueInBaseCurrency;
                                            }
                                            ///طرف بدهکار
                                            clsDocumentDetails documentDetails = new clsDocumentDetails
                                            {
                                                DocumentId = Document.ID,
                                                CreatorId = gCurrentId,
                                                UserInfoId = sellFactor.UserBuyerId,
                                                InsertDateTime = DateTime.Now,
                                                Review = lngDDReview,
                                                //DocumentReviewNumber = Document.review
                                            };

                                            documentDetails.AccountingHeadId = currentAccountingHeadId;
                                            //documentDetails.UserInfoId = AccountingHeadUserId;
                                            AccountingHeadUserId = null;

                                            documentDetails.Description =
                                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                                "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>" +
                                                "<div><span> چک به سریال " + PayingTypeMixedChequePapers.SerialNumber + " به مبلغ " + dPayingTypeMixedChequePapersValue + " تاریخ صدور " + PayingTypeMixedChequePapers.IssuanceDate + " و تاریخ سررسید " + PayingTypeMixedChequePapers.DueDate
                                                + " </span></div>";
                                            documentDetails.CreditorAmount = 0;
                                            documentDetails.DebtorAmount = dPayingTypeMixedChequePapersValue;//PayingTypeMixedChequePapers.Value;
                                            documentDetails.Order = OrderDebtor++;
                                            _context.DocumentDetailses.Add(documentDetails);

                                            clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                            {
                                                DocumentDetailsId = documentDetails.ID,
                                                SellFactorId = SellFactorId
                                            };
                                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

                                            //طرف بستانکار
                                            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()))
                                            {
                                                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper());
                                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                                AccountingHeadUserId = currentAccountingHead.UserId;
                                            }
                                            else
                                            {
                                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()).AccountingHeadId;
                                            }

                                            clsDocumentDetails documentDetails2 = new clsDocumentDetails
                                            {
                                                DocumentId = Document.ID,
                                                CreatorId = gCurrentId,
                                                UserInfoId = sellFactor.UserBuyerId,
                                                InsertDateTime = DateTime.Now,
                                                Review = lngDDReview,
                                                //DocumentReviewNumber = Document.review
                                            };
                                            documentDetails2.AccountingHeadId = currentAccountingHeadId;
                                            //documentDetails2.UserInfoId = AccountingHeadUserId;
                                            //AccountingHeadUserId = null;
                                            documentDetails2.Description =
                                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                                "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>" +
                                                "<div><span> چک به سریال " + PayingTypeMixedChequePapers.SerialNumber + " به مبلغ " + dPayingTypeMixedChequePapersValue + " تاریخ صدور " + PayingTypeMixedChequePapers.IssuanceDate + " و تاریخ سررسید " + PayingTypeMixedChequePapers.DueDate
                                                + " </span></div>";

                                            documentDetails2.CreditorAmount = dPayingTypeMixedChequePapersValue;// - dOffOnSellFactor;
                                            documentDetails2.DebtorAmount = 0;
                                            documentDetails2.Order = OrderAllCreditor++;
                                            documentDetails2.OrderForReport = 4;
                                            _context.DocumentDetailses.Add(documentDetails2);

                                            clsSellFactorDocumentDetails SellFactorDocumentDetails3 = new clsSellFactorDocumentDetails
                                            {
                                                DocumentDetailsId = documentDetails2.ID,
                                                SellFactorId = SellFactorId
                                            };
                                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails3);

                                            ///موقعی که جزییات سند درج میگردد، بایستی چک هم به جدول چک های دریافتنی جزییات سند اضافه شود
                                            clsDocumentDetailsChequePaperReceived documentDetailsChequePaperReceived = new clsDocumentDetailsChequePaperReceived
                                            {
                                                InsertDateTime = DateTime.Now,
                                                CreatorId = gCurrentId,
                                                IssuanceDate = PayingTypeMixedChequePapers.IssuanceDate,
                                                DocumentDetailsId = documentDetails.ID,
                                                Value = PayingTypeMixedChequePapers.Value,
                                                ValueInBaseCurrency = PayingTypeMixedChequePapers.ValueInBaseCurrency,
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
                        //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()))
                        //{
                        //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper());
                        //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                        //    AccountingHeadUserId = currentAccountingHead.UserId;
                        //}
                        //else
                        //{
                        //    currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.First(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()).AccountingHeadId;
                        //}

                        //clsDocumentDetails documentDetails2 = new clsDocumentDetails
                        //{
                        //    DocumentId = Document.ID,
                        //    CreatorId = gCurrentId,
                        //    UserInfoId = sellFactor.UserBuyerId,
                        //    InsertDateTime = DateTime.Now,
                        //    Review = lngDDReview,
                        //    //DocumentReviewNumber = Document.review
                        //};
                        //documentDetails2.AccountingHeadId = currentAccountingHeadId;
                        ////documentDetails2.UserInfoId = AccountingHeadUserId;
                        ////AccountingHeadUserId = null;
                        //documentDetails2.Description =
                        //    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).First().Name + "</span></div>" +
                        //    "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                        //    "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                        //documentDetails2.CreditorAmount = dAllPriceOfProductModel - dPriceDeptor - dSumOffOnEverProductModel;// - dOffOnSellFactor;
                        //documentDetails2.DebtorAmount = 0;
                        //documentDetails2.Order = OrderAllCreditor++;
                        //_context.DocumentDetailses.Add(documentDetails2);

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
    }
}