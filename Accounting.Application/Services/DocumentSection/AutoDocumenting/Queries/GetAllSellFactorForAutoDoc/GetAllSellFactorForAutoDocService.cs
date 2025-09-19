using Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllSellFactorForAutoDoc;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.SellFactorSection.SellFactor.Common;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetAllStoreHouseReceipt;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.Pagination;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllSellFactorForAutoDoc;

public class GetAllSellFactorForAutoDocService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) : IGetAllSellFactorForAutoDocService
{
    private IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private bool? blnAnswerBool = context.Settings.Include(x => x.QuestionSetting).Single(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;
    private Guid LanguageId = httpContextAccessor.HttpContext!=null? httpContextAccessor.HttpContext.GetUserLanguageIdFromToken():new Guid();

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
    public ResultDto<List<ResultGetAllSellFactorForAutoDocDto>> GetAllSellFactorForAutoDoc(RequestGetAllSellFactorForAutoDocDto Request)
    {
        int rowsCount = 0;
        var qrySellFactor = _context.SellFactors.Where(x => x.Confirm == true).Select(x => new ResultGetAllSellFactorForAutoDocDto
        {
            SellFactorId = x.ID,
            Code = x.Code,
            BuyerName = x.UserBuyer!=null? x.UserBuyer.FirstName + " " + x.UserBuyer.LastName:"",
            BuyerId = x.BuyerId,
            RecieptDate = x.RecieptDate,
            OffOnSellFactor = x.OffOnSellFactor,
            OffOnSellFactorTypeName = x.OffOnSellFactorType.Name,
            OffSellFactorOnCircular = x.OffSellFactorOnCircular,
            OffTypeSellFactorOnCircularName = x.OffTypeSellFactorOnCircular.Name,
            AllPrice=x.AllPrice,
        }).AsQueryable();
        if (Request.UserId != null)
            qrySellFactor = qrySellFactor.Where(x => x.BuyerId == Request.UserId);

        List<ResultGetAllSellFactorForAutoDocDto> lstAllSellFactors = new List<ResultGetAllSellFactorForAutoDocDto>();

        string[] strParameter = Request.parameterAndSearchValue.Parameters.Split(",");
        string strSearchValue = Request.parameterAndSearchValue.SearchValue;
        if (strParameter.Length == 0)
        {
            lstAllSellFactors = lstAllSellFactors.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        }
        else if (strParameter.Contains("All"))
        {
            qrySellFactor = qrySellFactor.Where(x => x.Code.Contains(strSearchValue) || x.BuyerName.Contains(strSearchValue));
            lstAllSellFactors = qrySellFactor.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        }
        else
        {
            foreach (var item in strParameter)
            {
                switch (item.ToLower())
                {
                    case "code":
                        {
                            qrySellFactor = qrySellFactor.Where(x => x.Code.Contains(strSearchValue));
                            break;
                        }
                    case "buyername":
                        {
                            qrySellFactor = qrySellFactor.Where(x => x.BuyerName.Contains(strSearchValue));
                            break;
                        }
                    default:
                        break;
                }
            }
            lstAllSellFactors = qrySellFactor.ToPaged(Request.Page, Request.PageSize, out rowsCount).ToList();
        }

        foreach (var item in lstAllSellFactors)
        {
            item.FinalPrice = item.AllPrice;
                
                //SellFactorOperations.GetFinalPrice(_context, item.SellFactorId, item.OffOnSellFactor,
                //item.OffOnSellFactorTypeName, item.OffSellFactorOnCircular, item.OffTypeSellFactorOnCircularName, blnAnswerBool).FinalPriceWithOff;
            item.ActiveCurrency = GetActiveCurrency(item.SellFactorId, LanguageId);
        }

        return new ResultDto<List<ResultGetAllSellFactorForAutoDocDto>>()
        {
            IsSuccess = true,
            Data = lstAllSellFactors,
            ListCount = rowsCount,
            Message = ConstantKeys.ListMessageCorrectly //"the list was return correctly"
        };
    }
}
