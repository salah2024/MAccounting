using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Reports.ReportSellFactor;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Reports.ReportSellFactor;

public class ReportSellFactorService : IReportSellFactorService
{
    private readonly IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public ReportSellFactorService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    private string GetActiveCurrency(Guid SellFactorId)
    {
        clsSellFactorOtherCurrency SellFactorOtherCurrency = _context.SellFactorOtherCurrencies.Include(x => x.CurrencyType).ThenInclude(x => x.BaseInfoTranslates)
            .Where(x => x.SellFactorId == SellFactorId).FirstOrDefault();
        if (SellFactorOtherCurrency != null)
        {
            return SellFactorOtherCurrency.CurrencyType.BaseInfoTranslates.FirstOrDefault() != null ?
                   SellFactorOtherCurrency.CurrencyType.BaseInfoTranslates.FirstOrDefault().Name :
                   SellFactorOtherCurrency.CurrencyType.Name;
        }
        else
        {
            var QuestionSetting = _context.QuestionSettings
                .Where(x => x.Abbreviation.ToUpper() == "CCCS")
                .Select(QS => new QuestionSettingCurrentCurrencyDto
                {
                    CurrencyType = QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.FirstOrDefault() != null ?
                                   QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.FirstOrDefault().Name :
                                   QS.Settings.FirstOrDefault().Answer.Name,
                }).FirstOrDefault();
            return QuestionSetting.CurrencyType;
        }
    }

    //private long GetAllCount(Guid SellFactorId)
    //{
    //    var AllPMSF = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == SellFactorId).ToList();
    //    long lngAllCount = 0;
    //    foreach (var item in AllPMSF)
    //    {
    //        lngAllCount += item.Count;
    //    }
    //    return lngAllCount;
    //}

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

        string lstPMPSString = "";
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
            ReportGetAllProductModelPropertySubPropertyStringForSFDto PSString =
                new ReportGetAllProductModelPropertySubPropertyStringForSFDto();
            //PSString.PropertyName = P.PropertyName;
            //PSString.SubPropertyNames = SubPropertys;
            lstPMPSString += P.PropertyName + " : " + SubPropertys + " , ";
        }
        return lstPMPSString;
    }

    private decimal? GetFinalPrice(ReportForGetAllPriceInsertedInSellFactorDto Request)
    {
        decimal? AllPrice = 0;
        var QuestionSetting = _context.QuestionSettings.Where(x => x.Abbreviation.ToLower() == "etax" ||
                                                                   x.Abbreviation.ToLower() == "etoll").Select(QS => new QuestionSettingDto
                                                                   {
                                                                       Question = QS.Question,
                                                                       Value = QS.Settings.FirstOrDefault().AnswerValue
                                                                   }).ToList();

        string AnswerTypeName = _context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer)
            .SingleOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
        decimal? BasePrice = Request.Count * Request.SellPrice;
        AllPrice = BasePrice;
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
            decimal? QSValues = 0;
            foreach (var QS in QuestionSetting)
            {
                QSValues += QS.Value;
            }
            if (AnswerTypeName == "%")
                AllPrice += AllPrice * (QSValues / 100);
            else if (AnswerTypeName.ToLower() == "currency")
                AllPrice += QSValues;
        }
        return AllPrice;
    }

    private List<ReportAccountingHeadForGetSellFactorDto> GetlstAccountingHeadForSellFactor(Guid SellFactorId, List<string> lstQuestionSetting)
    {
        List<clsAccountingHeadSellFactor> AccountingHeadForSellFactor =
            _context.AccountingHeadSellFactors.Include(x => x.AccountingHead).Where(x => x.SellFactorId == SellFactorId).ToList();
        List<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForReciept =
            _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).ThenInclude(x => x.QuestionSettingTranslates).Include(x => x.AccountingHead).ThenInclude(x => x.AccountingHeadTranslates)
            .Where(x => x.IsActive == true && x.QuestionSetting.Question.Contains("SellFactor") && lstQuestionSetting.Contains(x.QuestionSetting.Abbreviation.ToUpper())).ToList();
        List<ReportAccountingHeadForGetSellFactorDto> lst = new List<ReportAccountingHeadForGetSellFactorDto>();
        foreach (var item in AccountingHeadDefaultForReciept)
        {
            //bool blnCheck = true;
            ReportAccountingHeadForGetSellFactorDto Ah = new ReportAccountingHeadForGetSellFactorDto
            {
                AccountingHeadName = item.AccountingHead.AccountingHeadTranslates.FirstOrDefault() != null ?
                                     item.AccountingHead.AccountingHeadTranslates.FirstOrDefault().Name :
                                     item.AccountingHead.Name,
                QuestionSettingName = item.QuestionSetting.QuestionSettingTranslates.FirstOrDefault() != null ?
                                      item.QuestionSetting.QuestionSettingTranslates.FirstOrDefault().Name :
                                      item.QuestionSetting.Question,
                Abbreviation = item.QuestionSetting.Abbreviation,
            };

            foreach (var item1 in AccountingHeadForSellFactor)
            {
                if (item.QuestionSettingId == item1.QuestionSettingId)
                {
                    Ah.AccountingHeadName = item1.AccountingHead.AccountingHeadTranslates.FirstOrDefault() != null ?
                                            item1.AccountingHead.AccountingHeadTranslates.FirstOrDefault().Name : item1.AccountingHead.Name;
                    //blnCheck = false;
                    break;
                }
            }
            //if (blnCheck)
            //{
            //    Ah.AccountingHeadId = item.AccountingHeadId;
            //}
            lst.Add(Ah);
        }
        return lst;
    }

    private List<ReportAccountingHeadForGetSellFactorDto> GetlstAccountingHeadForSellFactorPayingTypeMixeds(Guid SellFactorPayingTypeMixedId, List<string> lstQuestionSetting)
    {
        List<clsAccountingHeadSellFactorPayingTypeMixed> AccountingHeadForSellFactorPayingTypeMixed =
            _context.AccountingHeadSellFactorPayingTypeMixeds.Include(x => x.AccountingHead)
                .Where(x => x.SellFactorPayingTypeMixedId == SellFactorPayingTypeMixedId).ToList();
        List<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForReciept =
            _context.AccountingHeadDefaultForRecieptses.Include(x => x.QuestionSetting).Include(x => x.QuestionSetting).ThenInclude(x => x.QuestionSettingTranslates)
                                .Include(x => x.AccountingHead).ThenInclude(x => x.AccountingHeadTranslates).Where(x => x.IsActive == true
                                                                            && x.QuestionSetting.Question.Contains("SellFactor")
                                                                            && lstQuestionSetting.Contains(x.QuestionSetting.Abbreviation.ToUpper())).ToList();
        List<ReportAccountingHeadForGetSellFactorDto> lst = new List<ReportAccountingHeadForGetSellFactorDto>();
        foreach (var item in AccountingHeadDefaultForReciept)
        {
            bool blnCheck = true;
            ReportAccountingHeadForGetSellFactorDto Ah = new ReportAccountingHeadForGetSellFactorDto
            {
                AccountingHeadName = item.AccountingHead.AccountingHeadTranslates.FirstOrDefault() != null ?
                                     item.AccountingHead.AccountingHeadTranslates.FirstOrDefault().Name :
                                     item.AccountingHead.Name,
                QuestionSettingName = item.QuestionSetting.QuestionSettingTranslates.FirstOrDefault() != null ?
                                      item.QuestionSetting.QuestionSettingTranslates.FirstOrDefault().Name :
                                      item.QuestionSetting.Question,
                Abbreviation = item.QuestionSetting.Abbreviation,
            };
            foreach (var item1 in AccountingHeadForSellFactorPayingTypeMixed)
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

    public ResultDto<ResultReportGetAllSellFactorDto> GetAllSellFactor(ReportGetAllSellFactorDto Request)
    {
        var LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken();
        var qrySellFactor = _context.SellFactors.Where(x => x.ID == Request.SellFactorId)
                            .OrderByDescending(x => x.InsertDateTime)
            .Select(p => new ResultReportGetAllSellFactorDto()
            {
                FinalPrice = p.AllPrice,
                Count = p.AllCount,
                Code = p.Code,
                SellFactorId = p.ID,
                RecieptDate = p.RecieptDate.ToShortDateString(),
                UserBuyerName = p.UserBuyer == null ? null : p.UserBuyer.FirstName + " " + p.UserBuyer.LastName,
                VisitorName = p.Visitor == null ? "" : p.Visitor.FirstName + " " + p.Visitor.LastName,
                SellFactorName = p.SellFactorType.BaseInfoTranslates.FirstOrDefault() != null ?
                                 p.SellFactorType.BaseInfoTranslates.FirstOrDefault().Name :
                                 p.SellFactorType.Name,
                DocumentNumber = p.DocumentNumber,
                CarryPrice = p.CarryPrice,
                IsCarryPriceByOur = p.IsCarryPriceByOur == true ? "بله" : "خیر",
                Description = p.Description,
                SellFactorPayingTypeBase = p.SellFactorPayingType.Name,
                SellFactorPayingType = p.SellFactorPayingType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                       p.SellFactorPayingType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.SellFactorPayingType.Name,
                OffOnSellFactor = p.OffOnSellFactor,
                OffOnSellFactorTypeName = p.OffOnSellFactorType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                              p.OffOnSellFactorType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : p.OffOnSellFactorType.Name,
                lstPMInSF = p.ProductModelSellFactors.Select(item => new ReportProductModelInSellFactorDto
                {
                    Count = item.Count,
                    ProductName = item.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                      item.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                     item.ProductModelStock.ProductModel.Product.Name,
                    ProductModelName = item.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                      item.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                                     item.ProductModelStock.ProductModel.Name,
                    CategoryName = item.ProductModelStock.ProductModel.Product.Category.Name,
                    ProductDate = item.ProductModelStock.ProductDate != null ? item.ProductModelStock.ProductDate.Value.ToShortDateString() : "",
                    ExpireDate = item.ProductModelStock.ExpireDate != null ? item.ProductModelStock.ExpireDate.Value.ToShortDateString() : "",
                    StorehouseName = item.ProductModelStock.Storehouse.Name,
                    SellPrice = item.ProductModelStock.MainSellPrice,
                    Off = item.Off,
                    OffType = item.OffType.Name,
                    VisitorPoorsant = item.VisitorPoorsant,
                    VisitorPoorsantType = item.VisitorPoorsantType.Name,
                    //.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    //                          item.VisitorPoorsantType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name : item.VisitorPoorsantType.Name,
                    HasTaxAndToll = item.HasTaxAndToll,
                    HasTaxAndTollShow = item.HasTaxAndToll == true ? "دارد" : "ندارد",
                    lstPropertySubPropertyIds =
                    item.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new ReportGetAllProductModelPropertySubPropertyIdsForSFDto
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
                lstSellFactorChequePaper = p.SellFactorChequePapers == null ? null : p.SellFactorChequePapers.Select(x => new ReportChequePaperForGetSellFactorWithIdDto
                {
                    AccountNum = x.AccountNum,
                    BackNumber = x.BackNumber,
                    BankId = x.BankId,
                    BranchName = x.BranchName,
                    Description = x.Description,
                    DueDate = x.DueDate.ToShortDateString(),
                    IssuanceDate = x.IssuanceDate.ToShortDateString(),
                    OwnerCheque = x.OwnerCheque,
                    SerialNumber = x.SerialNumber,
                    UserId = x.UserId,
                    Value = x.Value,
                    BankName = x.Bank.BankName,
                    UserName = x.UserInfo.FirstName + " " + x.UserInfo.LastName,
                }).ToList(),
                LstPayingTypeMixed = p.SellFactorPayingTypeMixeds == null ? null : p.SellFactorPayingTypeMixeds
                .Select(x => new ReportPayingTypeMixedForGetSellFactorDto
                {
                    ValuePrice = x.ValuePrice,
                    PayingTypeId = x.PayingTypeId,
                    PayingTypeNameBase = x.PayingType.Name,
                    PayingTypeName = x.PayingType.BaseInfoTranslates.FirstOrDefault() != null ? x.PayingType.BaseInfoTranslates.FirstOrDefault().Name : x.PayingType.Name,
                    NumOfDoc = x.NumOfDoc,
                    SellFactorPayingTypeMixedId = x.ID,
                    lstPayingTypeMixChequePaper = x.SellFactorPayingTypeMixedChequePapers == null ? null :
                    x.SellFactorPayingTypeMixedChequePapers.Select(xx => new ReportPTMChequePaperForGetSellFactorDto
                    {
                        //SellFactorPayingTypeMixedId = xx.SellFactorPayingTypeMixedId,
                        //PayingTypeName = xx.SellFactorPayingTypeMixed.PayingType.Name,
                        AccountNum = xx.AccountNum,
                        BackNumber = xx.BackNumber,
                        BankName = xx.Bank.BankName,
                        BranchName = xx.BranchName,
                        Description = xx.Description,
                        DueDate = xx.DueDate.ToShortDateString(),
                        IssuanceDate = xx.IssuanceDate.ToShortDateString(),
                        OwnerCheque = xx.OwnerCheque,
                        SerialNumber = xx.SerialNumber,
                        UserName = xx.UserInfo.FirstName + " " + xx.UserInfo.LastName,
                        Value = xx.Value,
                    }).ToList(),
                }).ToList(),
                State = "",
                DocNum = ""
            }).AsQueryable();

        ResultReportGetAllSellFactorDto sellFactor = qrySellFactor.FirstOrDefault();

        List<string> lstQuestionSetting = new List<string>();
        string PayingTypeName = sellFactor.SellFactorPayingTypeBase.ToLower();
        if (sellFactor.CarryPrice != 0)
        {
            lstQuestionSetting.Add("CAHSFCPC");
            lstQuestionSetting.Add("CAHSFCPD");
        }
        switch (PayingTypeName)
        {
            case "debtor":
                {
                    lstQuestionSetting.Add("CAHSFD");
                    lstQuestionSetting.Add("CAHSFCNP");
                    break;
                }
            case "cash":
                {
                    lstQuestionSetting.Add("CAHSFD");
                    lstQuestionSetting.Add("CAHSFCNP");
                    lstQuestionSetting.Add("CAHSFDPCASHT");
                    lstQuestionSetting.Add("CAHSFCPCASHT");
                    break;
                }
            case "cheque":
                {
                    lstQuestionSetting.Add("CAHSFD");
                    lstQuestionSetting.Add("CAHSFCNP");
                    lstQuestionSetting.Add("CAHSFDPCHEQUET");
                    lstQuestionSetting.Add("CAHSFCPCHEQUET");
                    break;
                }
            case "pos":
                {
                    lstQuestionSetting.Add("CAHSFD");
                    lstQuestionSetting.Add("CAHSFCNP");
                    lstQuestionSetting.Add("CAHSFDPPOST");
                    lstQuestionSetting.Add("CAHSFCPPOST");
                    break;
                }
            case "carttocart":
                {
                    lstQuestionSetting.Add("CAHSFD");
                    lstQuestionSetting.Add("CAHSFCNP");
                    lstQuestionSetting.Add("CAHSFDPSENDCT");
                    lstQuestionSetting.Add("CASFCPSENDCT");
                    break;
                }
            default:
                {
                    break;
                }
        }

        //if (PayingTypeName == "debtor" || PayingTypeName == "cash" || PayingTypeName == "cheque" || PayingTypeName == "pos" || PayingTypeName == "carttocart")
        //{
        sellFactor.lstAccountingHeadForSellFactor = GetlstAccountingHeadForSellFactor(Request.SellFactorId, lstQuestionSetting);
        //}




        //GetFinalPriceForSellFactor finalPrice = SellFactorOperations.GetFinalPrice(_context, sellFactor.SellFactorId, sellFactor.OffOnSellFactor, sellFactor.OffOnSellFactorTypeName);

        //sellFactor.FinalPrice = finalPrice.FinalPriceWithOff;
        //sellFactor.FinalPriceWithOutOff = finalPrice.FinalPriceWithoutOff;
        //sellFactor.Count = GetAllCount(sellFactor.SellFactorId);
        sellFactor.ActiveCurrency = GetActiveCurrency(sellFactor.SellFactorId);
        sellFactor.OffOnSellFactorTypeNameShow = sellFactor.OffOnSellFactor != null ? sellFactor.OffOnSellFactor.Value.ToString("n0") + sellFactor.OffOnSellFactorTypeName : "0";
        foreach (var item in sellFactor.lstPMInSF)
        {
            item.ProductModelNameShow = item.ProductName + " " + item.ProductModelName;
            item.lstPropertySubPropertyNames += item.lstPropertySubPropertyIds.Count != 0
                ? GetPropertySubPropertyNames(item.lstPropertySubPropertyIds) : "";
            item.OffTypeName = item.Off.ToString("n0") + (item.OffType == "%" ? item.OffType : sellFactor.ActiveCurrency);
            item.VisitorPoorsantTypeName = item.VisitorPoorsant.ToString("n0") + (item.VisitorPoorsantType == "%" ? item.VisitorPoorsantType : sellFactor.ActiveCurrency);
            item.FinalPrice = GetFinalPrice(new ReportForGetAllPriceInsertedInSellFactorDto
            {
                SellPrice = item.SellPrice,
                HasTaxAndToll = item.HasTaxAndToll,
                Off = item.Off,
                OffTypeName = item.OffTypeName,
                Count = item.Count,
            });
            //allCount += item.Count;
            //AllFinalPriceWithoutOff += item.FinalPrice;
        }
        //sellFactor.lstAccountingHeadForSellFactor = GetlstAccountingHeadForSellFactor(Request.SellFactorId);

        if (PayingTypeName == "mixed")
        {
            List<ReportAccountingHeadForSellFactorForPayingTypeMixDto>? lstAHPTM = new List<ReportAccountingHeadForSellFactorForPayingTypeMixDto>();
            List<ReportPTMChequePaperForGetSellFactorDto> lstChP = new List<ReportPTMChequePaperForGetSellFactorDto>();
            foreach (var item in sellFactor.LstPayingTypeMixed)
            {
                List<string> lstQuestionSetting1 = new List<string>();
                switch (item.PayingTypeNameBase.ToLower())
                {
                    case "debtor":
                        {
                            lstQuestionSetting1.Add("CAHSFD");
                            lstQuestionSetting1.Add("CAHSFCNP");
                            break;
                        }
                    case "cash":
                        {
                            lstQuestionSetting1.Add("CAHSFD");
                            lstQuestionSetting1.Add("CAHSFCNP");
                            lstQuestionSetting1.Add("CAHSFDPCASHT");
                            lstQuestionSetting1.Add("CAHSFCPCASHT");
                            break;
                        }
                    case "cheque":
                        {
                            lstQuestionSetting1.Add("CAHSFD");
                            lstQuestionSetting1.Add("CAHSFCNP");
                            lstQuestionSetting1.Add("CAHSFDPCHEQUET");
                            lstQuestionSetting1.Add("CAHSFCPCHEQUET");
                            break;
                        }
                    case "pos":
                        {
                            lstQuestionSetting1.Add("CAHSFD");
                            lstQuestionSetting1.Add("CAHSFCNP");
                            lstQuestionSetting1.Add("CAHSFDPPOST");
                            lstQuestionSetting1.Add("CAHSFCPPOST");
                            break;
                        }
                    case "carttocart":
                        {
                            lstQuestionSetting1.Add("CAHSFD");
                            lstQuestionSetting1.Add("CAHSFCNP");
                            lstQuestionSetting1.Add("CAHSFDPSENDCT");
                            lstQuestionSetting1.Add("CASFCPSENDCT");
                            break;
                        }
                    default:
                        {
                            break;
                        }
                }

                item.lstAHSFPM = GetlstAccountingHeadForSellFactorPayingTypeMixeds(item.SellFactorPayingTypeMixedId, lstQuestionSetting1);
                foreach (var AH in item.lstAHSFPM)
                {
                    lstAHPTM.Add(new ReportAccountingHeadForSellFactorForPayingTypeMixDto()
                    {
                        QuestionSettingName = AH.QuestionSettingName,
                        Abbreviation = AH.Abbreviation,
                        AccountingHeadName = AH.AccountingHeadName,
                        SellFactorPayingTypeMixedId = item.SellFactorPayingTypeMixedId,
                        PayingTypeName = item.PayingTypeName,
                        ValuePrice = item.ValuePrice,
                        NumOfDoc = item.NumOfDoc
                    });
                }
                foreach (var ChP in item.lstPayingTypeMixChequePaper)
                {
                    lstChP.Add(new ReportPTMChequePaperForGetSellFactorDto
                    {
                        AccountNum = ChP.AccountNum,
                        BackNumber = ChP.BackNumber,
                        BankName = ChP.BankName,
                        BranchName = ChP.BranchName,
                        Description = ChP.Description,
                        DueDate = ChP.DueDate,
                        IssuanceDate = ChP.IssuanceDate,
                        OwnerCheque = ChP.OwnerCheque,
                        PayingTypeName = item.PayingTypeName,
                        SellFactorPayingTypeMixedId = item.SellFactorPayingTypeMixedId,
                        SerialNumber = ChP.SerialNumber,
                        UserName = ChP.UserName,
                        Value = ChP.Value
                    });
                }
            }
            sellFactor.LstAccountingHeadForPayingTypeMixed = lstAHPTM;
            sellFactor.LstChequePaperForPayingTypeMixed = lstChP;
        }

        string strMessage = "The list was returned correctly";
        return new ResultDto<ResultReportGetAllSellFactorDto>()
        {
            Data = sellFactor,
            IsSuccess = true,
            Message = strMessage,
        };
    }
}

public class ReportGetAllProductModelPropertySubPropertyStringForSFDto
{
    public string PropertyName { get; set; }
    public string SubPropertyNames { get; set; }
}

public class ReportGetAllProductModelPropertySubPropertyForSFDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public List<string> lstSubPropertyName { get; set; }
}

public class ReportGetAllProductModelPropertySubPropertyIdsForSFDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public string SubPropertyName { get; set; }
    public DateTime InsertDateTime { get; set; }
}
public class ReportProductModelInSellFactorDto
{
    public string ProductModelName { get; set; }
    public string ProductName { get; set; }
    public string ProductModelNameShow { get; set; }
    public string CategoryName { get; set; }
    public List<ReportGetAllProductModelPropertySubPropertyIdsForSFDto> lstPropertySubPropertyIds { get; set; }
    public string lstPropertySubPropertyNames { get; set; }
    public decimal Off { get; set; }
    public string OffType { get; set; }
    public string OffTypeName { get; set; }
    public long Count { get; set; }
    public string ProductDate { get; set; }
    public string ExpireDate { get; set; }
    public decimal SellPrice { get; set; }
    public string StorehouseName { get; set; }
    public string VisitorPoorsantType { get; set; }
    public decimal VisitorPoorsant { get; set; }
    public string VisitorPoorsantTypeName { get; set; }
    public bool HasTaxAndToll { get; set; }
    public string HasTaxAndTollShow { get; set; }
    public decimal? FinalPrice { get; set; }
}

public class ResultReportGetAllSellFactorDto
{
    public string Code { get; set; }
    public Guid SellFactorId { get; set; }
    public string RecieptDate { get; set; }
    public string? UserBuyerName { get; set; }
    public string VisitorName { get; set; }
    public string SellFactorName { get; set; }
    public string SellFactorPayingTypeBase { get; set; }
    public string SellFactorPayingType { get; set; }
    public string? Description { get; set; }
    public long? DocumentNumber { get; set; }
    public decimal? FinalPrice { get; set; }
    public decimal? FinalPriceWithOutOff { get; set; }
    public decimal? OffOnSellFactor { get; set; }
    public string OffOnSellFactorTypeName { get; set; }
    public string OffOnSellFactorTypeNameShow { get; set; }
    public long Count { get; set; }
    public decimal CarryPrice { get; set; }
    public string IsCarryPriceByOur { get; set; }
    public List<ReportProductModelInSellFactorDto> lstPMInSF { get; set; }
    public List<ReportAccountingHeadForGetSellFactorDto>? lstAccountingHeadForSellFactor { get; set; }
    public List<ReportAccountingHeadForSellFactorForPayingTypeMixDto>? LstAccountingHeadForPayingTypeMixed { get; set; }
    public List<ReportPTMChequePaperForGetSellFactorDto>? LstChequePaperForPayingTypeMixed { get; set; }
    public List<ReportChequePaperForGetSellFactorWithIdDto>? lstSellFactorChequePaper { get; set; }
    public List<ReportPayingTypeMixedForGetSellFactorDto>? LstPayingTypeMixed { get; set; }
    public string ActiveCurrency { get; set; }
    public string State { get; set; }
    public string DocNum { get; set; }
}

public class ReportPayingTypeMixedForGetSellFactorDto
{
    public Guid PayingTypeId { get; set; }
    public Guid SellFactorPayingTypeMixedId { get; set; }
    public string PayingTypeNameBase { get; set; }
    public string PayingTypeName { get; set; }
    public decimal ValuePrice { get; set; }
    /// <summary>
    /// شماره پیگیری رسید
    /// </summary>
    public string? NumOfDoc { get; set; }
    public List<ReportAccountingHeadForGetSellFactorDto> lstAHSFPM { get; set; }
    public List<ReportPTMChequePaperForGetSellFactorDto>? lstPayingTypeMixChequePaper { get; set; }
}

public class ReportPayingTypeMixForSellFactorDto
{
    public Guid SellFactorPayingTypeMixedId { get; set; }
    public string AccountingHeadName { get; set; }
    public string QuestionSettingName { get; set; }
    public string Abbreviation { get; set; }
    public string PayingTypeName { get; set; }
}

public class ReportAHSFPTMForGetSellFactorWithIdDto
{
    public Guid AccountingHeadId { get; set; }
    public Guid QuestionSettingId { get; set; }
    public string Abbreviation { get; set; }
}

public class ReportPTMChequePaperForGetSellFactorDto
{
    public Guid SellFactorPayingTypeMixedId { get; set; }
    public string PayingTypeName { get; set; }
    public string BackNumber { get; set; }
    public decimal Value { get; set; }
    public string SerialNumber { get; set; }
    public string UserName { get; set; }
    public string OwnerCheque { get; set; }
    public string BankName { get; set; }
    public string BranchName { get; set; }
    public string AccountNum { get; set; }
    public string IssuanceDate { get; set; }
    public string DueDate { get; set; }
    public string Description { get; set; }
}

public class ReportChequePaperForGetSellFactorWithIdDto
{
    public string BackNumber { get; set; }
    public decimal Value { get; set; }
    public string SerialNumber { get; set; }
    public Guid UserId { get; set; }
    public string OwnerCheque { get; set; }
    public Guid BankId { get; set; }
    public string BranchName { get; set; }
    public string AccountNum { get; set; }
    public string IssuanceDate { get; set; }
    public string DueDate { get; set; }
    public string Description { get; set; }
    public string BankName { get; set; }
    public string UserName { get; set; }
}
public class ReportGetAllSellFactorDto
{
    public Guid SellFactorId { get; set; }
}

public class ReportAccountingHeadForGetSellFactorDto
{
    public string AccountingHeadName { get; set; }
    public string QuestionSettingName { get; set; }
    public string Abbreviation { get; set; }
}
