using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.StoreHouse;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceiptWithoutParameter;

public class GetAllProductModelStoreHouseReceiptWithoutParameterService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor)
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private bool? blnAnswerBool = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    private List<string> GetStorehouse(Guid? StorehouseId, List<string> lst)
    {
        clsStorehouse? Storehouse = _context.Storehouses.Where(x => x.ID == StorehouseId).FirstOrDefault();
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

    //private long GetCountRelateUnitBase(Guid ProductModelId, long lngCount, Guid ProductUnitId)
    //{
    //    var AllProductModelUnits = _context.ProductModelUnits.Where(x => x.IsActive == true && x.ProductModelId == ProductModelId)
    //        .OrderByDescending(x => x.Level).ToList();
    //    bool blnCheck = false;
    //    foreach (var item in AllProductModelUnits)
    //    {
    //        if (item.UnitId == ProductUnitId)
    //        {
    //            blnCheck = true;
    //        }
    //        if (blnCheck)
    //        {
    //            lngCount *= (item.Count == 0 ? 1 : item.Count);
    //        }
    //    }
    //    return lngCount;
    //}

    private FinalPriceAndTaxAndTollValue GetFinalPrice(RequestForGetAllPriceDto Request)
    {
        decimal? AllPrice = 0;
        decimal? BasePrice = Request.AllCountRelateUnitBase * Request.BuyPrice;
        AllPrice = BasePrice;
        FinalPriceAndTaxAndTollValue finalPriceAndTaxAndTollValue = new FinalPriceAndTaxAndTollValue();

        if (blnAnswerBool != null)
        {
            ////اگر محاسبه مالیات بعد از اعمال تخفیف باشد
            if (blnAnswerBool.Value)
            {
                if (Request.Off != 0)
                {
                    if (Request.OffTypeName == "%")
                    {
                        AllPrice -= (BasePrice * Request.Off) / 100;
                    }
                    else if (Request.OffTypeName.ToLower() == "currency")
                    {
                        AllPrice -= Request.AllCountRelateUnitBase * Request.Off;
                    }
                }
                if (Request.HasTaxAndToll == true)
                {
                    if (Request.TaxAndTollValueTypeName != null)
                    {
                        if (Request.TaxAndTollValueTypeName == "%")
                            AllPrice += AllPrice * ((Request.TaxValue + Request.TollValue) / 100);
                        else if (Request.TaxAndTollValueTypeName.ToLower() == "currency")
                            AllPrice += Request.AllCountRelateUnitBase * (Request.TaxValue + Request.TollValue);
                    }

                    decimal dTax = Request.TaxValue == null ? 0 : Request.TaxValue.Value;
                    decimal dToll = Request.TollValue == null ? 0 : Request.TollValue.Value;
                    finalPriceAndTaxAndTollValue.TaxAndTollTitle = (dTax + dToll).ToString("0");
                    finalPriceAndTaxAndTollValue.TaxAndTollTypeName = Request.TaxAndTollValueTypeName;
                }
            }
            else
            {
                if (Request.HasTaxAndToll == true)
                {
                    if (Request.TaxAndTollValueTypeName != null)
                    {
                        if (Request.TaxAndTollValueTypeName == "%")
                            AllPrice += AllPrice * ((Request.TaxValue + Request.TollValue) / 100);
                        else if (Request.TaxAndTollValueTypeName.ToLower() == "currency")
                            AllPrice += Request.AllCountRelateUnitBase * (Request.TaxValue + Request.TollValue);
                    }

                    decimal dTax = Request.TaxValue == null ? 0 : Request.TaxValue.Value;
                    decimal dToll = Request.TollValue == null ? 0 : Request.TollValue.Value;
                    finalPriceAndTaxAndTollValue.TaxAndTollTitle = (dTax + dToll).ToString("0");
                    finalPriceAndTaxAndTollValue.TaxAndTollTypeName = Request.TaxAndTollValueTypeName;
                }
                if (Request.Off != 0)
                {
                    if (Request.OffTypeName == "%")
                    {
                        AllPrice -= (BasePrice * Request.Off) / 100;
                    }
                    else if (Request.OffTypeName.ToLower() == "currency")
                    {
                        AllPrice -= Request.AllCountRelateUnitBase * Request.Off;
                    }
                }
            }
        }
        AllPrice += Request.CarryPrice == null ? 0 : Request.CarryPrice;
        finalPriceAndTaxAndTollValue.FinalPrice = AllPrice;
        return finalPriceAndTaxAndTollValue;
    }

    public ResultDto<ResultGetAllProductModelStoreHouseReceiptDto> GetAllProductModelStoreHouseReceipt(RequestGetAllProductModelStoreHouseReceiptWithoutParameterDto Request)
    {
        var LanguageId = _httpContextAccessor.HttpContext.GetLoggedInUserId();
        string Code = _context.StoreHouseReceipts.Where(x => x.ID == Request.StoreHouseReceiptId).FirstOrDefault().Code;
        int rowsCount = 0;
        var qryProductModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts
            .Include(x => x.ProductModel).ThenInclude(x => x.Product).ThenInclude(x => x.Category).ThenInclude(x => x.CategoryTranslates)
            .Include(x => x.ProductModel).ThenInclude(x => x.Product).ThenInclude(x => x.ProductTranslates)
            .Include(x => x.ProductModel).ThenInclude(x => x.ProductModelTranslates)
            .Include(x => x.OffType).ThenInclude(x => x.BaseInfoTranslates)
            .Include(x => x.ProductModelStoreHouseReceiptValueses).ThenInclude(x => x.ProductUnit).ThenInclude(x => x.BaseInfoTranslates)
            .Include(x => x.storehouse)
            .Include(x => x.TaxAndTollType)
            .Include(x => x.ProductModelStoreHouseReceiptPropertySubProperties).ThenInclude(x => x.PropertySubProperty).ThenInclude(x => x.Property).ThenInclude(x => x.PropertyTranslates)
            .Include(x => x.ProductModelStoreHouseReceiptPropertySubProperties).ThenInclude(x => x.PropertySubProperty).ThenInclude(x => x.SubProperty).ThenInclude(x => x.SubPropertyTranslates)
            .Where(x => x.StoreHouseReceiptId == Request.StoreHouseReceiptId)
            .AsEnumerable()
            .Select(p => new AllProductModelStoreHouseReceiptDto()
            {
                Id = p.ID,
                CategoryName = p.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                               p.ProductModel.Product.Category.CategoryTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                               p.ProductModel.Product.Category.Name,
                ProductName = p.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   p.ProductModel.Product.ProductTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                   p.ProductModel.Product.Name,
                ProductModelId = p.ProductModelId,
                ProductModelName = p.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   p.ProductModel.ProductModelTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                   p.ProductModel.Name,
                ProductionDate = p.ProductionDate,
                ExpireDate = p.ExpireDate,
                EnterDate = p.EnterDate,
                BuyPrice = p.BuyPrice,
                CarryPrice = p.CarryPrice,
                Off = p.Off,
                OffTypeName = p.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   p.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                   p.OffType.Name,
                HasTaxAndToll = p.HasTaxAndToll,
                TaxValue = p.TaxValue == null ? 0 : p.TaxValue,
                TollValue = p.TollValue == null ? 0 : p.TollValue,
                TaxAndTollValueTypeName = p.TaxAndTollType == null ? "" : p.TaxAndTollType.Name,
                BN = p.BN,
                StorehouseName = GetStorehouseName(p.StorehouseId),
                AllCountRelateUnitBase = p.AllCount,
                lstProductModelStoreHouseReceiptValuesForGetAllPMSHR
                    = p.ProductModelStoreHouseReceiptValueses.Select(PMV => new ProductModelStoreHouseReceiptValuesForGetAllPMSHRDto
                    {
                        Count = PMV.Count,
                        ProductUnitName = PMV.ProductUnit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   PMV.ProductUnit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                   PMV.ProductUnit.Name,
                    }).ToList(),
                lstProductModelStoreHouseReceiptPropertySubPropertyForGetAllPMSHR
                    = p.ProductModelStoreHouseReceiptPropertySubProperties.Select(PMS => new ProductModelStoreHouseReceiptPropertySubPropertyForGetAllPMSHRDto
                    {
                        PropertyName = PMS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   PMS.PropertySubProperty.Property.PropertyTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                   PMS.PropertySubProperty.Property.Name,
                        SubPropertyName = PMS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   PMS.PropertySubProperty.SubProperty.SubPropertyTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                   PMS.PropertySubProperty.SubProperty.Name
                    }).ToList(),
            })
            .Select(x => new AllProductModelStoreHouseReceiptDto
            {
                Id = x.Id,
                CategoryName = x.CategoryName,
                ProductName = x.ProductName,
                ProductModelId = x.ProductModelId,
                ProductModelName = x.ProductModelName.ToLower() == "withoutmodel" ? "-" : x.ProductModelName,
                ProductionDate = x.ProductionDate,
                ExpireDate = x.ExpireDate,
                EnterDate = x.EnterDate,
                BuyPrice = x.BuyPrice,
                CarryPrice = x.CarryPrice,
                Off = x.Off,
                OffTypeName = x.OffTypeName,
                HasTaxAndToll = x.HasTaxAndToll,
                BN = x.BN,
                TaxValue = x.TaxValue,
                TollValue = x.TollValue,
                TaxAndTollValueTypeName = x.TaxAndTollValueTypeName,
                StorehouseName = x.StorehouseName,
                AllCountRelateUnitBase = x.AllCountRelateUnitBase,
                AllPrice = x.AllCountRelateUnitBase * x.BuyPrice,
                finalPriceAndTaxAndTollValue = GetFinalPrice(new RequestForGetAllPriceDto
                {
                    BuyPrice = x.BuyPrice,
                    CarryPrice = x.CarryPrice,
                    HasTaxAndToll = x.HasTaxAndToll,
                    Off = x.Off,
                    OffTypeName = x.OffTypeName,
                    AllCountRelateUnitBase = x.AllCountRelateUnitBase,
                    TaxValue = x.TaxValue,
                    TollValue = x.TollValue,
                    TaxAndTollValueTypeName = x.TaxAndTollValueTypeName
                }),
                lstProductModelStoreHouseReceiptValuesForGetAllPMSHR = x.lstProductModelStoreHouseReceiptValuesForGetAllPMSHR,
                lstSellPricesProductModelForGetAllPMSHR = x.lstSellPricesProductModelForGetAllPMSHR,
                lstProductModelStoreHouseReceiptPropertySubPropertyForGetAllPMSHR = x.lstProductModelStoreHouseReceiptPropertySubPropertyForGetAllPMSHR
            })
            .Select(x => new AllProductModelStoreHouseReceiptDto
            {
                Id = x.Id,
                CategoryName = x.CategoryName,
                ProductName = x.ProductName,
                ProductModelId = x.ProductModelId,
                ProductModelName = x.ProductModelName,
                ProductionDate = x.ProductionDate,
                ExpireDate = x.ExpireDate,
                EnterDate = x.EnterDate,
                BuyPrice = x.BuyPrice,
                CarryPrice = x.CarryPrice,
                Off = x.Off,
                OffTypeName = x.OffTypeName,
                HasTaxAndToll = x.HasTaxAndToll,
                BN = x.BN,
                StorehouseName = x.StorehouseName,
                AllCountRelateUnitBase = x.AllCountRelateUnitBase,
                TaxValue = x.TaxValue,
                TollValue = x.TollValue,
                TaxAndTollValueTypeName = x.TaxAndTollValueTypeName,
                AllPriceTitle = x.AllPrice == null ? "0" : x.AllPrice.Value.ToString("0"),
                finalPriceAndTaxAndTollValue = x.finalPriceAndTaxAndTollValue,
                lstProductModelStoreHouseReceiptValuesForGetAllPMSHR = x.lstProductModelStoreHouseReceiptValuesForGetAllPMSHR,
                lstSellPricesProductModelForGetAllPMSHR = x.lstSellPricesProductModelForGetAllPMSHR,
                lstProductModelStoreHouseReceiptPropertySubPropertyForGetAllPMSHR = x.lstProductModelStoreHouseReceiptPropertySubPropertyForGetAllPMSHR,
                FinalPrice = x.finalPriceAndTaxAndTollValue.FinalPrice == null ? null : x.finalPriceAndTaxAndTollValue.FinalPrice.Value.ToString("0")
            }).AsQueryable();

        List<AllProductModelStoreHouseReceiptDto> lstProductModelStoreHouseReceipts = qryProductModelStoreHouseReceipt.ToList();

        decimal? AllFinalPrice = 0;
        string AllFinalPriceWithoutOff = "";
        long AllCount = 0;
        var currentSHR = _context.StoreHouseReceipts.Include(x => x.StoreHouseReceiptOtherCurrencies)
                    .ThenInclude(x => x.CurrencyType)
                    .Where(x => x.ID == Request.StoreHouseReceiptId).Select(item => new
                    {
                        OtherCurrency = item.StoreHouseReceiptOtherCurrencies.FirstOrDefault()
                        .CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                        item.StoreHouseReceiptOtherCurrencies.Single()
                        .CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).Single().Name :
                        item.StoreHouseReceiptOtherCurrencies.FirstOrDefault()
                        .CurrencyType.Name
                    }).AsQueryable().FirstOrDefault();

        var QuestionSetting = _context.QuestionSettings
                    .Where(x => x.Abbreviation.ToUpper() == "CCCS")
                    .Select(QS => new
                    {
                        CurrencyTypeName = QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates
                        .Where(x => x.LanguageId == LanguageId) != null ?
                        QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates
                        .Where(x => x.LanguageId == LanguageId).FirstOrDefault().Name :
                        QS.Settings.FirstOrDefault().Answer.Name,
                    }).AsQueryable().FirstOrDefault();

        foreach (var item in lstProductModelStoreHouseReceipts)
        {
            if (item.OffTypeName.ToLower() == "currency")
            {
                item.OffTypeName = currentSHR.OtherCurrency != null ?
                    currentSHR.OtherCurrency : QuestionSetting.CurrencyTypeName;
            }

            AllFinalPrice += item.finalPriceAndTaxAndTollValue.FinalPrice == null ? 0 : item.finalPriceAndTaxAndTollValue.FinalPrice;
            AllCount += item.AllCountRelateUnitBase;
        }

        //AllFinalPriceWithoutOff = AllFinalPrice == null ? "0" : AllFinalPrice.Value.ToString("0");
        clsStoreHouseReceipt currentStoreHouseReceipt = _context.StoreHouseReceipts.Include(x => x.UserInfo).DefaultIfEmpty().Include(x => x.OffOnStoreHouseReceiptType).FirstOrDefault(x => x.ID == Request.StoreHouseReceiptId);
        string? AllPriceWithFactorOff = currentStoreHouseReceipt.AllPriceWithFactorOff == null ? "0" : currentStoreHouseReceipt.AllPriceWithFactorOff.Value.ToString("0");
        string? AllPrice = currentStoreHouseReceipt.AllPrice == null ? "0" : currentStoreHouseReceipt.AllPrice.Value.ToString("0");
        //decimal offOnStoreHouseReceipt = currentStoreHouseReceipt == null ? 0 : currentStoreHouseReceipt.OffOnStoreHouseReceipt;
        //string offOnStoreHouseReceiptTypeName = currentStoreHouseReceipt.OffOnStoreHouseReceiptType.Name;
        //if (offOnStoreHouseReceiptTypeName == "%")
        //{
        //    AllFinalPrice -= (AllFinalPrice * offOnStoreHouseReceipt) / 100;
        //}
        //else if (offOnStoreHouseReceiptTypeName.ToLower() == "currency")
        //{
        //    AllFinalPrice -= offOnStoreHouseReceipt;
        //}

        string strMessage = ConstantKeys.ListMessageCorrectly;//"The list was returned correctly";
        return new ResultDto<ResultGetAllProductModelStoreHouseReceiptDto>()
        {
            Data = new ResultGetAllProductModelStoreHouseReceiptDto
            {
                FactoreCode = Code,
                lstAllProductModelStoreHouseReceipt = lstProductModelStoreHouseReceipts,
                AllPrice = AllPrice,
                AllPriceWithFactorOff = AllPriceWithFactorOff,
                //FinalPriceStorehouseReceipt = AllFinalPrice == null ? "0" : AllFinalPrice.Value.ToString("0"),
                //FinalPriceStorehouseReceiptWithoutOff = AllFinalPriceWithoutOff,
                AllCount = AllCount
            },
            IsSuccess = true,
            Message = strMessage,
            ListCount = rowsCount
        };
    }
}
