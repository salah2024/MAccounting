using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAllSellFactor;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAllSellFactor;

public class GetAllSellFactorService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllSellFactorService
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly Guid LanguageId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken() : new Guid();

    private string GetActiveCurrency(Guid SellFactorId, Guid LanguageId)
    {
        clsSellFactorOtherCurrency? SellFactorOtherCurrency = _context.SellFactorOtherCurrencies.Include(x => x.CurrencyType).ThenInclude(x => x.BaseInfoTranslates)
            .Where(x => x.SellFactorId == SellFactorId).FirstOrDefault();
        if (SellFactorOtherCurrency != null)
        {
            return SellFactorOtherCurrency.CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                SellFactorOtherCurrency.CurrencyType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name :
                SellFactorOtherCurrency.CurrencyType.Name;
        }
        else
        {
            var QuestionSetting = _context.QuestionSettings
                .Where(x => x.Abbreviation.ToUpper() == "CCCS")
                .Select(QS => new QuestionSettingCurrentCurrencyDto
                {
                    CurrencyType = QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                    QS.Settings.FirstOrDefault().Answer.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name : QS.Settings.FirstOrDefault().Answer.Name,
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



    //private decimal? GetFinalPrice(Guid SellFactorId, decimal? OffOnSellFactor, string OffOnSellFactorTypeName)
    //{
    //    List<ProductModelSellFactorDto> lstProductModelSellFactor =
    //        _context.ProductModelStockSellFactors.Include(x => x.OffType).Include(x => x.VisitorPoorsantType)
    //            .Where(x => x.SellFactorId == SellFactorId).AsEnumerable()
    //            .Select(PMSF => new ProductModelSellFactorDto
    //            {
    //                SellPrice = PMSF.SellPrice,
    //                HasTaxAndToll = PMSF.HasTaxAndToll,
    //                Off = PMSF.Off,
    //                OffTypeName = PMSF.OffType.Name,
    //                Count = PMSF.Count,
    //                VisitorPoorsant = PMSF.VisitorPoorsant,
    //                VisitorPoorsantTypeName = PMSF.VisitorPoorsantType.Name
    //            }).ToList();

    //    var QuestionSetting = _context.QuestionSettings.Where(x => x.Abbreviation.ToLower() == "etax" ||
    //                                                               x.Abbreviation.ToLower() == "etoll").Select(QS => new QuestionSettingDto
    //                                                               {
    //                                                                   Question = QS.Question,
    //                                                                   Value = QS.Settings.FirstOrDefault().AnswerValue
    //                                                               }).ToList();
    //    decimal? QSValues = 0;
    //    foreach (var QS in QuestionSetting)
    //    {
    //        QSValues += QS.Value;
    //    }

    //    decimal? AllPriceAllPM = 0;
    //    foreach (var item in lstProductModelSellFactor)
    //    {
    //        decimal? AllPrice = 0;
    //        AllPrice += item.Count * item.SellPrice;
    //        if (item.Off != 0)
    //        {
    //            if (item.OffTypeName == "%")
    //            {
    //                decimal? dVal = item.SellPrice * item.Count * (item.Off / 100);
    //                AllPrice -= Math.Round(dVal == null ? 0 : dVal.Value);
    //            }
    //            else if (item.OffTypeName.ToLower() == "num")
    //            {
    //                AllPrice -= item.Off;
    //            }
    //        }

    //        if (item.HasTaxAndToll == true)
    //        {

    //            decimal? dVal = AllPrice * (QSValues / 100);
    //            AllPrice += Math.Round(dVal == null ? 0 : dVal.Value);
    //        }
    //        AllPriceAllPM += AllPrice;
    //    }

    //    if (OffOnSellFactor != 0)
    //    {
    //        if (OffOnSellFactorTypeName == "%")
    //        {
    //            decimal? dVal = AllPriceAllPM * (OffOnSellFactor / 100);
    //            AllPriceAllPM -= Math.Round(dVal == null ? 0 : dVal.Value);
    //        }
    //        else if (OffOnSellFactorTypeName.ToLower() == "num")
    //        {
    //            AllPriceAllPM -= OffOnSellFactor;
    //        }
    //    }
    //    return AllPriceAllPM;
    //}
    public ResultDto<List<ResultGetAllSellFactorDto>> GetAllSellFactor(RequestGetAllSellFactorDto Request)
    { 
        int rowsCount = 0;
        var qrySellFactor = _context.SellFactors
                            //.Include(x => x.SellFactorPayingType).ThenInclude(x => x.BaseInfoTranslates)
                            //.Include(x => x.OffOnSellFactorType).ThenInclude(x => x.BaseInfoTranslates)
                            //.Include(x => x.Visitor).DefaultIfEmpty()
                            .OrderByDescending(x => x.InsertDateTime)
            .Select(p => new ResultGetAllSellFactorDto()
            {
                Count = p.AllCount,
                FinalPrice = p.AllPrice,
                FinalPriceInBaseCurrency = p.AllPriceInBaseCurrency,
                Code = p.Code,
                SellFactorId = p.ID,
                RecieptDate = p.RecieptDate,
                UserBuyerName = p.UserBuyer == null ? null : p.UserBuyer.FirstName + " " + p.UserBuyer.LastName,
                VisitorName = p.Visitor == null ? "" : p.Visitor.FirstName + " " + p.Visitor.LastName,
                SellFactorPayingType = p.SellFactorPayingType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                              p.SellFactorPayingType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name : p.SellFactorPayingType.Name,
                OffOnSellFactor = p.OffOnSellFactor,
                OffOnSellFactorInBaseCurrency = p.OffOnSellFactorInBaseCurrency,
                OffOnSellFactorTypeName = p.OffOnSellFactorType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).FirstOrDefault() != null ?
                                              p.OffOnSellFactorType.BaseInfoTranslates.Where(x => x.LanguageId == LanguageId).First().Name : p.OffOnSellFactorType.Name,
                OffOnSellFactorTypeBase = p.OffOnSellFactorType.Name,
                lstPMInSF = p.ProductModelSellFactors.Select(item => new ProductModelInSellFactorDto
                {
                    Count = item.Count,
                    ProductModelName = item.ProductModelStock.ProductModel.Name,
                }).ToList(),
                State = "",
                DocNum = "",
                Confirm = p.Confirm
                //FinalPrice = GetFinalPrice(p.ID, p.OffOnSellFactor, p.OffOnSellFactorType.Name),
                //Count = GetAllCount(p.ID),
                //ActiveCurrency = GetActiveCurrency(p.ID),
            }).AsQueryable();
        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        List<ResultGetAllSellFactorDto> lstSellFactor = new List<ResultGetAllSellFactorDto>();
        if (lstSellFactor != null)
        {
            if (strParameter.Contains("All") || strParameter[0] == "")
            {
                qrySellFactor = qrySellFactor.Where(x => x.Code.Contains(strSearchValue));
                lstSellFactor = qrySellFactor.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }
            else
            {
                foreach (var item in strParameter)
                {
                    switch (item.ToLower())
                    {
                        case "id":
                            {
                                qrySellFactor = qrySellFactor.Where(x => x.SellFactorId == Guid.Parse(strSearchValue));
                                break;
                            }
                        case "code":
                            {
                                qrySellFactor = qrySellFactor.Where(x => x.Code.Contains(strSearchValue));
                                break;
                            }

                        default:
                            break;
                    }
                }
                lstSellFactor = qrySellFactor.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
            }

            foreach (var item in lstSellFactor)
            {
                //item.FinalPrice = SellFactorOperations.GetFinalPrice(_context, item.SellFactorId, item.OffOnSellFactor, item.OffOnSellFactorTypeBase).FinalPriceWithOff;
                //item.Count = SellFactorOperations.GetAllCount(_context, item.SellFactorId);
                item.ActiveCurrency = GetActiveCurrency(item.SellFactorId, LanguageId);
            }
            string strMessage = ConstantKeys.ListMessageCorrectly; //"The list was returned correctly";
            return new ResultDto<List<ResultGetAllSellFactorDto>>()
            {
                Data = lstSellFactor,
                IsSuccess = true,
                Message = strMessage,
                ListCount = rowsCount
            };
        }
        else
        {
            string strMessage = ConstantKeys.ListErrorMessageOccurred; //"An error occurred while listing";
            return new ResultDto<List<ResultGetAllSellFactorDto>>()
            {
                Data = null,
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}