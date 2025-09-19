using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Common.SellFactorAutoDocumentingUpdate;
using Accounting.Domain.Entities.AccountingHead;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.Common.SellFactorAutoDocumenting;

public class GetAllProductModelPropertySubPropertyStringForSellFactorAutoDto
{
    public string PropertyName { get; set; }
    public string SubPropertyNames { get; set; }
}

public class GetAllProductModelPropertySubPropertyForSellFactorAutoDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<string> lstSubPropertyName { get; set; }
}

public class GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public string SubPropertyName { get; set; }
    public DateTime InsertDateTime { get; set; }
}

public class SellFactorAutoDocumentingService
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

    public static void SellFactorAutoDocumenting(IDataBaseContext _context, Guid SellFactorId, long DocNumber, Guid gCurrentId, DateTime dateTimeNow, Guid LanguageId)
    {
        List<clsAccountingHead> lstAccountingHead = _context.AccountingHeads.ToList();
        clsAccountingHead CurrentAH = new clsAccountingHead();

        var AllBaseInfo = _context.BaseInfos.Include(x => x.BaseInfoType).ToList();
        var AllQuestionSetting = _context.QuestionSettings.ToList();
        var qry = _context.SellFactors.Include(x => x.ProductModelSellFactors).ThenInclude(x => x.ProductModelStock).ThenInclude(x => x.ProductModel).ThenInclude(x => x.Product)
            .Where(x => x.ID == SellFactorId)
            //.Include(x => x.OffOnSellFactorType)
            //.Include(x => x.AccountingHeadSellFactors).ThenInclude(x => x.QuestionSetting)
            //.Include(x => x.SellFactorPayingTypeMixeds).ThenInclude(x => x.SellFactorPayingTypeMixedChequePapers)
            //.Include(x => x.SellFactorPayingTypeMixeds).ThenInclude(x => x.AccountingHeadSellFactorPayingTypeMixeds).ThenInclude(x => x.QuestionSetting)
            //.Include(x => x.carryPriceType)
            //.Include(x => x.OffOnSellFactorType)
            //.Include(x => x.SellFactorChequePapers)
            //.Include(x => x.ProductModelStockSellFactors).ThenInclude(x => x.OffType)
            //.Include(x => x.SellFactorPayingType)
            //.Include(x => x.SellFactorType)
            //.Include(x => x.SellFactorPayingType)
            //.Include(x => x.SellFactorOtherCurrencies)
            //.FirstOrDefault(x => x.ID == SellFactorId);
            .Select(x => new SellFactorClass
            {
                ID = x.ID,
                Code = x.Code,
                UserBuyerId = x.BuyerId,
                VisitorId = x.VisitorId,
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

        SellFactorClass sellFactor = qry.FirstOrDefault();
        Guid? VisitorId = sellFactor.VisitorId;


        clsSetting Setting = _context.Settings.Include(x => x.QuestionSetting).FirstOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "CPPM");
        Guid? CPPMId = new Guid();
        if (Setting != null)
        {
            CPPMId = Setting.AnswerInBaseInfoId;
        }

        if (sellFactor != null)
        {
            List<clsAccountingHeadDefaultForReciepts> lstAccountingHeadDefaultForRecieptses = _context.AccountingHeadDefaultForRecieptses.ToList();
            Guid SFId = Guid.NewGuid();

            Guid DocumentTypeId = AllBaseInfo
                .Where(x => x.BaseInfoType.Name.ToLower() == "documenttype" && x.Name.ToLower() == "referred").Select(x => x.ID).FirstOrDefault();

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
                    clsDocument lastDocument = _context.Documents.OrderByDescending(x => x.Number).FirstOrDefault();
                    if (lastDocument != null)
                        number = lastDocument.Number + 1;
                    else
                        number = 1;
                }
            }
            clsDocument document = new clsDocument
            {
                Comment = "سند فاکتور فروش به شماره " + sellFactor.Code + " فروش به "
                    + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName,
                ID = SFId,
                factorType = FactorType.SellFactor,
                RecordId = sellFactor.ID,
                CreatorId = gCurrentId,
                Date = dateTimeNow,
                Type = DocumentTypeId,
                IsTemp = false,
                Number = number,
                FactorCode = sellFactor.Code,
                InsertDateTime = dateTimeNow
            };
            _context.Documents.Add(document);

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
            int OrderCreditor = 1000;
            int OrderAllCreditor = 2000;
            int OrderAllDebtor = 3000;
            int OrderCarryPriceD = 4000;
            int OrderCarryPriceC = 5000;
            int OrderOffOnEverPMD = 6000;
            int OrderOffOnEverPMC = 7000;

            Guid? AccountingHeadUserId = null;
            string PayingType = sellFactor.SellFactorPayingType.Name.ToLower();
            string PricingTypeName = AllBaseInfo.FirstOrDefault(x => x.ID == CPPMId).Name;
            Guid currentAccountingHeadBuyPriceId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDTPSI").AccountingHeadId;

            decimal dSumPoorsantVisitor = 0;
            decimal dSumOffOnEverProductModel = 0;
            int OrderPoorsantVisitor = 8000;

            switch (PayingType)
            {
                ///بدهکار
                case "debtor":
                    {
                        ///
                        ///طرف بدهکار
                        ///کل اقلام موجود در فاکتور بایستی بدهکار شوند
                        //long order = 2;
                        foreach (var item in sellFactor.ProductModelSellFactors)
                        {
                            ///سند بهای تمام شده برای کل محصولات زده میشود 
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
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                            //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsBuyPrice2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                "<div><span> بهای تمام شده کالای فروش رفته محصول " + item.ProductModelStock.ProductModel.Name + "</span></div>";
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

                            dAllBuyPriceOfEverProductModel += dBuyPriceOfEverProductModel;

                            #endregion

                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                            decimal dPriceOfEverProductModel = item.SellPrice * item.Count;
                            decimal dOfEverProductModel = 0;
                            //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                            if (item.Off != 0)
                            {
                                if (item.OffType.Name == "%")
                                {
                                    //dPriceOfEverProductModel -= dPriceOfEverProductModel * (item.Off / 100);
                                    //dPriceOfEverProductModel = Math.Round(dPriceOfEverProductModel);
                                    dOfEverProductModel = dPriceOfEverProductModel * (item.Off / 100);
                                }
                                else if (item.OffType.Name.ToLower() == "currency")
                                {
                                    //dPriceOfEverProductModel -= item.Off;
                                    dOfEverProductModel = item.Off;
                                }

                                #region DocForOff
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;

                                clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    //Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                documentDetailsOffOnEverPM.Description =
                                    "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                    "<div><span> فروش " + item.ProductModelStock.ProductModel.Name + "</span></div>" +
                                    "<div><span> بابت تخفیف فروش " + item.Count + " " + item.ProductModelStock.ProductModel.Name + " به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsOffOnEverPM.DebtorAmount = dOfEverProductModel;
                                documentDetailsOffOnEverPM.CreditorAmount = 0;
                                documentDetailsOffOnEverPM.Order = OrderOffOnEverPMD++;
                                _context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnEverPM = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnEverPM);

                                dSumOffOnEverProductModel += dOfEverProductModel;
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
                                    dPriceOfPoorsantVisitor = dPriceOfEverProductModel * (item.VisitorPoorsant / 100);
                                    dPriceOfPoorsantVisitor = Math.Round(dPriceOfPoorsantVisitor);
                                }
                                else if (item.VisitorPoorsantType.Name.ToLower() == "currency")
                                {
                                    dPriceOfPoorsantVisitor = item.VisitorPoorsant;
                                }
                                dSumPoorsantVisitor += dPriceOfPoorsantVisitor;


                                //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP"))
                                //{
                                //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP");
                                //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                //    AccountingHeadUserId = currentAccountingHead.UserId;
                                //}
                                //else
                                //{
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP").AccountingHeadId;
                                //}

                                clsDocumentDetails documentDetailsPoorsantVisitor = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    //Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsPoorsantVisitor.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsPoorsantVisitor.UserInfoId = AccountingHeadUserId;
                                AccountingHeadUserId = null;
                                documentDetailsPoorsantVisitor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsPoorsantVisitor.DebtorAmount = dPriceOfPoorsantVisitor;
                                documentDetailsPoorsantVisitor.CreditorAmount = 0;
                                documentDetailsPoorsantVisitor.Order = OrderPoorsantVisitor++;
                                _context.DocumentDetailses.Add(documentDetailsPoorsantVisitor);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsPoorsantVisitor = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsPoorsantVisitor.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsPoorsantVisitor);
                            }
                            #endregion

                            //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                            //if (checkDivideCarryPriceBetweenProducts)
                            //{
                            //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                            //}

                            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP"))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                            }



                            //currentAccountingHeadId =
                            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?
                            //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;

                            clsDocumentDetails documentDetailsdebtor = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsdebtor.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsdebtor.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            //var aaa = lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).FirstOrDefault();
                            documentDetailsdebtor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> فروش " + item.ProductModelStock.ProductModel.Name + "</span></div>" +
                                "<div><span> بابت فروش " + item.Count + " " + item.ProductModelStock.ProductModel.Name + " به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsdebtor.DebtorAmount = 0;
                            documentDetailsdebtor.CreditorAmount = dPriceOfEverProductModel;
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
                            CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                            if (CurrentAH.IsDetailed)
                            {
                                clsDocumentDetailsRequiredDetailedValue documentDetailsRequiredDetailedValue = new clsDocumentDetailsRequiredDetailedValue
                                {
                                    InsertDateTime = dateTimeNow,
                                    CreatorId = gCurrentId,
                                    DocumentDetailsId = documentDetailsdebtor.ID
                                };

                                List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto> lstPMSPSIds =
                                    item.ProductModelStock.ProductModelStockPropertySubProperties == null ?
                                    new List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto>() :
                                    item.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto
                                    {
                                        PropertyId = xx.PropertySubProperty.PropertyId,
                                        PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                            xx.PropertySubProperty.Property.Name,
                                        SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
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
                                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsWeight)
                                        documentDetailsRequiredDetailedValue.Weight = dWeight.ToString();
                                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsStorehouse)
                                        documentDetailsRequiredDetailedValue.Storehouse = item.ProductModelStock.Storehouse.Name;
                                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsAccountNumber)
                                        documentDetailsRequiredDetailedValue.AccountingNumber = "";

                                    _context.DocumentDetailsRequiredDetailedValues.Add(documentDetailsRequiredDetailedValue);
                                }
                            }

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
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow
                                };
                                documentDetailsdebtor.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsdebtor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + item.ProductModelStock.ProductModel.Name + " به شماره " + sellFactor.Code + "</span></div>";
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
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP").AccountingHeadId;
                            //}

                            clsDocumentDetails documentDetailsVisitorPoorsant = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = VisitorId,
                                InsertDateTime = dateTimeNow,
                                //Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsVisitorPoorsant.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsVisitorPoorsant.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;
                            documentDetailsVisitorPoorsant.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> جمع کل پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsVisitorPoorsant.DebtorAmount = 0;
                            documentDetailsVisitorPoorsant.CreditorAmount = dSumPoorsantVisitor;
                            documentDetailsVisitorPoorsant.Order = OrderPoorsantVisitor++;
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
                        Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCTPSI").AccountingHeadId;
                        clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = dateTimeNow
                        };
                        documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                        //documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                        //AccountingHeadUserId = null;

                        documentDetailsBuyPrice.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).Single().Name + "</span></div>" +
                            "<div><span> بهای تمام شده کالاها، برای فاکتور شماره " + sellFactor.Code + "</span></div>";
                        documentDetailsBuyPrice.CreditorAmount = dAllBuyPriceOfEverProductModel;
                        documentDetailsBuyPrice.DebtorAmount = 0;
                        documentDetailsBuyPrice.Order = OrderDebtor++;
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
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                            clsDocumentDetails documentDetailsAllOffOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                //Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsAllOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsAllOffOnEverPM.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت جمع تخفیفات فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsAllOffOnEverPM.DebtorAmount = 0;
                            documentDetailsAllOffOnEverPM.CreditorAmount = dSumOffOnEverProductModel;
                            documentDetailsAllOffOnEverPM.Order = OrderOffOnEverPMC;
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
                        decimal dOffOnSellFactor = 0;
                        if (sellFactor.OffOnSellFactor != 0)
                        {
                            string offOnStoreHouseReceiptTypeName = sellFactor.OffOnSellFactorType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                            {
                                dOffOnSellFactor = dAllPriceOfProductModel * (sellFactor.OffOnSellFactor / 100);
                                dOffOnSellFactor = Math.Round(dOffOnSellFactor);
                            }
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnSellFactor = sellFactor.OffOnSellFactor;


                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;

                            //currentAccountingHeadId =
                            //        sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND") ?
                            //        sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId :
                            //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;
                            clsDocumentDetails documentDetailsOffOnSellFactor = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsOffOnSellFactor.AccountingHeadId = currentAccountingHeadId;

                            documentDetailsOffOnSellFactor.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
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
                        }
                        if (sellFactor.IsCarryPriceByOur)
                        {
                            if (sellFactor.CarryPrice != 0)
                            {
                                ///بستانکار
                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                if (CarryPriceType.ToLower() == "be calculated separately")
                                {
                                    //هزینه حمل بستانکار میشود
                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                                    //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                    clsDocumentDetails documentDetails1 = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow
                                    };
                                    documentDetails1.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails1.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetails1.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetails1.DebtorAmount = 0;
                                    documentDetails1.CreditorAmount = sellFactor.CarryPrice;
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
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                                    //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                    clsDocumentDetails documentDetails2 = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow
                                    };
                                    documentDetails2.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails2.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetails2.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetails2.DebtorAmount = sellFactor.CarryPrice;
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
                        ///
                        if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD"))
                        {
                            clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD");
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        }

                        //currentAccountingHeadId =
                        //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                        //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = dateTimeNow
                        };
                        documentDetails.AccountingHeadId = currentAccountingHeadId;
                        documentDetails.UserInfoId = AccountingHeadUserId;
                        AccountingHeadUserId = null;

                        documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                        documentDetails.CreditorAmount = 0;
                        documentDetails.DebtorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                        documentDetails.Order = OrderAllDebtor++;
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
                            ///سند بهای تمام شده برای کل محصولات زده میشود 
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
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                            //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsBuyPrice2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                "<div><span> بهای تمام شده کالای فروش رفته محصول " + item.ProductModelStock.ProductModel.Name + "</span></div>";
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

                            dAllBuyPriceOfEverProductModel += dBuyPriceOfEverProductModel;

                            #endregion


                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                            decimal dPriceOnEverProductModel = item.SellPrice * item.Count;
                            decimal dOfEverProductModel = 0;
                            //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                            if (item.OffType.Name == "%")
                            {

                                //dPriceOnEverProductModel -= dPriceOnEverProductModel * (item.Off / 100);
                                //dPriceOnEverProductModel = Math.Round(dPriceOnEverProductModel);
                                dOfEverProductModel = dPriceOnEverProductModel * (item.Off / 100);
                            }
                            else if (item.OffType.Name.ToLower() == "currency")
                            {
                                //dPriceOnEverProductModel -= item.Off;
                                dOfEverProductModel = item.Off;
                            }

                            #region DocForOff
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;

                            clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                //Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOffOnEverPM.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> فروش " + item.ProductModelStock.ProductModel.Name + "</span></div>" +
                                "<div><span> بابت تخفیف فروش " + item.Count + " " + item.ProductModelStock.ProductModel.Name + " به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsOffOnEverPM.DebtorAmount = dOfEverProductModel;
                            documentDetailsOffOnEverPM.CreditorAmount = 0;
                            documentDetailsOffOnEverPM.Order = OrderOffOnEverPMD++;
                            _context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnEverPM = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnEverPM);

                            dSumOffOnEverProductModel += dOfEverProductModel;
                            #endregion


                            #region PoorsantVisitor
                            ////پورسانت ویزیتور برایش سند جداگانه ثبت میگردد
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
                                dSumPoorsantVisitor += dPriceOfPoorsantVisitor;


                                //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP"))
                                //{
                                //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP");
                                //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                //    AccountingHeadUserId = currentAccountingHead.UserId;
                                //}
                                //else
                                //{
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP").AccountingHeadId;
                                //}

                                clsDocumentDetails documentDetailsPoorsantVisitor = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    //Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsPoorsantVisitor.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsPoorsantVisitor.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;
                                documentDetailsPoorsantVisitor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsPoorsantVisitor.DebtorAmount = dPriceOfPoorsantVisitor;
                                documentDetailsPoorsantVisitor.CreditorAmount = 0;
                                documentDetailsPoorsantVisitor.Order = OrderPoorsantVisitor++;
                                _context.DocumentDetailses.Add(documentDetailsPoorsantVisitor);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsPoorsantVisitor = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsPoorsantVisitor.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsPoorsantVisitor);
                            }
                            #endregion

                            //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                            //if (checkDivideCarryPriceBetweenProducts)
                            //{
                            //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                            //}

                            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP"))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?
                            //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                            clsDocumentDetails documentDetailsOnEverProductModel = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsOnEverProductModel.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOnEverProductModel.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            documentDetailsOnEverProductModel.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> فروش " + item.ProductModelStock.ProductModel.Name + "</span></div>" +
                                "<div><span> بابت فروش " + item.Count + " " + item.ProductModelStock.ProductModel.Name + " به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsOnEverProductModel.DebtorAmount = 0;
                            documentDetailsOnEverProductModel.CreditorAmount = dPriceOnEverProductModel;
                            documentDetailsOnEverProductModel.Order = OrderCreditor++;
                            _context.DocumentDetailses.Add(documentDetailsOnEverProductModel);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOff = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOnEverProductModel.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOff);

                            //////
                            ///تفصیلی
                            /////
                            CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                            if (CurrentAH.IsDetailed)
                            {
                                clsDocumentDetailsRequiredDetailedValue documentDetailsRequiredDetailedValue = new clsDocumentDetailsRequiredDetailedValue
                                {
                                    InsertDateTime = dateTimeNow,
                                    CreatorId = gCurrentId,
                                    DocumentDetailsId = documentDetailsOnEverProductModel.ID
                                };

                                List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto> lstPMSPSIds =
                                    item.ProductModelStock.ProductModelStockPropertySubProperties == null ?
                                    new List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto>() :
                                    item.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto
                                    {
                                        PropertyId = xx.PropertySubProperty.PropertyId,
                                        PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                            xx.PropertySubProperty.Property.Name,
                                        SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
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
                                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsWeight)
                                        documentDetailsRequiredDetailedValue.Weight = dWeight.ToString();
                                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsStorehouse)
                                        documentDetailsRequiredDetailedValue.Storehouse = item.ProductModelStock.Storehouse.Name;
                                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsAccountNumber)
                                        documentDetailsRequiredDetailedValue.AccountingNumber = "";

                                    _context.DocumentDetailsRequiredDetailedValues.Add(documentDetailsRequiredDetailedValue);
                                }
                            }


                            dAllPriceOfProductModel += dPriceOnEverProductModel;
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
                                clsDocumentDetails documentDetailsTT = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow
                                };
                                documentDetailsTT.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsTT.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + item.ProductModelStock.ProductModel.Name + " به شماره " + sellFactor.Code + "</span></div>";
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
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP").AccountingHeadId;
                            //}

                            clsDocumentDetails documentDetailsVisitorPoorsant = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = VisitorId,
                                InsertDateTime = dateTimeNow,
                                //Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsVisitorPoorsant.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsVisitorPoorsant.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;
                            documentDetailsVisitorPoorsant.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> جمع کل پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsVisitorPoorsant.DebtorAmount = 0;
                            documentDetailsVisitorPoorsant.CreditorAmount = dSumPoorsantVisitor;
                            documentDetailsVisitorPoorsant.Order = OrderPoorsantVisitor++;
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

                        #region SumOffOnEverPM
                        ///جمع کل تخفیفات بستانکار میشود
                        ///
                        if (dSumOffOnEverProductModel != 0)
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                            clsDocumentDetails documentDetailsAllOffOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                //Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsAllOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsAllOffOnEverPM.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت جمع تخفیفات فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsAllOffOnEverPM.DebtorAmount = 0;
                            documentDetailsAllOffOnEverPM.CreditorAmount = dSumOffOnEverProductModel;
                            documentDetailsAllOffOnEverPM.Order = OrderOffOnEverPMC;
                            _context.DocumentDetailses.Add(documentDetailsAllOffOnEverPM);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnSellFactor = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsAllOffOnEverPM.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnSellFactor);
                        }
                        #endregion


                        //////جمع کل بهای تمام شده بستانکار میشود
                        ///
                        Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCTPSI").AccountingHeadId;
                        clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = dateTimeNow
                        };
                        documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                        //documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                        //AccountingHeadUserId = null;

                        documentDetailsBuyPrice.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).Single().Name + "</span></div>" +
                            "<div><span> بهای تمام شده کالاها، برای فاکتور شماره " + sellFactor.Code + "</span></div>";
                        documentDetailsBuyPrice.CreditorAmount = dAllBuyPriceOfEverProductModel;
                        documentDetailsBuyPrice.DebtorAmount = 0;
                        documentDetailsBuyPrice.Order = OrderDebtor++;
                        _context.DocumentDetailses.Add(documentDetailsBuyPrice);

                        clsSellFactorDocumentDetails SellFactorDocumentDetailsBuyPrice = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetailsBuyPrice.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsBuyPrice);

                        #endregion

                        ////بدهکار
                        ////سند تخفیف بر روی فاکتور نهایی در صورت وجود
                        decimal dOffOnSellFactor = 0;
                        if (sellFactor.OffOnSellFactor != 0)
                        {
                            string offOnSellFactorTypeName = sellFactor.OffOnSellFactorType.Name;
                            if (offOnSellFactorTypeName == "%")
                            {
                                dOffOnSellFactor = dAllPriceOfProductModel * (sellFactor.OffOnSellFactor / 100);
                                dOffOnSellFactor = Math.Round(dOffOnSellFactor);
                            }
                            else if (offOnSellFactorTypeName.ToLower() == "currency")
                                dOffOnSellFactor = sellFactor.OffOnSellFactor;


                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;


                            //currentAccountingHeadId =
                            //        sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND") ?
                            //        sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId :
                            //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;

                            clsDocumentDetails documentDetailsOff = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsOff.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOff.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            documentDetailsOff.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت تخفیف روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsOff.DebtorAmount = dOffOnSellFactor;
                            documentDetailsOff.CreditorAmount = 0;
                            documentDetailsOff.Order = OrderDebtor++;

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOff = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOff.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOff);

                            _context.DocumentDetailses.Add(documentDetailsOff);
                        }
                        if (sellFactor.IsCarryPriceByOur)
                        {
                            if (sellFactor.CarryPrice != 0)
                            {
                                if (CarryPriceType.ToLower() == "be calculated separately")
                                {
                                    ///بستانکار
                                    ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                    }


                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                                    //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                    clsDocumentDetails documentDetailsCarryPrice = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        //UserInfoId = null,
                                        InsertDateTime = dateTimeNow
                                    };
                                    documentDetailsCarryPrice.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCarryPrice.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetailsCarryPrice.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetailsCarryPrice.DebtorAmount = 0;
                                    documentDetailsCarryPrice.CreditorAmount = sellFactor.CarryPrice;
                                    documentDetailsCarryPrice.Order = OrderCarryPriceC++;
                                    _context.DocumentDetailses.Add(documentDetailsCarryPrice);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetailsCarryPrice = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCarryPrice.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCarryPrice);

                                    ///بدهکار

                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                    }


                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                                    //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                    clsDocumentDetails documentDetailsCPDeptor = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow
                                    };
                                    documentDetailsCPDeptor.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCPDeptor.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetailsCPDeptor.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetailsCPDeptor.DebtorAmount = sellFactor.CarryPrice;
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

                        //////////////////////////////
                        //////////////////////////
                        /////////////////////////////////
                        //////////////////////////////
                        /////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        //long order1 = 1;

                        if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD"))
                        {
                            clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD");
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        }


                        //currentAccountingHeadId =
                        //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                        //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        clsDocumentDetails documentDetails_1 = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = dateTimeNow
                        };
                        documentDetails_1.AccountingHeadId = currentAccountingHeadId;
                        documentDetails_1.UserInfoId = AccountingHeadUserId;
                        AccountingHeadUserId = null;
                        documentDetails_1.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                        documentDetails_1.CreditorAmount = 0;
                        documentDetails_1.DebtorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                        documentDetails_1.Order = OrderAllDebtor++;
                        _context.DocumentDetailses.Add(documentDetails_1);

                        clsSellFactorDocumentDetails SellFactorDocumentDetails_1 = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetails_1.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails_1);

                        ///////
                        /////طرف بستانکار
                        ////////جمع کل فاکتور بستانکار میشود

                        if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText))
                        {
                            clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText);
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;
                        }

                        //currentAccountingHeadId =
                        //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText) ? //"CAHSFCNP") ?
                        //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strCreditorText).AccountingHeadId;

                        clsDocumentDetails documentDetails = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = dateTimeNow
                        };
                        documentDetails.AccountingHeadId = currentAccountingHeadId;
                        documentDetails.UserInfoId = AccountingHeadUserId;
                        AccountingHeadUserId = null;
                        documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                        documentDetails.CreditorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                        documentDetails.DebtorAmount = 0;
                        documentDetails.Order = OrderAllCreditor++;
                        _context.DocumentDetailses.Add(documentDetails);

                        clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetails.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);
                        ///////////////////////////////////
                        //////////
                        ///
                        /////////////////////////////////
                        ////////////////////////////////
                        /////////////////////////////
                        /// 
                        /// 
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

                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText);
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                                    //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                                    clsDocumentDetails documentDetailsCheque = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow
                                    };
                                    documentDetailsCheque.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCheque.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetailsCheque.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>" +
                                        "<div><span> چک به سریال " + cheque.SerialNumber + " به مبلغ " + cheque.Value + " تاریخ صدور " + cheque.IssuanceDate + " و تاریخ سررسید " + cheque.DueDate
                                        + " </span></div>";
                                    documentDetailsCheque.CreditorAmount = 0;
                                    documentDetailsCheque.DebtorAmount = cheque.Value - dOffOnSellFactor;
                                    documentDetailsCheque.Order = OrderAllDebtor++;
                                    _context.DocumentDetailses.Add(documentDetailsCheque);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetailsCheque = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetailsCheque.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsCheque);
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
                                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText);
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText) ?
                            //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId :
                            //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strDeptorText).AccountingHeadId;
                            clsDocumentDetails documentDetailsCash = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsCash.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsCash.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            documentDetailsCash.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsCash.CreditorAmount = 0;
                            documentDetailsCash.DebtorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                            documentDetailsCash.Order = OrderAllDebtor++;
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
                            ///سند بهای تمام شده برای کل محصولات زده میشود 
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
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetailsBuyPrice2.AccountingHeadId = currentAccountingHeadBuyPriceId;
                            //documentDetailsBuyPrice2.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;

                            documentDetailsBuyPrice2.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadBuyPriceId).Single().Name + "</span></div>" +
                                "<div><span> بهای تمام شده کالای فروش رفته محصول " + item.ProductModelStock.ProductModel.Name + "</span></div>";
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

                            dAllBuyPriceOfEverProductModel += dBuyPriceOfEverProductModel;

                            #endregion


                            //برای هر کدام از اقلام موجود در فاکتور در صورت وجود تخفیف بایستی تخفیف کسر شود
                            decimal dPriceOfEverProductModel = item.SellPrice * item.Count;
                            decimal dOfEverProductModel = 0;
                            //decimal dPriceOfEverProductModelWithoutCarryPrice = 0;
                            if (item.OffType.Name == "%")
                            {

                                //dPriceOfEverProductModel -= dPriceOfEverProductModel * (item.Off / 100);
                                //dPriceOfEverProductModel = Math.Round(dPriceOfEverProductModel);
                                dOfEverProductModel = dPriceOfEverProductModel * (item.Off / 100);
                            }
                            else if (item.OffType.Name.ToLower() == "currency")
                            {
                                //dPriceOfEverProductModel -= item.Off;
                                dOfEverProductModel = item.Off;
                            }

                            #region DocForOff
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;

                            clsDocumentDetails documentDetailsOffOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow,
                                //Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsOffOnEverPM.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;
                            documentDetailsOffOnEverPM.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> فروش " + item.ProductModelStock.ProductModel.Name + "</span></div>" +
                                "<div><span> بابت تخفیف فروش " + item.Count + " " + item.ProductModelStock.ProductModel.Name + " به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsOffOnEverPM.DebtorAmount = dOfEverProductModel;
                            documentDetailsOffOnEverPM.CreditorAmount = 0;
                            documentDetailsOffOnEverPM.Order = OrderOffOnEverPMD++;
                            _context.DocumentDetailses.Add(documentDetailsOffOnEverPM);

                            clsSellFactorDocumentDetails SellFactorDocumentDetailsOffOnEverPM = new clsSellFactorDocumentDetails
                            {
                                DocumentDetailsId = documentDetailsOffOnEverPM.ID,
                                SellFactorId = SellFactorId
                            };
                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsOffOnEverPM);

                            dSumOffOnEverProductModel += dOfEverProductModel;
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
                                dSumPoorsantVisitor += dPriceOfPoorsantVisitor;


                                //if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP"))
                                //{
                                //    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP");
                                //    currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                //    AccountingHeadUserId = currentAccountingHead.UserId;
                                //}
                                //else
                                //{
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFDVP").AccountingHeadId;
                                //}

                                clsDocumentDetails documentDetailsPoorsantVisitor = new clsDocumentDetails
                                {
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow,
                                    //Review = lngDDReview,
                                    //DocumentReviewNumber = Document.review

                                };
                                documentDetailsPoorsantVisitor.AccountingHeadId = currentAccountingHeadId;
                                //documentDetailsPoorsantVisitor.UserInfoId = AccountingHeadUserId;
                                //AccountingHeadUserId = null;
                                documentDetailsPoorsantVisitor.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                                documentDetailsPoorsantVisitor.DebtorAmount = dPriceOfPoorsantVisitor;
                                documentDetailsPoorsantVisitor.CreditorAmount = 0;
                                documentDetailsPoorsantVisitor.Order = OrderPoorsantVisitor++;
                                _context.DocumentDetailses.Add(documentDetailsPoorsantVisitor);

                                clsSellFactorDocumentDetails SellFactorDocumentDetailsPoorsantVisitor = new clsSellFactorDocumentDetails
                                {
                                    DocumentDetailsId = documentDetailsPoorsantVisitor.ID,
                                    SellFactorId = SellFactorId
                                };
                                _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsPoorsantVisitor);
                            }
                            #endregion

                            //dPriceOfEverProductModelWithoutCarryPrice = dPriceOfEverProductModel;
                            //if (checkDivideCarryPriceBetweenProducts)
                            //{
                            //    dPriceOfEverProductModel += item.Count * dCarryPriceOffOnePM;
                            //}

                            if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP"))
                            {
                                clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP");
                                currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                AccountingHeadUserId = currentAccountingHead.UserId;
                            }
                            else
                            {
                                currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP").AccountingHeadId;
                            }


                            //currentAccountingHeadId =
                            //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP") ?//"CAHSFCPMixedT".ToUpper()) ?
                            //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP".ToUpper()).AccountingHeadId :
                            //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCNP".ToUpper()).AccountingHeadId;
                            clsDocumentDetails documentDetails = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = null,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetails.AccountingHeadId = currentAccountingHeadId;
                            documentDetails.UserInfoId = AccountingHeadUserId;
                            AccountingHeadUserId = null;

                            documentDetails.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> فروش " + item.ProductModelStock.ProductModel.Name + "</span></div>" +
                                "<div><span> بابت فروش " + item.Count + " " + item.ProductModelStock.ProductModel.Name + " از "
                                + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + " به شماره " + sellFactor.Code + "</span></div>";
                            documentDetails.DebtorAmount = 0;
                            documentDetails.CreditorAmount = dPriceOfEverProductModel;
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
                            CurrentAH = lstAccountingHead.FirstOrDefault(x => x.ID == currentAccountingHeadId);
                            if (CurrentAH.IsDetailed)
                            {
                                clsDocumentDetailsRequiredDetailedValue documentDetailsRequiredDetailedValue = new clsDocumentDetailsRequiredDetailedValue
                                {
                                    InsertDateTime = dateTimeNow,
                                    CreatorId = gCurrentId,
                                    DocumentDetailsId = documentDetails.ID
                                };

                                List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto> lstPMSPSIds =
                                    item.ProductModelStock.ProductModelStockPropertySubProperties == null ?
                                    new List<GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto>() :
                                    item.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new GetAllProductModelPropertySubPropertyIdsForSellFactorAutoDto
                                    {
                                        PropertyId = xx.PropertySubProperty.PropertyId,
                                        PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                            xx.PropertySubProperty.Property.Name,
                                        SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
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
                                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsWeight)
                                        documentDetailsRequiredDetailedValue.Weight = dWeight.ToString();
                                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsStorehouse)
                                        documentDetailsRequiredDetailedValue.Storehouse = item.ProductModelStock.Storehouse.Name;
                                    if (CurrentAH.AccountingHeadRequiredDetaileds.IsAccountNumber)
                                        documentDetailsRequiredDetailedValue.AccountingNumber = "";

                                    _context.DocumentDetailsRequiredDetailedValues.Add(documentDetailsRequiredDetailedValue);
                                }
                            }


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
                                    DocumentId = document.ID,
                                    CreatorId = gCurrentId,
                                    UserInfoId = null,
                                    InsertDateTime = dateTimeNow
                                };
                                documentDetailsTT.AccountingHeadId = currentAccountingHeadId;
                                documentDetailsTT.Description =
                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                "<div><span> فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                "<div><span> بابت مالیات و ارزش افزوده محصول " + item.ProductModelStock.ProductModel.Name + " به شماره " + sellFactor.Code + "</span></div>";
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
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCVP").AccountingHeadId;
                            //}

                            clsDocumentDetails documentDetailsVisitorPoorsant = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = VisitorId,
                                InsertDateTime = dateTimeNow,
                                //Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsVisitorPoorsant.AccountingHeadId = currentAccountingHeadId;
                            //documentDetailsVisitorPoorsant.UserInfoId = AccountingHeadUserId;
                            //AccountingHeadUserId = null;
                            documentDetailsVisitorPoorsant.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> جمع کل پورسانت ویزیتور روی فاکتور فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsVisitorPoorsant.DebtorAmount = 0;
                            documentDetailsVisitorPoorsant.CreditorAmount = dSumPoorsantVisitor;
                            documentDetailsVisitorPoorsant.Order = OrderPoorsantVisitor++;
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
                        Guid currentAccountingHeadIdBuyPriceDebtor = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCTPSI").AccountingHeadId;
                        clsDocumentDetails documentDetailsBuyPrice = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = dateTimeNow
                        };
                        documentDetailsBuyPrice.AccountingHeadId = currentAccountingHeadIdBuyPriceDebtor;
                        //documentDetailsBuyPrice.UserInfoId = AccountingHeadUserId;
                        //AccountingHeadUserId = null;

                        documentDetailsBuyPrice.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadIdBuyPriceDebtor).Single().Name + "</span></div>" +
                            "<div><span> بهای تمام شده کالاها، برای فاکتور شماره " + sellFactor.Code + "</span></div>";
                        documentDetailsBuyPrice.CreditorAmount = dAllBuyPriceOfEverProductModel;
                        documentDetailsBuyPrice.DebtorAmount = 0;
                        documentDetailsBuyPrice.Order = OrderDebtor++;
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
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFONC").AccountingHeadId;
                            clsDocumentDetails documentDetailsAllOffOnEverPM = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow,
                                //Review = lngDDReview,
                                //DocumentReviewNumber = Document.review

                            };
                            documentDetailsAllOffOnEverPM.AccountingHeadId = currentAccountingHeadId;
                            documentDetailsAllOffOnEverPM.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت جمع تخفیفات فروش به شماره " + sellFactor.Code + "</span></div>";
                            documentDetailsAllOffOnEverPM.DebtorAmount = 0;
                            documentDetailsAllOffOnEverPM.CreditorAmount = dSumOffOnEverProductModel;
                            documentDetailsAllOffOnEverPM.Order = OrderOffOnEverPMC;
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
                        decimal dOffOnSellFactor = 0;
                        if (sellFactor.OffOnSellFactor != 0)
                        {
                            string offOnStoreHouseReceiptTypeName = sellFactor.OffOnSellFactorType.Name;
                            if (offOnStoreHouseReceiptTypeName == "%")
                            {
                                dOffOnSellFactor = dAllPriceOfProductModel * (sellFactor.OffOnSellFactor / 100);
                                dOffOnSellFactor = Math.Round(dOffOnSellFactor);
                            }
                            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
                                dOffOnSellFactor = sellFactor.OffOnSellFactor;


                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND").AccountingHeadId;

                            //currentAccountingHeadId =
                            //        sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND".ToUpper()) ?
                            //        sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND".ToUpper()).AccountingHeadId :
                            //        lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFOND".ToUpper()).AccountingHeadId;
                            clsDocumentDetails documentDetails = new clsDocumentDetails
                            {
                                DocumentId = document.ID,
                                CreatorId = gCurrentId,
                                UserInfoId = sellFactor.UserBuyerId,
                                InsertDateTime = dateTimeNow
                            };
                            documentDetails.AccountingHeadId = currentAccountingHeadId;

                            documentDetails.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت تخفیف روی حواله فروش به شماره " + sellFactor.Code + "</span></div>";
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
                        }
                        if (sellFactor.IsCarryPriceByOur)
                        {
                            if (sellFactor.CarryPrice != 0)
                            {
                                ///بستانکار
                                ///در صورتی که سند حسابداری هزینه حمل، بصورت جداگانه ثبت گردد
                                if (CarryPriceType.ToLower() == "be calculated separately")
                                {
                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                    }


                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC") ?
                                    //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPC").AccountingHeadId;
                                    clsDocumentDetails documentDetails = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow
                                    };
                                    documentDetails.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetails.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetails.DebtorAmount = 0;
                                    documentDetails.CreditorAmount = sellFactor.CarryPrice;
                                    documentDetails.Order = OrderCarryPriceC++;
                                    _context.DocumentDetailses.Add(documentDetails);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);

                                    ///بدهکار
                                    ///
                                    if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD"))
                                    {
                                        clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD");
                                        currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                                        AccountingHeadUserId = currentAccountingHead.UserId;
                                    }
                                    else
                                    {
                                        currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                    }

                                    //currentAccountingHeadId =
                                    //    sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD") ?
                                    //    sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId :
                                    //    lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPD").AccountingHeadId;
                                    clsDocumentDetails documentDetailsCPDeptor = new clsDocumentDetails
                                    {
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow
                                    };
                                    documentDetailsCPDeptor.AccountingHeadId = currentAccountingHeadId;
                                    documentDetailsCPDeptor.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetailsCPDeptor.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span> هزینه حمل فروش به " + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> بابت هزینه حمل به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetailsCPDeptor.DebtorAmount = sellFactor.CarryPrice;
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
                        /////////////////////////////////////
                        ///////////////////////////////////////
                        /////////////////////////////////////
                        /////////////////////////////////////
                        ///طرف بدهکار
                        //////جمع کل فاکتور بدهکار میشود
                        //long order1 = 1;

                        if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD"))
                        {
                            clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD");
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        }


                        //currentAccountingHeadId =
                        //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD") ?
                        //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFD").AccountingHeadId;
                        clsDocumentDetails documentDetailsAll = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = dateTimeNow
                        };
                        documentDetailsAll.AccountingHeadId = currentAccountingHeadId;
                        documentDetailsAll.UserInfoId = AccountingHeadUserId;
                        AccountingHeadUserId = null;
                        documentDetailsAll.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                        documentDetailsAll.CreditorAmount = 0;
                        documentDetailsAll.DebtorAmount = dAllPriceOfProductModel - dOffOnSellFactor;
                        documentDetailsAll.Order = OrderAllDebtor++;
                        _context.DocumentDetailses.Add(documentDetailsAll);

                        clsSellFactorDocumentDetails SellFactorDocumentDetailsAll = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetailsAll.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetailsAll);
                        ////////////////////////////////
                        //////////////////////////////////
                        ////////////////////////////////
                        ///////////////////////////////////
                        /////////////////////////////////////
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
                                    clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == strQuestionAbb);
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
                                    //    DocumentId = document.ID,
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
                                    //documentDetailsD.Order = OrderAllDebtor++;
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
                                        DocumentId = document.ID,
                                        CreatorId = gCurrentId,
                                        UserInfoId = null,
                                        InsertDateTime = dateTimeNow
                                    };
                                    documentDetails.AccountingHeadId = currentAccountingHeadId;
                                    documentDetails.UserInfoId = AccountingHeadUserId;
                                    AccountingHeadUserId = null;

                                    documentDetails.Description =
                                        "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                        "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                        "<div><span> مبلغ " + PayingTypeMixed.ValuePrice + "</span></div>" +
                                        "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                                    documentDetails.CreditorAmount = 0;
                                    documentDetails.DebtorAmount = PayingTypeMixed.ValuePrice;
                                    documentDetails.Order = OrderDebtor++;
                                    _context.DocumentDetailses.Add(documentDetails);

                                    clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                    {
                                        DocumentDetailsId = documentDetails.ID,
                                        SellFactorId = SellFactorId
                                    };
                                    _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);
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
                                                DocumentId = document.ID,
                                                CreatorId = gCurrentId,
                                                UserInfoId = null,
                                                InsertDateTime = dateTimeNow
                                            };
                                            documentDetails.AccountingHeadId = currentAccountingHeadId;
                                            documentDetails.UserInfoId = AccountingHeadUserId;
                                            AccountingHeadUserId = null;

                                            documentDetails.Description =
                                                "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                                                "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                                                "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>" +
                                                "<div><span> چک به سریال " + PayingTypeMixedChequePapers.SerialNumber + " به مبلغ " + PayingTypeMixedChequePapers.Value + " تاریخ صدور " + PayingTypeMixedChequePapers.IssuanceDate + " و تاریخ سررسید " + PayingTypeMixedChequePapers.DueDate
                                                + " </span></div>";
                                            documentDetails.CreditorAmount = 0;
                                            documentDetails.DebtorAmount = PayingTypeMixedChequePapers.Value;
                                            documentDetails.Order = OrderAllDebtor++;
                                            _context.DocumentDetailses.Add(documentDetails);

                                            clsSellFactorDocumentDetails SellFactorDocumentDetails = new clsSellFactorDocumentDetails
                                            {
                                                DocumentDetailsId = documentDetails.ID,
                                                SellFactorId = SellFactorId
                                            };
                                            _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails);
                                        }
                                    }

                                }
                            }
                        }

                        ///////////////////////////
                        ////////////////////////////
                        ////////////////////////////
                        ////////////////////////////////
                        ///////
                        /////طرف بستانکار
                        ////////جمع کل فاکتور بستانکار میشود
                        if (sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()))
                        {
                            clsAccountingHeadSellFactor currentAccountingHead = sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper());
                            currentAccountingHeadId = currentAccountingHead.AccountingHeadId;
                            AccountingHeadUserId = currentAccountingHead.UserId;
                        }
                        else
                        {
                            currentAccountingHeadId = lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()).AccountingHeadId;
                        }


                        //currentAccountingHeadId =
                        //sellFactor.AccountingHeadSellFactors.Any(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()) ?//"CAHSFCNP") ?
                        //sellFactor.AccountingHeadSellFactors.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()).AccountingHeadId :
                        //lstAccountingHeadDefaultForRecieptses.Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "CAHSFCPMixedT".ToUpper()).AccountingHeadId;
                        clsDocumentDetails documentDetails2 = new clsDocumentDetails
                        {
                            DocumentId = document.ID,
                            CreatorId = gCurrentId,
                            //UserInfoId = sellFactor.UserBuyerId,
                            InsertDateTime = dateTimeNow
                        };
                        documentDetails2.AccountingHeadId = currentAccountingHeadId;
                        documentDetails2.UserInfoId = AccountingHeadUserId;
                        AccountingHeadUserId = null;
                        documentDetails2.Description =
                            "<div><span>" + lstAccountingHead.Where(x => x.ID == currentAccountingHeadId).Single().Name + "</span></div>" +
                            "<div><span>" + sellFactor.UserBuyer.FirstName + " " + sellFactor.UserBuyer.LastName + "</span></div>" +
                            "<div><span> بابت فروش به شماره " + sellFactor.Code + "</span></div>";
                        documentDetails2.CreditorAmount = dAllPriceOfProductModel - dOffOnSellFactor - dPriceDeptor;
                        documentDetails2.DebtorAmount = 0;
                        documentDetails2.Order = OrderAllDebtor++;
                        _context.DocumentDetailses.Add(documentDetails2);

                        clsSellFactorDocumentDetails SellFactorDocumentDetails3 = new clsSellFactorDocumentDetails
                        {
                            DocumentDetailsId = documentDetails2.ID,
                            SellFactorId = SellFactorId
                        };
                        _context.SellFactorDocumentDetailses.Add(SellFactorDocumentDetails3);
                        ///////////////////////
                        /////////////////////////
                        //////////////////////////
                        ///////////////////////////
                        ///////////////////////////
                        break;
                    }
                default:
                    break;
            }
        };
    }
}