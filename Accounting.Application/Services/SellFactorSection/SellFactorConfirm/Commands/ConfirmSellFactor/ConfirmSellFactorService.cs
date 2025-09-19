using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorConfirm.Commands;
using Accounting.Application.Interface.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactor;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.SellFactor;
using Accounting.Domain.Entities.Setting;
using Microsoft.AspNetCore.Http;
using static Accounting.Domain.Entities.Commons.Enums.clsFactorEnum;

namespace Accounting.Application.Services.SellFactorSection.SellFactorConfirm.Commands.ConfirmSellFactor;

public class ConfirmSellFactorService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IConfirmSellFactorService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;

    public ResultDto ConfirmSellFactor(RequestConfirmSellFactorDto reqFrm)
    {
        ///موقع تایید فاکتور فیلد 
        ///Confirm
        ///در جریان کار تایید میگردد، دیگر نیازی به تغییر این فیلد در این قسمت نمیباشد

        ///چون محصول قبلا در فاکتور خرید درج و تایید شده است در نتیجه نیازی به بررسی استوک نمیباشد، چون قطعا محصول مد نظر در استوک درج شده است
        List<clsProductModelStockSellFactor> lstPMStockSF = _context.ProductModelStockSellFactors.Where(x => x.SellFactorId == reqFrm.SellFactorId).ToList();
        List<Guid> lstPMStockSFStockIds = lstPMStockSF.Select(x => x.ProductModelStockId).ToList();
        List<clsProductModelStock> lstPMStocks = _context.ProductModelStocks.Where(x => lstPMStockSFStockIds.Contains(x.ID)).ToList();

        //List<Guid> lstProductModelIds = lstPMStockSF.Select(x => x.ProductModelStockId).ToList();

        //List<clsProductModelStock> lstPMS = _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties).Where(x => lstProductModelIds.Contains(x.ProductModelId)).ToList();

        foreach (var PMStock in lstPMStocks)
        {
            List<clsProductModelStockHistory> lstPMStockHistory = _context.ProductModelStockHistories.Where(x => x.ProductModelStockId == PMStock.ID && x.Confirm == true).ToList();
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
                clsSetting? setting = _context.Settings.SingleOrDefault(x => x.QuestionSetting.Abbreviation.ToUpper() == "NegativeSell".ToUpper());
                if (setting != null)
                {
                    blnAnswerValue = setting.AnswerBool;
                }
                bool blnAnswerValue1 = blnAnswerValue != null ? blnAnswerValue.Value : false;
                if (!blnAnswerValue1)
                {
                    return new ResultDto
                    {
                        IsSuccess = false,
                        Message = ConstantKeys.CountGreaterThanExist //"Count of request product greater than exist in Storehouse"
                    };
                }
            }
        }


        //var ProductModelInSellFactor = _context.ProductModelStockSellFactors
        //    .Include(x => x.SellFactor).Where(x => x.SellFactorId == reqFrm.SellFactorId).Select(PMSF => new ProductModelSellFactorDto
        //    {
        //        ProductModelStockId = PMSF.ProductModelStockId,
        //        ProductModelPrice = PMSF.SellPrice,
        //        SellCount = PMSF.Count,
        //        //ProductDate = PMSF.ProductionDate,
        //        //ExpireDate = PMSF.ExpireDate,
        //        //StorehouseId = PMSF.StorehouseId,
        //        //lstPropertySubPropertyIds = PMSF.ProductModelSellFactorPropertySubProperties.Select(x => x.PropertySubPropertyId).ToList(),
        //    }).ToList();

        //var lstProductModelStocks = _context.ProductModelStocks.Include(x => x.ProductModelStockPropertySubProperties).ToList();
        //foreach (var item in ProductModelInSellFactor)
        //{
        //    Guid productModelStockId = new Guid();
        //    foreach (var PMS in lstProductModelStocks)
        //    {
        //        if (PMS.ID == item.ProductModelStockId)
        //            //&&
        //            //PMS.ProductDate == item.ProductDate &&
        //            //PMS.ExpireDate == item.ExpireDate &&
        //            //PMS.StorehouseId == item.StorehouseId &&
        //            //checkPropertySubProperty(PMS.ProductModelStockPropertySubProperties, item.lstPropertySubPropertyIds))
        //        {
        //            productModelStockId = PMS.ID;
        //            PMS.StockCount -= item.SellCount;
        //            clsProductModelStockHistory productModelStockHistory = new clsProductModelStockHistory
        //            {
        //                ProductModelStockId = productModelStockId,
        //                Count = item.SellCount,
        //                Confirm = true,
        //                Type = 2
        //            };
        //            _context.ProductModelStockHistories.Add(productModelStockHistory);
        //            break;
        //        }
        //    }
        //}
        _context.SaveChanges();
        string strMessage = ConstantKeys.ConfirmIsSuccess;// "Confirm is successful";
        return new ResultDto()
        {
            IsSuccess = true,
            Message = strMessage
        };
    }
}