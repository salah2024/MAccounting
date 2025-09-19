using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactor;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactorTemp;

public class ConfirmSellFactorTempService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IConfirmSellFactorTempService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;

    public async Task<ResultDto<ResultConfirmSellFactorTempDto>> ConfirmSellFactorTemp(RequestConfirmSellFactorTempDto reqFrm)
    {
        clsSellFactor? sellFactor = await _context.SellFactors.FirstOrDefaultAsync(x => x.ID == reqFrm.SellFactorId);
        if (sellFactor != null)
        {
            bool blnCheckHasPM = _context.ProductModelStockSellFactors.Any(x => x.SellFactorId == sellFactor.ID);
            if (!blnCheckHasPM)
            {
                return new ResultDto<ResultConfirmSellFactorTempDto>()
                {
                    Data = null,
                    IsSuccess = false,
                    Message = "this factor don't have any ProductModel"
                };
            }
            sellFactor.Confirm = true;
        }
        else
        {
            return new ResultDto<ResultConfirmSellFactorTempDto>()
            {
                Data = null,
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound
            };
        }
        ///چون محصول قبلا در فاکتور خرید درج و تایید شده است در نتیجه نیازی به بررسی استوک نمیباشد، چون قطعا محصول مد نظر در استوک درج شده است
        List<clsProductModelStockSellFactor> lstPMStockSF = await _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == reqFrm.SellFactorId).ToListAsync();
        List<Guid> lstPMStockSFStockIds = lstPMStockSF.Select(x => x.ProductModelStockId).ToList();
        List<clsProductModelStock> lstPMStocks = await _context.ProductModelStocks.Where(x => lstPMStockSFStockIds.Contains(x.ID)).ToListAsync();

        foreach (var PMStock in lstPMStocks)
        {
            List<clsProductModelStockHistory> lstPMStockHistory = await _context.ProductModelStockHistories.Where(x => x.ProductModelStockId == PMStock.ID && x.Confirm == true).ToListAsync();
            long lngBuy = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Buy).Sum(x => x.Count);
            long lngSell = lstPMStockHistory.Where(x => x.Type == ProductModelStockBuySellType.Sell).Sum(x => x.Count);

            foreach (var PMStockSF in lstPMStockSF)
            {
                bool blnCheckIsExistInHistory = lstPMStockHistory.Any(x => x.SourceId == PMStockSF.ID);
                if (!blnCheckIsExistInHistory)
                {
                    lngSell += PMStockSF.Count;
                    clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
                    {
                        ProductModelStockId = PMStock.ID,
                        Type = ProductModelStockBuySellType.Sell,
                        Count = PMStockSF.Count,
                        Confirm = true,
                        SourceId = PMStockSF.ID,
                        InsertDateTime = _now,
                        CreatorId = _userId
                    };
                    _context.ProductModelStockHistories.Add(productModelStockHistory);
                }
            }
            long AllExistCount = lngBuy - lngSell;
            PMStock.StockCount = AllExistCount;
            PMStock.UpdaterId = _userId;
            PMStock.UpdateDateTime = _now;
            ////تعداد موجودی انبار کمتر از تعداد درخواستی می باشد
            if (AllExistCount < 0)
            {
                //بررسی اینکه امکان فروش منفی وجود دارد یا خیر؟
                //در صورت امکان وجود فروش منفی فاکتور با تعداد منفی ثبت میشود،
                //تعداد محصولات ناموجود در پیش فاکتوری برای بعد بایستی ثبت گردد
                bool? blnAnswerValue = null;
                clsSetting? setting = await _context.Settings.SingleOrDefaultAsync(x => x.QuestionSetting.Abbreviation.ToUpper() == "NegativeSell".ToUpper());
                if (setting != null)
                {
                    blnAnswerValue = setting.AnswerBool;
                }
                bool blnAnswerValue1 = blnAnswerValue != null ? blnAnswerValue.Value : false;
                if (!blnAnswerValue1)
                {
                    return new ResultDto<ResultConfirmSellFactorTempDto>
                    {
                        IsSuccess = false,
                        Message = ConstantKeys.CountGreaterThanExist //"Count of request product greater than exist in Storehouse"
                    };
                }
            }
        }
        _context.SaveChanges();

        string strMessage = ConstantKeys.ConfirmIsSuccess;// "Confirm is successful";
        return new ResultDto<ResultConfirmSellFactorTempDto>()
        {
            Data = new ResultConfirmSellFactorTempDto
            {
                sellFactorId = sellFactor.ID
            },
            IsSuccess = true,
            Message = strMessage
        };
    }
}