using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.SellFactorSection.Common;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers.GetAllCustomerService;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Queries.GetAllProductModelInsertedInSellFactor;

public class GetAllProductModelInsertedInSellFactorService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
    : IGetAllProductModelInsertedInSellFactorService
{

    private readonly IDataBaseContext _context = context;
    private readonly Guid languageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();
    private bool? blnAnswerBoolTCFAD = context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;


    private List<GetAllPMInsertedInSFPSStringForSFDto> GetPropertySubPropertyNames(List<GetAllPMInsertedInSFPSIdsForSFDto> lstPSIds)
    {
        List<GetAllPMInsertedInSFPSForSFDto> lstPMPS =
            new List<GetAllPMInsertedInSFPSForSFDto>();
        foreach (var item in lstPSIds)
        {
            GetAllPMInsertedInSFPSForSFDto? PS
                = new GetAllPMInsertedInSFPSForSFDto();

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

        List<GetAllPMInsertedInSFPSStringForSFDto> lstPMPSString =
            new List<GetAllPMInsertedInSFPSStringForSFDto>();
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
            GetAllPMInsertedInSFPSStringForSFDto PSString =
                new GetAllPMInsertedInSFPSStringForSFDto();
            PSString.PropertyName = P.PropertyName;
            PSString.SubPropertyNames = SubPropertys;
            lstPMPSString.Add(PSString);
        }
        return lstPMPSString;
    }

    public ResultDto<ResultGetAllPMInsertedInSFDto>
        GetAllProductModelInsertedInSellFactor(RequestGetAllProductModelInsertedInSellFactorDto Request)
    {
        ///ارز جاری سیستم را پیدا میکند
        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;

        List<CurrentCurrencyForGetAllCustomerDto> BaseInfo =
            _context.BaseInfos.Include(x => x.BaseInfoTranslates).Select(x => new CurrentCurrencyForGetAllCustomerDto
            {
                ID = x.ID,
                CurrencyName = x.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == languageId) != null ?
                x.BaseInfoTranslates.First(x => x.LanguageId == languageId).Name : x.Name,
                Name = x.Name
            }).ToList();


        CurrentCurrencyForGetAllCustomerDto CurrentCurrency = BaseInfo.First(x => x.ID == CurrentCurrencyId);

        string CurrentCurrencyName = CurrentCurrency.CurrencyName;

        string FromCurrency = CurrentCurrency.Name;


        //در صورتی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
        bool blnIsDoneCurrencyRoundToCurrency = false;
        bool blnIsDoneCurrencyRoundFromCurrency = false;

        bool blnIsDoneCurrencyChanged = false;

        var currentSF = _context.SellFactors.Include(x => x.SellFactorOtherCurrencies)
            .ThenInclude(x => x.CurrencyType)
            //.Include(x => x.OffOnSellFactorType)
            .Where(x => x.ID == Request.SellFactorId).Select(item => new
            {
                Code = item.Code,
                OtherCurrency = item.SellFactorOtherCurrencies.FirstOrDefault() != null ? item.SellFactorOtherCurrencies.First()
                .CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                item.SellFactorOtherCurrencies.FirstOrDefault() != null ? item.SellFactorOtherCurrencies.First()
                .CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == languageId).First().Name :
                item.SellFactorOtherCurrencies.FirstOrDefault() != null ? item.SellFactorOtherCurrencies.First()
                .CurrencyType.Name : null : null : null,
                OtherCurrencyId = item.SellFactorOtherCurrencies.FirstOrDefault() != null
                    ? item.SellFactorOtherCurrencies.First().CurrencyTypeId : null,
                item.AllPrice,
                item.AllPriceInBaseCurrency,
                item.AllCount,
                item.RecieptDate,
                //OffOnSellFactorType = item.OffOnSellFactorType,
                //OffOnSellFactor = item.OffOnSellFactor
            }).AsQueryable().FirstOrDefault();

        string strCurrentCurrency = currentSF != null ? currentSF.OtherCurrency != null ? currentSF.OtherCurrency : CurrentCurrencyName : "";
        Guid? OtherCurrencyId = currentSF != null ? currentSF.OtherCurrencyId != null ? currentSF.OtherCurrencyId : null : null;

        string ToCurrency = FromCurrency;
        if (OtherCurrencyId != null)
            ToCurrency = BaseInfo.First(x => x.ID == OtherCurrencyId).Name;

        if (FromCurrency.ToLower() != ToCurrency.ToLower())
        {
            blnIsDoneCurrencyChanged = true;
        }

        if (FromCurrency.ToLower() == "rial")
        {
            blnIsDoneCurrencyRoundFromCurrency = true;
        }

        if (ToCurrency.ToLower() == "rial")
        {
            blnIsDoneCurrencyRoundToCurrency = true;
        }


        var qryResult = _context.ProductModelStockSellFactors.OrderByDescending(x => x.InsertDateTime).Where(x => x.SellFactorId == Request.SellFactorId)
            .Select(x => new AllPMInsertedInSFDto
            {
                Id = x.ID,
                CategoryId = x.ProductModelStock.ProductModel.Product.CategoryId,
                CategoryName = x.ProductModelStock.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                               x.ProductModelStock.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == languageId).First().Name :
                               x.ProductModelStock.ProductModel.Product.Category.Name,
                ProductModelStockId = x.ProductModelStockId,
                ProductModelShowName = x.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                x.ProductModelStock.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == languageId).First().Name :
                x.ProductModelStock.ProductModel.Product.Name + " - " +
                (x.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                    x.ProductModelStock.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == languageId).First().Name :
                    x.ProductModelStock.ProductModel.Name.ToLower() != "withoutmodel" ? " " + x.ProductModelStock.ProductModel.Name : ""),
                ProductDate = x.ProductModelStock.ProductDate,
                ExpireDate = x.ProductModelStock.ExpireDate,
                StorehouseName = x.ProductModelStock.Storehouse.Name,
                Count = x.Count,
                HasTaxAndToll = x.HasTaxAndToll,
                SellPrice = x.SellPrice,
                SellPriceInBaseCurrency = x.SellPriceInBaseCurrency,
                FinalPrice = x.AllPrice,
                FinalPriceInBaseCurrency = x.AllPriceInBaseCurrency,
                Off = x.Off,
                OffInBaseCurrency = x.OffInBaseCurrency,
                OffCalculated = x.OffCalculated,
                OffCalculatedInBaseCurrency = x.OffCalculatedInBaseCurrency,
                TaxAndTollCalculated = x.TaxAndTollCalculated,
                TaxAndTollCalculatedBaseCurrency = x.TaxAndTollCalculatedInBaseCurrency,
                OffOnCircular = x.OffOnCircular,
                OffTypeName = x.OffType.BaseInfoTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                              x.OffType.BaseInfoTranslates.Where(x => x.LanguageId == languageId).First().Name : x.OffType.Name,
                OffOnCircularTypeName = x.OffTypeOnCircular.BaseInfoTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                              x.OffTypeOnCircular.BaseInfoTranslates.Where(x => x.LanguageId == languageId).First().Name : x.OffType.Name,
                VisitorPoorsant = x.VisitorPoorsant,
                VisitorPoorsantInBaseCurrency = x.VisitorPoorsantInBaseCurrency,
                VisitorPoorsantTypeName = x.VisitorPoorsantType.BaseInfoTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                x.VisitorPoorsantType.BaseInfoTranslates.Where(x => x.LanguageId == languageId).First().Name : x.VisitorPoorsantType.Name,
                lstPropertySubPropertyIds =
                x.ProductModelStock.ProductModelStockPropertySubProperties.Select(xx => new GetAllPMInsertedInSFPSIdsForSFDto
                {
                    PropertyId = xx.PropertySubProperty.PropertyId,
                    PropertyName = xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                        xx.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == languageId).First().Name :
                        xx.PropertySubProperty.Property.Name,
                    SubPropertyName = xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == languageId).FirstOrDefault() != null ?
                        xx.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == languageId).First().Name :
                        xx.PropertySubProperty.SubProperty.Name,
                    InsertDateTime = xx.PropertySubProperty.InsertDateTime
                }).OrderBy(x => x.InsertDateTime).ToList(),
            }).AsQueryable();

        List<AllPMInsertedInSFDto> lstPMInsertedInSF = new List<AllPMInsertedInSFDto>();
        lstPMInsertedInSF = qryResult.ToList();
        //decimal? AllFinalPrice = 0;
        decimal? AllFinalPriceWithoutOff = 0;
        //long allCount = 0;


        foreach (var item in lstPMInsertedInSF)
        {
            if (item.FinalPrice == 0 || item.FinalPrice == null)
            {
                item.FinalPrice = ProductModelSellFactorOperations
                    .GetFinalPrice(_context,
                        new RequestProductModelSellFactorOperationsDto
                        {
                            SellPrice = item.SellPrice,
                            HasTaxAndToll = item.HasTaxAndToll,
                            Off = item.Off,
                            OffTypeName = item.OffTypeName,
                            Count = item.Count,
                        },
                    blnIsDoneCurrencyRoundToCurrency, blnAnswerBoolTCFAD);

                clsCurrencyConversionRate? currencyConversionRate = null;
                if (blnIsDoneCurrencyChanged)
                {
                    CurrencyEnum enumFromCurrency = CurrencyEnum.Rial;
                    CurrencyEnum enumToCurrency = CurrencyEnum.Rial;

                    switch (FromCurrency.ToLower())
                    {
                        case "rial":
                            enumFromCurrency = CurrencyEnum.Rial;
                            break;
                        case "dolar":
                            enumFromCurrency = CurrencyEnum.Dolar;
                            break;
                        case "$":
                            enumFromCurrency = CurrencyEnum.Dolar;
                            break;
                        case "dinar":
                            enumFromCurrency = CurrencyEnum.Dinar;
                            break;
                        case "euro":
                            enumFromCurrency = CurrencyEnum.Euro;
                            break;
                        case "pond":
                            enumFromCurrency = CurrencyEnum.Pond;
                            break;
                        default:
                            break;
                    }

                    switch (ToCurrency.ToLower())
                    {
                        case "rial":
                            enumToCurrency = CurrencyEnum.Rial;
                            break;
                        case "dolar":
                            enumToCurrency = CurrencyEnum.Dolar;
                            break;
                        case "$":
                            enumToCurrency = CurrencyEnum.Dolar;
                            break;
                        case "dinar":
                            enumToCurrency = CurrencyEnum.Dinar;
                            break;
                        case "euro":
                            enumToCurrency = CurrencyEnum.Euro;
                            break;
                        case "pond":
                            enumToCurrency = CurrencyEnum.Pond;
                            break;
                        default:
                            break;
                    }

                    currencyConversionRate = _context.CurrencyConversionRates.FirstOrDefault(x => x.IsActive == true && x.FromCurrency == enumFromCurrency && x.ToCurrency == enumToCurrency);

                    if (currencyConversionRate != null)
                    {
                        item.FinalPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, item.FinalPrice);
                    }
                }
            }

            if (item.TaxAndTollCalculated == 0)
            {
                item.TaxAndTollValue = CalculateTollAndTaxForProductModelSellFactor.CalculateTollAndTax(new CalculateTollAndTaxForProductModelSellFactorDto
                {
                    SellPrice = item.SellPrice,
                    HasTaxAndToll = item.HasTaxAndToll,
                    Off = item.Off,
                    OffTypeName = item.OffTypeName,
                    OffOnCircular = item.OffOnCircular,
                    OffTypeOnCircularName = item.OffOnCircularTypeName,
                    Count = item.Count,
                    blnAnswerBool = blnAnswerBoolTCFAD
                });
            }

            if (item.OffCalculated == 0)
            {
                item.OffCalculated = CalculateOffForProductModelSellFactor.CalculateOff(new CalculateTollAndTaxForProductModelSellFactorDto
                {
                    SellPrice = item.SellPrice,
                    HasTaxAndToll = item.HasTaxAndToll,
                    Off = item.Off,
                    OffTypeName = item.OffTypeName,
                    OffOnCircular = item.OffOnCircular,
                    OffTypeOnCircularName = item.OffOnCircularTypeName,
                    Count = item.Count,
                    blnAnswerBool = blnAnswerBoolTCFAD
                });
            }

            item.TaxAndTollValue = item.TaxAndTollCalculated;

            if (item.OffTypeName.ToLower() == "currency")
            {
                item.OffTypeName = strCurrentCurrency;
            }

            if (item.VisitorPoorsantTypeName.ToLower() == "currency")
            {
                item.VisitorPoorsantTypeName = strCurrentCurrency;
            }

            //allCount += item.Count;
            AllFinalPriceWithoutOff += item.FinalPrice;

            item.FinalPrice = item.FinalPrice != null ? item.FinalPrice.Value : 0; //decimal.Parse(item.FinalPrice.Value.ToString("0")) : 0;

            item.lstPropertySubPropertyNames = item.lstPropertySubPropertyIds.Count != 0
                 ? GetPropertySubPropertyNames(item.lstPropertySubPropertyIds)
                 : new List<GetAllPMInsertedInSFPSStringForSFDto>();
        }
        //AllFinalPrice = AllFinalPriceWithoutOff;
        //clsSellFactor currentSellFactor = _context.SellFactors.Include(x => x.OffOnSellFactorType).FirstOrDefault(x => x.ID == Request.SellFactorId);

        //decimal offOnSellFactor = currentSellFactor.OffOnSellFactor;
        //string offOnSellFactorTypeName = currentSF.OffOnSellFactorType.Name;

        //decimal? dFinalPriceWithOff = AllFinalPriceWithoutOff;
        //if (offOnSellFactorTypeName == "%")
        //{
        //    dFinalPriceWithOff -= (AllFinalPriceWithoutOff * currentSF.OffOnSellFactor) / 100;
        //}
        //else if (offOnSellFactorTypeName.ToLower() == "currency")
        //{
        //    dFinalPriceWithOff -= currentSF.OffOnSellFactor;
        //}

        return new ResultDto<ResultGetAllPMInsertedInSFDto>
        {
            IsSuccess = true,
            Data = new ResultGetAllPMInsertedInSFDto()
            {
                RecieptDate = currentSF != null ? currentSF.RecieptDate : new DateTime(),
                FactorCode = currentSF != null ? currentSF.Code : "",
                CurrentCurrency = strCurrentCurrency,
                AllCount = currentSF != null ? currentSF.AllCount : 0, //allCount,
                FinalPrice = currentSF != null ? currentSF.AllPrice != null ? currentSF.AllPrice.Value : 0 : 0, //AllFinalPrice != null ? AllFinalPrice.Value.ToString("0") : "0",
                FinalPriceString = currentSF != null ? currentSF.AllPrice != null ? currentSF.AllPrice.Value.ToString() : "0" : "0", //AllFinalPrice != null ? AllFinalPrice.Value.ToString("0") : "0",
                FinalPriceInBaseCurrency = currentSF != null ? currentSF.AllPriceInBaseCurrency != null ? currentSF.AllPriceInBaseCurrency.Value : 0 : 0,
                FinalPriceInBaseCurrencyString = currentSF != null ? currentSF.AllPriceInBaseCurrency != null ? currentSF.AllPriceInBaseCurrency.Value.ToString() : "0" : "0",
                FinalPriceWithoutOff = AllFinalPriceWithoutOff != null ? AllFinalPriceWithoutOff.Value : 0,
                FinalPriceWithoutOffString = AllFinalPriceWithoutOff != null ? AllFinalPriceWithoutOff.Value.ToString() : "0",
                lstAllProductModel = lstPMInsertedInSF,
                //FinalPriceWithOff = dFinalPriceWithOff.ToString(),
            },
            Message = ConstantKeys.ListMessageCorrectly, //"The list was returned correctly",
            ListCount = lstPMInsertedInSF.Count
        };
    }
}
