using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Common;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;

public class GetAllStoreHouseReceiptService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllStoreHouseReceiptService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();
    private bool? blnAnswerBool = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;
    Guid CurrentSystemCurrencyId = ConstantKeys.CurrentSystemCurrency;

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
    //private decimal GetFinalPrice(Guid StoreHouseReceiptId)
    //{
    //    decimal? AllPrice = 0;
    //    decimal? AllSumPrice = 0;
    //    List<ProductModelStoreHouseReceiptDto> lstProductModelStorehouseReceipt =
    //        _context.ProductModelStoreHouseReceipts.Include(x => x.OffType).Include(x => x.TaxAndTollType)
    //            .Where(x => x.StoreHouseReceiptId == StoreHouseReceiptId).AsEnumerable()
    //            .Select(PMSHR => new ProductModelStoreHouseReceiptDto
    //            {
    //                BuyPrice = PMSHR.BuyPrice,
    //                HasTaxAndToll = PMSHR.HasTaxAndToll,
    //                CarryPrice = PMSHR.CarryPrice,
    //                Off = PMSHR.Off,
    //                OffTypeName = PMSHR.OffType.Name,
    //                AllCountRelateUnitBase = PMSHR.AllCount,
    //                TaxValue = PMSHR.TaxValue,
    //                TollValue = PMSHR.TollValue,
    //                TaxAndTollValueType = PMSHR.TaxAndTollType == null ? "" : PMSHR.TaxAndTollType.Name
    //            }).ToList();

    //    //var QuestionSetting = _context.QuestionSettings.Where(x => x.Question == "Enter the tax" ||
    //    //                                                           x.Question == "Enter the toll").Select(QS => new QuestionSettingDto
    //    //                                                           {
    //    //                                                               Question = QS.Question,
    //    //                                                               Value = QS.Settings.FirstOrDefault().AnswerValue
    //    //                                                           }).ToList();
    //    //string AnswerTypeName = _context.Settings.Include(x => x.QuestionSetting).Include(x => x.Answer).SingleOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == ("CTATType").ToUpper()).Answer.Name;
    //    foreach (var item in lstProductModelStorehouseReceipt)
    //    {
    //        AllPrice = 0;
    //        AllPrice += item.AllCountRelateUnitBase * item.BuyPrice;
    //        if (item.Off != 0)
    //        {
    //            if (item.OffTypeName == "%")
    //            {
    //                AllPrice -= (item.BuyPrice * item.AllCountRelateUnitBase * item.Off) / 100;
    //                AllPrice = Math.Round(AllPrice.Value);
    //            }
    //            else if (item.OffTypeName.ToLower() == "currency")
    //            {
    //                AllPrice -= item.Off;
    //            }
    //        }

    //        if (item.HasTaxAndToll == true)
    //        {
    //            //decimal? QSValues = 0;
    //            //foreach (var QS in QuestionSetting)
    //            //{
    //            //    QSValues += QS.Value;
    //            //}
    //            //if (AnswerTypeName == "%")
    //            //    AllPrice += AllPrice * (QSValues / 100);
    //            //else if (AnswerTypeName.ToLower() == "currency")
    //            //    AllPrice += QSValues;
    //            if (item.TaxAndTollValueType != null)
    //            {
    //                if (item.TaxAndTollValueType == "%")
    //                    AllPrice += AllPrice * ((item.TaxValue + item.TollValue) / 100);
    //                else if (item.TaxAndTollValueType.ToLower() == "currency")
    //                    AllPrice += (item.TaxValue + item.TollValue);
    //            }
    //            //AllPrice += ((QSValues * item.AllCountRelateUnitBase * item.BuyPrice) / 100);
    //        }
    //        AllPrice += item.CarryPrice == null ? 0 : item.CarryPrice;
    //        AllSumPrice += AllPrice;
    //    }

    //    return AllSumPrice == null ? 0 : AllSumPrice.Value;
    //}

    private string GetActiveCurrency(Guid StoreHouseReceiptId)
    {
        clsStoreHouseReceiptOtherCurrency? StoreHouseReceiptOtherCurrency = _context.StoreHouseReceiptOtherCurrencies.Include(x => x.CurrencyType).ThenInclude(x => x.BaseInfoTranslates)
            .Where(x => x.StoreHouseReceiptId == StoreHouseReceiptId).FirstOrDefault();
        if (StoreHouseReceiptOtherCurrency != null)
        {
            if (StoreHouseReceiptOtherCurrency.CurrencyType.BaseInfoTranslates != null)
            {
                return StoreHouseReceiptOtherCurrency.CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                                StoreHouseReceiptOtherCurrency.CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name
                                                : StoreHouseReceiptOtherCurrency.CurrencyType.Name;

            }
            else
            {
                return StoreHouseReceiptOtherCurrency.CurrencyType.Name;
            }

        }
        else
        {

            //var QuestionSetting = _context.QuestionSettings.Include(x => x.QuestionSettingTranslates)
            //    .Where(x => x.Abbreviation.ToUpper() == "CCCS")
            //    .Select(QS => new QuestionSettingCurrentCurrencyDto
            //    {
            //        CurrencyType = QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
            //                       QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
            //                       QS.Settings.FirstOrDefault().Answer.Name,
            //    }).FirstOrDefault();


            return "";
        }
    }
    public async Task<ResultDto<List<ResultGetAllStoreHouseReceiptDto>>> GetAllStoreHouseReceipt(RequestGetAllStoreHouseReceiptDto Request)
    {
        int rowsCount = 0;
        //var LanguageId = _httpContextAccessor.HttpContext.GetUserLanguageIdFromToken(); //Guid.Parse(resultGetTokenDto.LanguageId);

        string currentCurrencyName = "";
        string currentCurrencyNameTranslate = "";

        var BI = await _context.BaseInfos.Include(x => x.BaseInfoTranslates).Where(x => x.ID == CurrentSystemCurrencyId).Select(x => new
        {
            BaseName = x.Name,
            Name = x.BaseInfoTranslates.FirstOrDefault() != null ? x.BaseInfoTranslates.First().Name : ""
        }).FirstOrDefaultAsync();


        if (BI != null)
        {
            currentCurrencyName = BI.BaseName;
            currentCurrencyNameTranslate = BI.Name;
        }

        var qryStoreHouseReceipt = _context.StoreHouseReceipts.OrderByDescending(x => x.InsertDateTime)
            .Select(p => new ResultGetAllStoreHouseReceiptDto()
            {
                Code = p.Code,
                AllCount = p.CountOfProductModel,
                AllPrice = p.AllPrice,
                AllPriceWithFactorOff = p.AllPriceWithFactorOff,
                AllPriceInBaseCurrency = p.AllPriceInBaseCurrency,
                AllPriceWithFactorOffInBaseCurrency = p.AllPriceWithFactorOffInBaseCurrency,
                StoreHouseReceiptId = p.ID,
                StoreHouseReceiptDate = p.StoreHouseReceiptDate,
                SupplierFactorCode = p.SupplierFactorCode,
                ReceiptDate = p.ReceiptDate,
                Confirm = p.Confirm,
                CurrencyName = p.StoreHouseReceiptOtherCurrencies.FirstOrDefault() != null ? p.StoreHouseReceiptOtherCurrencies.First().CurrencyType.Name : currentCurrencyName,
                OffOnStoreHouseReceipt = p.OffOnStoreHouseReceipt,
                OffOnStoreHouseReceiptTypeName = p.OffOnStoreHouseReceiptType.Name,
                StoreHouseReceiptTypeName = p.StoreHouseReceiptType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                            p.StoreHouseReceiptType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name : p.StoreHouseReceiptType.Name,
                UserSellerName = p.UserInfo != null ? p.UserInfo.FirstName + " " + p.UserInfo.LastName : "",
                StoreHouseReceiptPayingType = p.StoreHouseReceiptPayingType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                              p.StoreHouseReceiptPayingType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name : p.StoreHouseReceiptPayingType.Name,
            });

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllStoreHouseReceiptDto> lstStoreHouseReceipts = new List<ResultGetAllStoreHouseReceiptDto>();
        if (lstStoreHouseReceipts != null)
        {
            //if (strParameter.Length == 0)
            //{
            //    lstStoreHouseReceipts = lstStoreHouseReceipts.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            //}
            //else 
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                qryStoreHouseReceipt = qryStoreHouseReceipt.Where(x => x.Code.Contains(strSearchValue));
                lstStoreHouseReceipts = await qryStoreHouseReceipt.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToListAsync();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "id":
                            {
                                qryStoreHouseReceipt = qryStoreHouseReceipt.Where(x => x.StoreHouseReceiptId == Guid.Parse(strSearchValue));
                                break;
                            }
                        case "code":
                            {
                                qryStoreHouseReceipt = qryStoreHouseReceipt.Where(x => x.Code.Contains(strSearchValue));
                                break;
                            }

                        default:
                            break;
                    }
                }
                lstStoreHouseReceipts = await qryStoreHouseReceipt.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToListAsync();
            }

            //در صورنی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
            bool blnIsDoneCurrencyRoundInBaseCurrency = false;
            if (currentCurrencyName.ToLower() != "rial" && currentCurrencyName.ToLower() != "dinar")
            {
                blnIsDoneCurrencyRoundInBaseCurrency = false;
            }
            else if (currentCurrencyName.ToLower() == "rial" || currentCurrencyName.ToLower() == "dinar")
            {
                blnIsDoneCurrencyRoundInBaseCurrency = true;
            }


            foreach (var item in lstStoreHouseReceipts)
            {
                //در صورنی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
                bool blnIsDoneCurrencyRound = false;
                if (item.CurrencyName.ToLower() != "rial" && item.CurrencyName.ToLower() != "dinar")
                {
                    blnIsDoneCurrencyRound = false;
                }
                else if (item.CurrencyName.ToLower() == "rial" || item.CurrencyName.ToLower() == "dinar")
                {
                    blnIsDoneCurrencyRound = true;
                }

                //در صورتی که هنگام درج 
                //AllPrice
                //پر نشده باشد، اقدام به محاسبه آن طبق قیمت محصولات مینماید
                //در غیر اینصورت از 
                //AllPrice
                //برای 
                //FinalPrice
                //استفاده مینماید
                if (item.AllPrice != null)
                {
                    if (blnIsDoneCurrencyRound)
                    {
                        item.FinalPrice = item.AllPrice.Value.ToString("0");
                    }
                    else
                    {
                        item.FinalPrice = item.AllPrice.Value.ToString();
                    }

                    if (blnIsDoneCurrencyRoundInBaseCurrency)
                    {
                        item.FinalPriceInBaseCurrency = item.AllPriceInBaseCurrency != null ? item.AllPriceInBaseCurrency.Value.ToString("0") : "0";
                    }
                    else
                    {
                        item.FinalPriceInBaseCurrency = item.AllPriceInBaseCurrency != null ? item.AllPriceInBaseCurrency.Value.ToString() : "0";
                    }
                }
                else
                {
                    decimal AllPrice = 0;
                    //if (item.AllPrice != null)
                    //{
                    //    AllPrice = item.AllPrice.Value;
                    //}
                    //else
                    //{
                    //string currentCurrencyName = item.CurrencyName;

                    //if (currentCurrencyName.ToLower() != "rial")
                    //{
                    //    blnIsDoneCurrencyRound = false;
                    //}
                    //else if (currentCurrencyName.ToLower() == "rial")
                    //{
                    //    blnIsDoneCurrencyRound = true;
                    //}

                    decimal? dAllPrice = clsGetFinalPriceForStorehouseReceipt.GetFinalPrice(_context, item.StoreHouseReceiptId, null, blnAnswerBool, blnIsDoneCurrencyRound).FinalPriceWithoutFactorOff;
                    AllPrice = dAllPrice != null ? dAllPrice.Value : 0;
                    //}
                    item.AllPrice = AllPrice;

                    if (blnIsDoneCurrencyRound)
                    {
                        item.FinalPrice = item.OffOnStoreHouseReceiptTypeName == "%" ?
                        (AllPrice - (item.OffOnStoreHouseReceipt * AllPrice / 100)).ToString("0") :
                        (AllPrice - item.OffOnStoreHouseReceipt).ToString("0");
                    }
                    else
                    {
                        item.FinalPrice = item.OffOnStoreHouseReceiptTypeName == "%" ?
                        (AllPrice - (item.OffOnStoreHouseReceipt * AllPrice / 100)).ToString() :
                        (AllPrice - item.OffOnStoreHouseReceipt).ToString();
                    }

                    //در صورتی که درج نشده باشد، صفر میگذاریم، دیگر نیازی به محاسبه نیست
                    item.FinalPriceInBaseCurrency = "0";
                }
                //decimal AllPrice = item.AllPrice != null ? item.AllPrice.Value : GetFinalPrice(item.StoreHouseReceiptId);
                string ActiveCurrency = GetActiveCurrency(item.StoreHouseReceiptId);
                item.ActiveCurrency = ActiveCurrency == "" ? currentCurrencyNameTranslate : ActiveCurrency;
            }
            string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
            return new ResultDto<List<ResultGetAllStoreHouseReceiptDto>>()
            {
                Data = lstStoreHouseReceipts,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        else
        {
            string strMessage = ConstantKeys.ListErrorMessageOccurred; //"An error occurred while listing";
            return new ResultDto<List<ResultGetAllStoreHouseReceiptDto>>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}