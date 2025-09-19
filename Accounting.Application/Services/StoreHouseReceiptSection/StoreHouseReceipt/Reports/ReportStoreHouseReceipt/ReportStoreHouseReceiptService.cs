using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouse;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Reports.ReportStoreHouseReceipt;

public class ReportStoreHouseReceiptService : IReportStoreHouseReceiptService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public ReportStoreHouseReceiptService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    private List<ReportAccountingHeadForStoreHouseReceiptDto> GetlstAccountingHeadForStoreHouseReceipt(Guid StoreHouseReceiptId, List<string> lstQuestionSetting)
    {
        List<clsAccountingHeadStoreHouseReceipt> AccountingHeadForStoreHouseReceipt =
            _context.AccountingHeadStoreHouseReceipts.Include(x => x.AccountingHead).Where(x => x.StoreHouseReceiptId == StoreHouseReceiptId).ToList();
        List<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForReciept =
            _context.AccountingHeadDefaultForRecieptses.Include(x => x.AccountingHead).ThenInclude(x => x.AccountingHeadTranslates)
            .Include(x => x.QuestionSetting).ThenInclude(x => x.QuestionSettingTranslates).OrderBy(x => x.QuestionSetting.Order)
                        .Where(x => x.IsActive == true && x.QuestionSetting.Question.Contains("StorehouseReciept")
                            && lstQuestionSetting.Contains(x.QuestionSetting.Abbreviation.ToUpper())).ToList();
        List<ReportAccountingHeadForStoreHouseReceiptDto> lst = new List<ReportAccountingHeadForStoreHouseReceiptDto>();
        foreach (var item in AccountingHeadDefaultForReciept)
        {
            bool blnCheck = true;
            ReportAccountingHeadForStoreHouseReceiptDto Ah = new ReportAccountingHeadForStoreHouseReceiptDto
            {
                AccountingHeadName = item.AccountingHead.AccountingHeadTranslates.FirstOrDefault() != null ?
                                     item.AccountingHead.AccountingHeadTranslates.FirstOrDefault().Name :
                                     item.AccountingHead.Name,
                QuestionSettingName = item.QuestionSetting.QuestionSettingTranslates.FirstOrDefault() != null ?
                                      item.QuestionSetting.QuestionSettingTranslates.FirstOrDefault().Name :
                                      item.QuestionSetting.Question,
                Abbreviation = item.QuestionSetting.Abbreviation
            };
            foreach (var item1 in AccountingHeadForStoreHouseReceipt)
            {
                if (item.QuestionSettingId == item1.QuestionSettingId)
                {
                    Ah.AccountingHeadName = item1.AccountingHead.AccountingHeadTranslates != null ?
                                            item1.AccountingHead.AccountingHeadTranslates.FirstOrDefault().Name : item1.AccountingHead.Name;
                    blnCheck = false;
                    break;
                }
            }
            if (blnCheck)
            {
                Ah.AccountingHeadName = item.AccountingHead.AccountingHeadTranslates.FirstOrDefault() != null ?
                                     item.AccountingHead.AccountingHeadTranslates.FirstOrDefault().Name : item.AccountingHead.Name;
            }
            lst.Add(Ah);
        }
        return lst;
    }

    private ReportFinalPriceAndTaxAndTollValue GetFinalPrice(ReportForGetAllPriceDto Request)
    {
        decimal? AllPrice = 0;
        decimal? BasePrice = Request.AllCountRelateUnitBase * Request.BuyPrice;
        AllPrice = BasePrice;
        ReportFinalPriceAndTaxAndTollValue finalPriceAndTaxAndTollValue = new ReportFinalPriceAndTaxAndTollValue();
        if (Request.Off != 0)
        {
            if (Request.OffTypeName == "%")
            {
                AllPrice -= (BasePrice * Request.Off) / 100;
            }
            else if (Request.OffTypeName.ToLower() == "currency")
            {
                AllPrice -= Request.Off;
            }
        }
        if (Request.HasTaxAndToll == true)
        {
            if (Request.TaxAndTollValueTypeName != null)
            {
                if (Request.TaxAndTollValueTypeName == "%")
                    AllPrice += AllPrice * ((Request.TaxValue + Request.TollValue) / 100);
                else if (Request.TaxAndTollValueTypeName.ToLower() == "currency")
                    AllPrice += Request.TaxValue + Request.TollValue;
            }

            decimal dTax = Request.TaxValue == null ? 0 : Request.TaxValue.Value;
            decimal dToll = Request.TollValue == null ? 0 : Request.TollValue.Value;
            finalPriceAndTaxAndTollValue.TaxAndTollTitle = (dTax + dToll).ToString("0");
            finalPriceAndTaxAndTollValue.TaxAndTollTypeName = Request.TaxAndTollValueTypeName;
        }
        AllPrice += Request.CarryPrice == null ? 0 : Request.CarryPrice;
        finalPriceAndTaxAndTollValue.FinalPrice = AllPrice;
        return finalPriceAndTaxAndTollValue;
    }


    private List<ReportAccountingHeadForStoreHouseReceiptDto> GetlstAccountingHeadForStorehousePayingTypeMixeds(Guid StoreHouseReceiptPayingTypeMixedId, List<string> lstQuestionSetting)
    {
        List<clsAccountingHeadStoreHouseReceiptPayingTypeMixed> AccountingHeadForStoreHouseReceiptPayingTypeMixed =
            _context.AccountingHeadStoreHouseReceiptPayingTypeMixeds
                .Where(x => x.StoreHouseReceiptPayingTypeMixedId == StoreHouseReceiptPayingTypeMixedId).ToList();
        List<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForReciept =
            _context.AccountingHeadDefaultForRecieptses.Include(x => x.AccountingHead).ThenInclude(x => x.AccountingHeadTranslates)
                .Include(x => x.QuestionSetting).ThenInclude(x => x.QuestionSettingTranslates).OrderBy(x => x.QuestionSetting.Order)
                .Where(x => x.IsActive == true && x.QuestionSetting.Question.Contains("StorehouseReciept")
                            && lstQuestionSetting.Contains(x.QuestionSetting.Abbreviation.ToUpper())).ToList();
        List<ReportAccountingHeadForStoreHouseReceiptDto> lst = new List<ReportAccountingHeadForStoreHouseReceiptDto>();
        foreach (var item in AccountingHeadDefaultForReciept)
        {
            bool blnCheck = true;
            ReportAccountingHeadForStoreHouseReceiptDto Ah = new ReportAccountingHeadForStoreHouseReceiptDto
            {
                AccountingHeadName = item.AccountingHead.AccountingHeadTranslates.FirstOrDefault() != null ?
                                     item.AccountingHead.AccountingHeadTranslates.FirstOrDefault().Name :
                                     item.AccountingHead.Name,
                QuestionSettingName = item.QuestionSetting.QuestionSettingTranslates.FirstOrDefault() != null ?
                                      item.QuestionSetting.QuestionSettingTranslates.FirstOrDefault().Name :
                                      item.QuestionSetting.Question,
                Abbreviation = item.QuestionSetting.Abbreviation
            };
            foreach (var item1 in AccountingHeadForStoreHouseReceiptPayingTypeMixed)
            {
                if (item.QuestionSettingId == item1.QuestionSettingId)
                {
                    Ah.AccountingHeadName = item1.AccountingHead.AccountingHeadTranslates != null ?
                        item1.AccountingHead.AccountingHeadTranslates.FirstOrDefault().Name : item1.AccountingHead.Name;

                    blnCheck = false;
                    break;
                }
            }
            if (blnCheck)
            {
                Ah.AccountingHeadName = item.AccountingHead.AccountingHeadTranslates.FirstOrDefault() != null ?
                     item.AccountingHead.AccountingHeadTranslates.FirstOrDefault().Name : item.AccountingHead.Name;
            }
            lst.Add(Ah);
        }
        return lst;
    }

    private List<string> GetStorehouse(Guid? StorehouseId, List<string> lst)
    {
        clsStorehouse Storehouse = _context.Storehouses.Where(x => x.ID == StorehouseId).FirstOrDefault();
        if (Storehouse.ParentId != null)
        {
            lst.Add(Storehouse.Name);
            return GetStorehouse(Storehouse.ParentId, lst);
        }
        else
        {
            lst.Add(Storehouse.Name);
            return lst;
        }
    }


    private string GetStorehouseName(Guid? StorehouseId)
    {
        List<string> lst = GetStorehouse(StorehouseId, new List<string>());
        string str = "";
        for (int i = lst.Count - 1; i >= 0; i--)
        {
            if (i != 0)
                str += lst[i] + " - ";
            else
                str += lst[i];
        }
        return str;
    }

    private string GetPropertySubPropertyNames(List<ReportGetAllProductModelPropertySubPropertyIdsForSFDto> lstPSIds)
    {
        List<ReportGetAllProductModelPropertySubPropertyForSFDto> lstPMPS =
            new List<ReportGetAllProductModelPropertySubPropertyForSFDto>();
        foreach (var item in lstPSIds)
        {
            ReportGetAllProductModelPropertySubPropertyForSFDto PS
                = new ReportGetAllProductModelPropertySubPropertyForSFDto();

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

        string PSString = "";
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
            PSString = P.PropertyName + " : " + SubPropertys;
        }
        return PSString;
    }

    public ResultDto<ReportStoreHouseReceiptDto> GetStoreHouseReceipt(RequestReportStoreHouseReceiptDto Request)
    {
        var LanguageId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        var QuestionSetting = _context.QuestionSettings
                .Where(x => x.Abbreviation.ToUpper() == "CCCS")
                .Select(QS => new
                {
                    CurrencyTypeId = QS.Settings.FirstOrDefault().AnswerInBaseInfoId,
                    CurrencyTypeName = QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.FirstOrDefault() != null ?
                            QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.FirstOrDefault().Name :
                            QS.Settings.FirstOrDefault().Answer.Name,
                }).AsQueryable().FirstOrDefault();

        var qryStoreHouseReceipt = _context.StoreHouseReceipts
                    .Where(x => x.ID == Request.StoreHouseReceiptId)
            .Select(p => new ReportStoreHouseReceiptDto()
            {
                Code = p.Code,
                StoreHouseReceiptDate = p.StoreHouseReceiptDate.ToShortDateString(),
                SupplierFactorCode = p.SupplierFactorCode,
                ReceiptDate = p.ReceiptDate.ToShortDateString(),
                StoreHouseReceiptTypeName = p.StoreHouseReceiptType.BaseInfoTranslates.FirstOrDefault() != null ?
                                            p.StoreHouseReceiptType.BaseInfoTranslates.FirstOrDefault().Name :
                                            p.StoreHouseReceiptType.Name,
                SellerName = p.UserInfo.FirstName + " " + p.UserInfo.LastName,
                DocumentNumber = p.DocumentNumber,
                NumOfDoc = p.NumOfDoc,
                OffOnStoreHouseReceipt = p.OffOnStoreHouseReceipt,
                OffOnStoreHouseReceiptTypeName = p.OffOnStoreHouseReceiptType.Name,
                CarryPrice = p.CarryPrice,
                StoreHouseReceiptPayingTypeName = p.StoreHouseReceiptPayingType.BaseInfoTranslates.FirstOrDefault() != null ?
                                                  p.StoreHouseReceiptPayingType.BaseInfoTranslates.FirstOrDefault().Name :
                                                  p.StoreHouseReceiptPayingType.Name,
                StoreHouseReceiptPayingTypeBase = p.StoreHouseReceiptPayingType.Name,
                OtherCurrencyTypeName = p.StoreHouseReceiptOtherCurrencies.FirstOrDefault() == null ? QuestionSetting.CurrencyTypeName :
                      p.StoreHouseReceiptOtherCurrencies.FirstOrDefault().CurrencyType.BaseInfoTranslates.FirstOrDefault() != null ?
                      p.StoreHouseReceiptOtherCurrencies.FirstOrDefault().CurrencyType.BaseInfoTranslates.FirstOrDefault().Name :
                      p.StoreHouseReceiptOtherCurrencies.FirstOrDefault().CurrencyType.Name,
                OtherCurrencyTypeId = p.StoreHouseReceiptOtherCurrencies.FirstOrDefault() == null ? QuestionSetting.CurrencyTypeId :
                    p.StoreHouseReceiptOtherCurrencies.FirstOrDefault().CurrencyTypeId,
                Description = p.Description,
                Count = p.CountOfProductModel,
                IsCarryPriceByOur = p.IsCarryPriceByOur == true ? "بله" : "خیر",
                //PayingTypeName = p.StoreHouseReceiptPayingType.Name,
                lstPM = p.ProductModelStoreHouseReceipts.Select(PM => new ReportProductModelStoreHouseReceiptDto
                {
                    CategoryName = PM.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                               PM.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                               PM.ProductModel.Product.Category.Name,
                    ProductName = PM.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   PM.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                   PM.ProductModel.Product.Name,
                    ProductModelName = PM.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   PM.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                   PM.ProductModel.Name,
                    ProductionDate = PM.ProductionDate != null ? PM.ProductionDate.Value.ToShortDateString() : "",
                    ExpireDate = PM.ExpireDate != null ? PM.ExpireDate.Value.ToShortDateString() : "",
                    EnterDate = PM.EnterDate.ToShortDateString(),
                    BuyPrice = PM.BuyPrice,
                    CarryPrice = p.CarryPrice,
                    Off = PM.Off,
                    OffTypeName = PM.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   PM.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                   PM.OffType.Name,
                    HasTaxAndToll = PM.HasTaxAndToll,
                    TaxValue = PM.TaxValue == null ? 0 : PM.TaxValue,
                    TollValue = PM.TollValue == null ? 0 : PM.TollValue,
                    TaxAndTollValueTypeName = PM.TaxAndTollType == null ? "" : PM.TaxAndTollType.Name,
                    AllPrice = PM.BuyPrice * PM.AllCount,
                    //StorehouseName = GetStorehouseName(PM.StorehouseId),
                    Count = PM.AllCount,
                    lstProductModelStoreHouseReceiptValuesForGetAllPMSHR
                    = PM.ProductModelStoreHouseReceiptValueses.Select(PMV => new ReportProductModelStoreHouseReceiptValuesForGetAllPMSHRDto
                    {
                        Count = PMV.Count,
                        ProductUnitName = PMV.ProductUnit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   PMV.ProductUnit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                   PMV.ProductUnit.Name,
                    }).ToList(),
                    lstPropertySubPropertyIds
                    = PM.ProductModelStoreHouseReceiptPropertySubProperties.Select(xx => new ReportGetAllProductModelPropertySubPropertyIdsForSFDto
                    {
                        PropertyId = xx.PropertySubProperty.PropertyId,
                        PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            xx.PropertySubProperty.Property.Name,
                        SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                            xx.PropertySubProperty.SubProperty.Name,
                        InsertDateTime = xx.PropertySubProperty.InsertDateTime
                    }).OrderBy(x => x.InsertDateTime).ToList(),
                }).ToList(),
                lstPayingTypeMix = p.StoreHouseReceiptPayingTypeMixeds.Select(PT => new ReportPayingTypeMixedDto
                {
                    StoreHouseReceiptPayingTypeMixedId = PT.ID,
                    PayingTypeName = PT.PayingType.BaseInfoTranslates.FirstOrDefault() != null ?
                                     PT.PayingType.BaseInfoTranslates.FirstOrDefault().Name :
                                     PT.PayingType.Name,
                    PayingTypeBase = PT.PayingType.Name,
                    NumOfDoc = PT.NumOfDoc,
                    ValuePrice = PT.ValuePrice,
                    lstPayingTypeMixChequePaper = PT.StoreHouseReceiptPayingTypeMixedChequePapers != null ?
                    PT.StoreHouseReceiptPayingTypeMixedChequePapers.Select(SHRPTMCP => new ReportInsertPayingTypeMixedChequePaperForGetSHRDto
                    {
                        //StoreHouseReceiptPayingTypeMixedId = SHRPTMCP.StorehouseReceiptPayingTypeMixedId,
                        //PayingTypeName = SHRPTMCP.StoreHouseReceiptPayingTypeMixed.PayingType.BaseInfoTranslates.FirstOrDefault() != null ?
                        //                SHRPTMCP.StoreHouseReceiptPayingTypeMixed.PayingType.BaseInfoTranslates.FirstOrDefault().Name :
                        //                SHRPTMCP.StoreHouseReceiptPayingTypeMixed.PayingType.Name,
                        ChequePaperId = SHRPTMCP.ChequePaperId,
                        SerialNumber = SHRPTMCP.ChequePaper.SerialNumber,
                        ShenaseSayadi = SHRPTMCP.ChequePaper.ShenaseSayadi,
                        AccountNum = SHRPTMCP.ChequePaper.ChequeBook.BankAccount.AccountNum,
                        BankName = SHRPTMCP.ChequePaper.ChequeBook.BankAccount.BranchBank.Bank.BankName,
                        DueDate = SHRPTMCP.DueDate.ToShortDateString(),
                        IsChequeOfDay = SHRPTMCP.IsChequeOfDay == true ? "بله" : "خیر",
                        IssuanceDate = SHRPTMCP.IssuanceDate.ToShortDateString(),
                        Value = SHRPTMCP.Value
                    }).ToList() : null
                }).ToList(),
                lstStorehouseReceiptChequePaper = p.StorehouseReceiptChequePapers != null ?
                p.StorehouseReceiptChequePapers.Select(item => new ReportChequePaperForGetStorehouseReceiptWithIdDto
                {
                    ChequePaperId = item.ChequePaperId,
                    SerialNumber = item.ChequePaper.SerialNumber,
                    ShenaseSayadi = item.ChequePaper.ShenaseSayadi,
                    AccountNum = item.ChequePaper.ChequeBook.BankAccount.AccountNum,
                    BankName = item.ChequePaper.ChequeBook.BankAccount.BranchBank.Bank.BankName,
                    DueDate = item.DueDate.ToShortDateString(),
                    IssuanceDate = item.IssuanceDate.ToShortDateString(),
                    IsChequeOfDay = item.IsChequeOfDay == true ? "بله" : "خیر",
                    Value = item.Value
                }).ToList() : null
            }).AsQueryable();
        if (qryStoreHouseReceipt.Count() != 0)
        {
            string strMessage1 = "The record found";
            ReportStoreHouseReceiptDto ResultStoreHouseReceipt = qryStoreHouseReceipt.FirstOrDefault();

            List<string> lstQuestionSetting = new List<string>();
            string PayingTypeName = ResultStoreHouseReceipt.StoreHouseReceiptPayingTypeBase.ToLower();

            if (ResultStoreHouseReceipt.CarryPrice != 0)
            {
                lstQuestionSetting.Add("CAHSHCPC");
                lstQuestionSetting.Add("CAHSHCPD");
            }
            switch (PayingTypeName)
            {
                case "creditor":
                    {
                        lstQuestionSetting.Add("CAHSRD");
                        lstQuestionSetting.Add("CAHSRCNP");
                        break;
                    }
                case "cash":
                    {
                        lstQuestionSetting.Add("CAHSRD");
                        lstQuestionSetting.Add("CAHSRCNP");
                        lstQuestionSetting.Add("CAHSRDPCASHT");
                        lstQuestionSetting.Add("CAHSRCPCASHT");
                        break;
                    }
                case "cheque":
                    {
                        lstQuestionSetting.Add("CAHSRD");
                        lstQuestionSetting.Add("CAHSRCNP");
                        lstQuestionSetting.Add("CAHSRDPCHEQUET");
                        lstQuestionSetting.Add("CAHSRCPCHEQUET");
                        break;
                    }
                case "pos":
                    {
                        lstQuestionSetting.Add("CAHSRD");
                        lstQuestionSetting.Add("CAHSRCNP");
                        lstQuestionSetting.Add("CAHSRDPPOST");
                        lstQuestionSetting.Add("CAHSRCPPOST");
                        break;
                    }
                case "carttocart":
                    {
                        lstQuestionSetting.Add("CAHSRD");
                        lstQuestionSetting.Add("CAHSRCNP");
                        lstQuestionSetting.Add("CAHSRDPSENDCT");
                        lstQuestionSetting.Add("CASRCPSENDCT");
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            //if (PayingTypeName == "creditor" || PayingTypeName == "cash" || PayingTypeName == "cheque" || PayingTypeName == "pos" || PayingTypeName == "carttocart")
            //{
            ResultStoreHouseReceipt.lstAccountingHeadForStoreHouseReceipt = GetlstAccountingHeadForStoreHouseReceipt(Request.StoreHouseReceiptId, lstQuestionSetting);
            //}


            decimal? AllFinalPrice = 0;
            decimal? AllFinalPriceWithOff = 0;
            long AllCount = 0;
            foreach (var item in ResultStoreHouseReceipt.lstPM)
            {
                ReportFinalPriceAndTaxAndTollValue finalPriceAndTaxAndTollValue = GetFinalPrice(new ReportForGetAllPriceDto
                {
                    BuyPrice = item.BuyPrice,
                    CarryPrice = item.CarryPrice,
                    HasTaxAndToll = item.HasTaxAndToll,
                    Off = item.Off,
                    OffTypeName = item.OffTypeName,
                    AllCountRelateUnitBase = item.Count,
                    TaxValue = item.TaxValue,
                    TollValue = item.TollValue,
                    TaxAndTollValueTypeName = item.TaxAndTollValueTypeName
                });


                if (item.OffTypeName.ToLower() == "currency")
                    item.OffTypeNameShow = item.Off != null ? item.Off.Value.ToString("n0") + " " + ResultStoreHouseReceipt.OtherCurrencyTypeName : "0";
                else
                    item.OffTypeNameShow = item.Off != null ? item.Off.Value.ToString("n0") + " " + item.OffTypeName : "0";
                item.ProductModelNameShow = item.ProductName + " - " + item.ProductModelName;
                item.AllPriceTitle = item.AllPrice == null ? "0" : item.AllPrice.Value.ToString("0");
                item.TaxAndTollTitle = item.HasTaxAndToll == true ? finalPriceAndTaxAndTollValue.TaxAndTollTitle + " " + finalPriceAndTaxAndTollValue.TaxAndTollTypeName : "ندارد";
                item.FinalPrice = finalPriceAndTaxAndTollValue.FinalPrice;

                AllFinalPrice += finalPriceAndTaxAndTollValue.FinalPrice;
                AllCount += item.Count;

                item.lstPropertySubPropertyNames += item.lstPropertySubPropertyIds.Count != 0
                    ? GetPropertySubPropertyNames(item.lstPropertySubPropertyIds) : "";
            }
            AllFinalPriceWithOff = AllFinalPrice;

            ResultStoreHouseReceipt.FinalPriceWithOutOff = AllFinalPrice;
            ResultStoreHouseReceipt.Count = AllCount;

            decimal offOnStoreHouseReceipt = ResultStoreHouseReceipt == null ? 0 : ResultStoreHouseReceipt.OffOnStoreHouseReceipt;
            string offOnStoreHouseReceiptTypeName = ResultStoreHouseReceipt.OffOnStoreHouseReceiptTypeName;
            if (offOnStoreHouseReceiptTypeName == "%")
            {
                AllFinalPriceWithOff -= (AllFinalPrice * offOnStoreHouseReceipt) / 100;
            }
            else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
            {
                AllFinalPriceWithOff -= offOnStoreHouseReceipt;
            }
            ResultStoreHouseReceipt.FinalPrice = AllFinalPriceWithOff;

            if (ResultStoreHouseReceipt.OffOnStoreHouseReceiptTypeName.ToLower() == "currency")
                ResultStoreHouseReceipt.OffOnStoreHouseReceiptTypeNameShow = ResultStoreHouseReceipt.OffOnStoreHouseReceipt.ToString("n0") + " " + ResultStoreHouseReceipt.OtherCurrencyTypeName;
            else
                ResultStoreHouseReceipt.OffOnStoreHouseReceiptTypeNameShow = ResultStoreHouseReceipt.OffOnStoreHouseReceipt.ToString("n0") + " " + ResultStoreHouseReceipt.OffOnStoreHouseReceiptTypeName;

            if (PayingTypeName == "mixed")
            {
                List<ReportAccountingHeadForStoreHouseReceiptForPayingTypeMixDto>? lstAHPTM = new List<ReportAccountingHeadForStoreHouseReceiptForPayingTypeMixDto>();
                List<ReportInsertPayingTypeMixedChequePaperForGetSHRDto> lstChP = new List<ReportInsertPayingTypeMixedChequePaperForGetSHRDto>();
                foreach (var item in ResultStoreHouseReceipt.lstPayingTypeMix)
                {
                    List<string> lstQuestionSetting1 = new List<string>();
                    switch (item.PayingTypeBase.ToLower())
                    {
                        case "creditor":
                            {
                                lstQuestionSetting1.Add("CAHSRD");
                                lstQuestionSetting1.Add("CAHSRCNP");
                                break;
                            }
                        case "cash":
                            {
                                lstQuestionSetting1.Add("CAHSRD");
                                lstQuestionSetting1.Add("CAHSRCNP");
                                lstQuestionSetting1.Add("CAHSRDPCASHT");
                                lstQuestionSetting1.Add("CAHSRCPCASHT");
                                break;
                            }
                        case "cheque":
                            {
                                lstQuestionSetting1.Add("CAHSRD");
                                lstQuestionSetting1.Add("CAHSRCNP");
                                lstQuestionSetting1.Add("CAHSRDPCHEQUET");
                                lstQuestionSetting1.Add("CAHSRCPCHEQUET");
                                break;
                            }
                        case "pos":
                            {
                                lstQuestionSetting1.Add("CAHSRD");
                                lstQuestionSetting1.Add("CAHSRCNP");
                                lstQuestionSetting1.Add("CAHSRDPPOST");
                                lstQuestionSetting1.Add("CAHSRCPPOST");
                                break;
                            }
                        case "carttocart":
                            {
                                lstQuestionSetting1.Add("CAHSRD");
                                lstQuestionSetting1.Add("CAHSRCNP");
                                lstQuestionSetting1.Add("CAHSRDPSENDCT");
                                lstQuestionSetting1.Add("CASRCPSENDCT");
                                break;
                            }
                        default:
                            {
                                break;
                            }
                    }

                    item.lstAHSHRPM = GetlstAccountingHeadForStorehousePayingTypeMixeds(item.StoreHouseReceiptPayingTypeMixedId, lstQuestionSetting1);
                    foreach (var AH in item.lstAHSHRPM)
                    {
                        lstAHPTM.Add(new ReportAccountingHeadForStoreHouseReceiptForPayingTypeMixDto()
                        {
                            QuestionSettingName = AH.QuestionSettingName,
                            Abbreviation = AH.Abbreviation,
                            AccountingHeadName = AH.AccountingHeadName,
                            StoreHouseReceiptPayingTypeMixedId = item.StoreHouseReceiptPayingTypeMixedId,
                            PayingTypeName = item.PayingTypeName,
                            ValuePrice = item.ValuePrice,
                            NumOfDoc = item.NumOfDoc
                        });
                    }

                    foreach (var ChP in item.lstPayingTypeMixChequePaper)
                    {
                        lstChP.Add(new ReportInsertPayingTypeMixedChequePaperForGetSHRDto
                        {
                            ChequePaperId = ChP.ChequePaperId,
                            DueDate = ChP.DueDate,
                            AccountNum = ChP.AccountNum,
                            BankName = ChP.BankName,
                            IsChequeOfDay = ChP.IsChequeOfDay,
                            IssuanceDate = ChP.IssuanceDate,
                            PayingTypeName = item.PayingTypeName,
                            StoreHouseReceiptPayingTypeMixedId = item.StoreHouseReceiptPayingTypeMixedId,
                            SerialNumber = ChP.SerialNumber,
                            ShenaseSayadi = ChP.ShenaseSayadi,
                            Value = ChP.Value
                        });
                    }
                    ResultStoreHouseReceipt.lstAccountingHeadForPayingTypeMix = lstAHPTM;
                    ResultStoreHouseReceipt.lstChequePaperForPayingTypeMixed = lstChP;
                }
                ResultStoreHouseReceipt.lstStorehouseReceiptChequePaper = null;
            }
            return new ResultDto<ReportStoreHouseReceiptDto>()
            {
                Data = ResultStoreHouseReceipt,
                IsSuccess = true,
                Message = strMessage1,
            };
        }
        else
        {
            string strMessage = "The record was not found";
            return new ResultDto<ReportStoreHouseReceiptDto>()
            {
                Data = new ReportStoreHouseReceiptDto(),
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}