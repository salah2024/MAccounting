using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.ProductModelSellFactor.Commands.DeleteProductModelSellFactor;
using Accounting.Application.Services.Common.ChangeCurrency;
using Accounting.Application.Services.SellFactorSection.SellFactor.Common;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsCurrencyEnum;

namespace Accounting.Application.Services.SellFactorSection.ProductModelSellFactor.Commands.DeleteProductModelSellFactor;

public class DeleteProductModelSellFactorService(IDataBaseContext context) : IDeleteProductModelSellFactorService
{
    private IDataBaseContext _context = context;
    private bool? blnAnswerBool = context.Settings.Include(x => x.QuestionSetting).First(x => x.QuestionSetting.Abbreviation.ToUpper() == "TCFAD").AnswerBool;

    public async Task<ResultDto> DeleteProductModelSellFactor(RequestDeleteProductModelSellFactorDto request)
    {
        var result = await _context.ProductModelStockSellFactors.FirstOrDefaultAsync(c => c.ID == request.ProductModelSellFactorId);
        if (result != null)
        {
            clsSellFactor? currentSellFactor = await _context.SellFactors.Include(x => x.OffOnSellFactorType).Include(x => x.OffTypeSellFactorOnCircular)
                                                                   .Include(x => x.SellFactorOtherCurrencies).ThenInclude(x => x.CurrencyType)
                                                                   .Where(x => x.ID == result.SellFactorId).FirstOrDefaultAsync();
            if (currentSellFactor != null)
            {

                if (currentSellFactor.Confirm == true)
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "this factor has confirmed, can not delete it"
                    };
                }

                result.IsDeleted = true;
                result.RemoveDateTime = DateTime.Now;
                await _context.SaveChangesAsync();

                #region IsDoneCurrencyRound
                CurrencyEnum enumFromCurrency = CurrencyEnum.Rial;
                CurrencyEnum enumToCurrency = CurrencyEnum.Rial;

                Guid CurrentCurrencyId = ConstantKeys.CurrentSystemCurrency;
                clsBaseInfo BaseInfo1 =
                    await _context.BaseInfos.Include(x => x.BaseInfoTranslates).SingleAsync(x => x.ID == CurrentCurrencyId);
                string FromCurrency = BaseInfo1.Name;
                string ToCurrency = "";

                //در صورنی که ارز ریال باشد بایستی مبالغ رند گردند، در غیر اینصورت نیازی به رند نمودن مبالغ نمیباشد
                bool blnIsDoneCurrencyRound = false;
                bool blnIsDoneCurrencyChanged = false;

                if (FromCurrency.ToLower() == "rial")
                {
                    blnIsDoneCurrencyRound = true;
                }

                string currentCurrencyName = "";
                clsSellFactorOtherCurrency? sellFactorOtherCurrency = currentSellFactor.SellFactorOtherCurrencies.FirstOrDefault();
                if (sellFactorOtherCurrency != null)
                {
                    currentCurrencyName = sellFactorOtherCurrency.CurrencyType.Name;
                    ToCurrency = sellFactorOtherCurrency.CurrencyType.Name;
                    blnIsDoneCurrencyChanged = true;

                    if (currentCurrencyName.ToLower() != "rial")
                    {
                        blnIsDoneCurrencyRound = false;
                    }
                    else if (currentCurrencyName.ToLower() == "rial")
                    {
                        blnIsDoneCurrencyRound = true;
                    }
                }
                else
                {
                    if (FromCurrency.ToLower() != "rial")
                    {
                        blnIsDoneCurrencyRound = false;
                    }
                    else if (FromCurrency.ToLower() == "rial")
                    {
                        blnIsDoneCurrencyRound = true;
                    }
                }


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

                clsCurrencyConversionRate? currencyConversionRate = null;

                #endregion


                decimal? AllFinalPrice = 0;
                long AllCount = 0;
                AllFinalPrice = SellFactorOperations.GetFinalPrice(_context, result.SellFactorId,
                    currentSellFactor.OffOnSellFactor, currentSellFactor.OffOnSellFactorType.Name, currentSellFactor.OffOnSellFactor,
                    currentSellFactor.OffTypeSellFactorOnCircular?.Name, blnAnswerBool, blnIsDoneCurrencyRound).FinalPriceWithOff;
                AllCount = SellFactorOperations.GetAllCount(_context, result.SellFactorId);
                currentSellFactor.AllPrice = AllFinalPrice;
                currentSellFactor.AllCount = AllCount;

                if (blnIsDoneCurrencyChanged)
                {
                    currencyConversionRate = await _context.CurrencyConversionRates.FirstOrDefaultAsync(x => x.IsActive == true && x.FromCurrency == enumFromCurrency && x.ToCurrency == enumToCurrency);
                    if (currencyConversionRate != null)
                    {
                        decimal AllFinalPriceInBaseCurrency = clsChangeToCurrencyBase.Change(currencyConversionRate, AllFinalPrice);
                        currentSellFactor.AllPriceInBaseCurrency = AllFinalPriceInBaseCurrency;
                    }
                }
            }

            await _context.SaveChangesAsync();

            string strMessage = ConstantKeys.DeleteDoneSuccessfully; //"Delete was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage//حذف با موفقیت انجام شد
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound; //"The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage//رکورد یافت نشد
            };
        }
    }
}