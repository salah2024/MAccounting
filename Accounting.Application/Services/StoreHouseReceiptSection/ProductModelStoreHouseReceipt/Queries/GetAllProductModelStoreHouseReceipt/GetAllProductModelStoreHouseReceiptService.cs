using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.StoreHouse;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetAllProductModelStoreHouseReceipt;

public class GetAllProductModelStoreHouseReceiptService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllProductModelStoreHouseReceiptService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();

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

    //private long GetListOfProductModelStoreHouseReceiptValues(Guid ProductModelStoreHouseReceiptId)
    //{
    //    List<GetAllCountRelateUnitBaseForPMSHRVDto> lstProductModelStoreHouseReceiptValues =
    //        _context.ProductModelStoreHouseReceiptValuess.Include(x => x.ProductModelStoreHouseReceipt)
    //            .Where(x => x.ProductModelStoreHouseReceiptId == ProductModelStoreHouseReceiptId).AsEnumerable()
    //            .Select(x => new GetAllCountRelateUnitBaseForPMSHRVDto()
    //            {
    //                CountRelateUnitBase = GetCountRelateUnitBase(x.ProductModelStoreHouseReceipt.ProductModelId, x.Count, x.ProductUnitId)
    //            }).ToList();

    //    long lngAllCountRelateUnitBase = 0;
    //    foreach (var item in lstProductModelStoreHouseReceiptValues)
    //    {
    //        lngAllCountRelateUnitBase += item.CountRelateUnitBase;
    //    }
    //    return lngAllCountRelateUnitBase;
    //}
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

    //private FinalPriceAndTaxAndTollValue GetFinalPrice(RequestForGetAllPriceDto Request)
    //{
    //    decimal? AllPrice = 0;

    //    //var QuestionSetting = _context.QuestionSettings.Where(x => x.Abbreviation.ToLower() == "etax" ||
    //    //                                                           x.Abbreviation.ToLower() == "etoll").Select(QS => new QuestionSettingDto
    //    //                                                           {
    //    //                                                               Question = QS.Question,
    //    //                                                               Value = QS.Settings.FirstOrDefault().AnswerValue
    //    //                                                           }).ToList();
    //    //string AnswerTypeName = _context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).SingleOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
    //    decimal? BasePrice = Request.AllCountRelateUnitBase * Request.BuyPrice;
    //    AllPrice = BasePrice;
    //    FinalPriceAndTaxAndTollValue finalPriceAndTaxAndTollValue = new FinalPriceAndTaxAndTollValue();
    //    if (Request.Off != 0)
    //    {
    //        if (Request.OffTypeName == "%")
    //        {
    //            AllPrice -= (BasePrice * Request.Off) / 100;
    //        }
    //        else if (Request.OffTypeName.ToLower() == "currency")
    //        {
    //            AllPrice -= Request.Off;
    //        }
    //    }
    //    if (Request.HasTaxAndToll == true)
    //    {
    //        //decimal? QSValues = 0;
    //        //foreach (var QS in QuestionSetting)
    //        //{
    //        //    QSValues += QS.Value;
    //        //}
    //        //if (AnswerTypeName == "%")
    //        //    AllPrice += AllPrice * (QSValues / 100);
    //        //else if (AnswerTypeName.ToLower() == "currency")
    //        //    AllPrice += QSValues;

    //        if (Request.TaxAndTollValueTypeName != null)
    //        {
    //            if (Request.TaxAndTollValueTypeName == "%")
    //                AllPrice += AllPrice * ((Request.TaxValue + Request.TollValue) / 100);
    //            else if (Request.TaxAndTollValueTypeName.ToLower() == "currency")
    //                AllPrice += Request.TaxValue + Request.TollValue;
    //        }

    //        finalPriceAndTaxAndTollValue.TaxAndTollTitle = (Request.TaxValue == null ? 0 : Request.TaxValue.Value
    //            + Request.TollValue == null ? 0 : Request.TollValue.Value).ToString("0");
    //        finalPriceAndTaxAndTollValue.TaxAndTollTypeName = Request.TaxAndTollValueTypeName;
    //    }
    //    AllPrice += Request.CarryPrice == null ? 0 : Request.CarryPrice;
    //    finalPriceAndTaxAndTollValue.FinalPrice = AllPrice;
    //    return finalPriceAndTaxAndTollValue;
    //}

    public ResultDto<ResultGetAllProductModelStoreHouseReceiptDto> GetAllProductModelStoreHouseReceipt(RequestGetAllProductModelStoreHouseReceiptDto Request)
    {
        Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
        CurrentCurrencyForGetAllProductModelStoreHouseReceiptDto BaseInfo =
            _context.BaseInfos.Include(x => x.BaseInfoTranslates).Select(x => new CurrentCurrencyForGetAllProductModelStoreHouseReceiptDto
            {
                ID = x.ID,
                CurrencyName = x.BaseInfoTranslates.FirstOrDefault(x => x.LanguageId == LanguageId) != null ?
                x.BaseInfoTranslates.First(x => x.LanguageId == LanguageId).Name : x.Name,
            }).First(x => x.ID == CurrentCurrencyId);

        string CurrentCurrencyName = BaseInfo.CurrencyName;

        int rowsCount = 0;
        var qryProductModelStoreHouseReceipt = _context.ProductModelStoreHouseReceipts.OrderByDescending(x => x.InsertDateTime)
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
                BuyPriceInBaseCurrency = p.BuyPriceInBaseCurrency,
                AllPrice = p.AllPrice,
                AllPriceInBaseCurrency = p.AllPriceInBaseCurrency,
                CarryPrice = p.CarryPrice,
                CarryPriceInBaseCurrency = p.CarryPriceInBaseCurrency,
                Off = p.Off,
                OffInBaseCurrency = p.OffInBaseCurrency,
                OffTypeName = p.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   p.OffType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                   p.OffType.Name,
                OffTypeBase = p.OffType.Name,
                HasTaxAndToll = p.HasTaxAndToll,
                TaxValue = p.TaxValue == null ? 0 : p.TaxValue,
                TaxValueInBaseCurrency = p.TaxValueInBaseCurrency == null ? 0 : p.TaxValueInBaseCurrency,
                TollValue = p.TollValue == null ? 0 : p.TollValue,
                TollValueInBaseCurrency = p.TollValueInBaseCurrency == null ? 0 : p.TollValueInBaseCurrency,
                TaxAndTollValueTypeName = p.TaxAndTollType == null ? "" : p.TaxAndTollType.Name,
                BN = p.BN,
                StorehouseName = GetStorehouseName(p.StorehouseId),
                AllCountRelateUnitBase = p.AllCount,//GetListOfProductModelStoreHouseReceiptValues(p.ID),
                lstProductModelStoreHouseReceiptValuesForGetAllPMSHR
                    = p.ProductModelStoreHouseReceiptValueses.Select(PMV => new ProductModelStoreHouseReceiptValuesForGetAllPMSHRDto
                    {
                        Count = PMV.Count,
                        ProductUnitName = PMV.ProductUnit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                   PMV.ProductUnit.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                                   PMV.ProductUnit.Name,
                        //StorehouseName = PMV.storehouse.Name
                    }).ToList(),
                //lstSellPricesProductModelForGetAllPMSHR
                //= p.SellPricesProductModels.Select(SPP => new SellPricesProductModelForGetAllPMSHRDto
                //{
                //    Price = SPP.Price,
                //    CurrencyTypeName = SPP.CurrencyType.Name,
                //    RangesSellPriceName = SPP.RangesSellPrice.Name,
                //    Order = SPP.RangesSellPrice.Order
                //}).OrderBy(x => x.Order).ToList(),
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
                BuyPriceInBaseCurrency = x.BuyPriceInBaseCurrency,
                CarryPrice = x.CarryPrice,
                CarryPriceInBaseCurrency = x.CarryPriceInBaseCurrency,
                Off = x.Off,
                OffInBaseCurrency = x.OffInBaseCurrency,
                OffTypeName = x.OffTypeName,
                OffTypeBase = x.OffTypeBase,
                HasTaxAndToll = x.HasTaxAndToll,
                BN = x.BN,
                TaxValue = x.TaxValue,
                TaxValueInBaseCurrency = x.TaxValueInBaseCurrency,
                TollValue = x.TollValue,
                TollValueInBaseCurrency = x.TollValueInBaseCurrency,
                TaxAndTollValueTypeName = x.TaxAndTollValueTypeName,
                StorehouseName = x.StorehouseName,
                AllCountRelateUnitBase = x.AllCountRelateUnitBase,
                AllPrice = x.AllPrice, //x.AllCountRelateUnitBase * x.BuyPrice,
                AllPriceInBaseCurrency = x.AllPriceInBaseCurrency, //x.AllCountRelateUnitBase * x.BuyPrice,
                //finalPriceAndTaxAndTollValue = clsGetFinalPriceForStorehouseReceipt.GetFinalPrice(new RequestForGetAllPriceDto
                //{
                //    BuyPrice = x.BuyPrice,
                //    CarryPrice = x.CarryPrice,
                //    HasTaxAndToll = x.HasTaxAndToll,
                //    Off = x.Off,
                //    OffTypeName = x.OffTypeName,
                //    AllCountRelateUnitBase = x.AllCountRelateUnitBase,
                //    TaxValue = x.TaxValue,
                //    TollValue = x.TollValue,
                //    TaxAndTollValueTypeName = x.TaxAndTollValueTypeName
                //}),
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
                BuyPriceInBaseCurrency = x.BuyPriceInBaseCurrency,
                CarryPrice = x.CarryPrice,
                CarryPriceInBaseCurrency = x.CarryPriceInBaseCurrency,
                Off = x.Off,
                OffInBaseCurrency = x.OffInBaseCurrency,
                OffTypeName = x.OffTypeName,
                OffTypeBase = x.OffTypeBase,
                HasTaxAndToll = x.HasTaxAndToll,
                BN = x.BN,
                StorehouseName = x.StorehouseName,
                AllCountRelateUnitBase = x.AllCountRelateUnitBase,
                TaxValue = x.TaxValue,
                TaxValueInBaseCurrency = x.TaxValueInBaseCurrency,
                TollValue = x.TollValue,
                TollValueInBaseCurrency = x.TollValueInBaseCurrency,
                TaxAndTollValueTypeName = x.TaxAndTollValueTypeName,
                AllPrice = x.AllPrice,
                AllPriceInBaseCurrency = x.AllPriceInBaseCurrency,
                AllPriceTitle = x.AllPrice == null ? "0" : x.AllPrice.Value.ToString("0"),
                //finalPriceAndTaxAndTollValue = x.finalPriceAndTaxAndTollValue,
                lstProductModelStoreHouseReceiptValuesForGetAllPMSHR = x.lstProductModelStoreHouseReceiptValuesForGetAllPMSHR,
                lstSellPricesProductModelForGetAllPMSHR = x.lstSellPricesProductModelForGetAllPMSHR,
                lstProductModelStoreHouseReceiptPropertySubPropertyForGetAllPMSHR = x.lstProductModelStoreHouseReceiptPropertySubPropertyForGetAllPMSHR,
                //FinalPrice = x.finalPriceAndTaxAndTollValue.FinalPrice == null ? null : x.finalPriceAndTaxAndTollValue.FinalPrice.Value.ToString("0")
            }).AsQueryable();
        //List<AllProductModelStoreHouseReceiptDto> lstProductModelStoreHouseReceiptsAll = new List<AllProductModelStoreHouseReceiptDto>();
        //lstProductModelStoreHouseReceiptsAll = qryProductModelStoreHouseReceipt.ToList();

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<AllProductModelStoreHouseReceiptDto> lstProductModelStoreHouseReceipts = new List<AllProductModelStoreHouseReceiptDto>();
        if (lstProductModelStoreHouseReceipts != null)
        {
            if (strParameter.Length == 0)
            {
                lstProductModelStoreHouseReceipts = qryProductModelStoreHouseReceipt.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else if (strParameter.Contains("All"))
            {
                qryProductModelStoreHouseReceipt = qryProductModelStoreHouseReceipt.Where(x => x.ProductModelName.Contains(strSearchValue));
                lstProductModelStoreHouseReceipts = qryProductModelStoreHouseReceipt.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "productmodelname":
                            {
                                qryProductModelStoreHouseReceipt = qryProductModelStoreHouseReceipt.Where(x => x.ProductModelName.Contains(strSearchValue));
                                break;
                            }
                        default:
                            break;
                    }
                }
                lstProductModelStoreHouseReceipts = qryProductModelStoreHouseReceipt.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }


            decimal? AllFinalPrice = 0;
            string AllFinalPriceWithoutOff = "";
            long AllCount = 0;
            var currentSHR = _context.StoreHouseReceipts.Include(x => x.StoreHouseReceiptOtherCurrencies)
                        .ThenInclude(x => x.CurrencyType)
                        .Where(x => x.ID == Request.StoreHouseReceiptId).Select(item => new
                        {
                            OtherCurrency = item.StoreHouseReceiptOtherCurrencies.FirstOrDefault()
                            .CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                            item.StoreHouseReceiptOtherCurrencies.First()
                            .CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                            item.StoreHouseReceiptOtherCurrencies.First()
                            .CurrencyType.Name
                        }).AsQueryable().FirstOrDefault();


            string strCurrentCurrency = currentSHR != null ? currentSHR.OtherCurrency != null ? currentSHR.OtherCurrency : CurrentCurrencyName : "";

            var QuestionSetting = _context.QuestionSettings.Include(x => x.Settings).ThenInclude(x => x.Answer).ThenInclude(x => x.BaseInfoTranslates)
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
                if (item.OffTypeBase.ToLower() == "currency")
                {
                    item.OffTypeName = currentSHR.OtherCurrency != null ?
                        currentSHR.OtherCurrency : QuestionSetting.CurrencyTypeName;
                }

                AllFinalPrice += item.AllPrice; //item.finalPriceAndTaxAndTollValue.FinalPrice == null ? 0 : item.finalPriceAndTaxAndTollValue.FinalPrice;
                AllCount += item.AllCountRelateUnitBase;
            }
            AllFinalPriceWithoutOff = AllFinalPrice == null ? "0" : AllFinalPrice.Value.ToString("0");
            clsStoreHouseReceipt currentStoreHouseReceipt = _context.StoreHouseReceipts.Include(x => x.UserInfo).DefaultIfEmpty().Include(x => x.OffOnStoreHouseReceiptType).FirstOrDefault(x => x.ID == Request.StoreHouseReceiptId);

            string? AllPriceWithFactorOff = currentStoreHouseReceipt.AllPriceWithFactorOff == null ? "0" : currentStoreHouseReceipt.AllPriceWithFactorOff.Value.ToString("0");
            string? AllPrice = currentStoreHouseReceipt.AllPrice == null ? "0" : currentStoreHouseReceipt.AllPrice.Value.ToString("0");
            //AllFinalPrice == null ? "0" : AllFinalPrice.Value.ToString("0")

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
            //AllFinalPrice = Math.Round(AllFinalPrice != null ? AllFinalPrice.Value : 0);



            string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
            return new ResultDto<ResultGetAllProductModelStoreHouseReceiptDto>()
            {
                Data = new ResultGetAllProductModelStoreHouseReceiptDto
                {
                    lstAllProductModelStoreHouseReceipt = lstProductModelStoreHouseReceipts,
                    AllPrice = AllPrice,
                    AllPriceWithFactorOff = AllPriceWithFactorOff,
                    AllCount = AllCount,
                    CurrenctCurrency = CurrentCurrencyName
                },
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        else
        {
            string strMessage = ConstantKeys.ListErrorMessageOccurred; //"An error occurred while listing";
            return new ResultDto<ResultGetAllProductModelStoreHouseReceiptDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}