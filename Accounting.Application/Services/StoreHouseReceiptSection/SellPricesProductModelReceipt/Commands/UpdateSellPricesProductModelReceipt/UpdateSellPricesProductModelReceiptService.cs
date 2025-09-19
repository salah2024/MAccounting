using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.UpdateSellPricesProductModelReceipt;
using Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Forms;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.UpdateSellPricesProductModelReceipt;



public class UpdateSellPricesProductModelReceiptService : IUpdateSellPricesProductModelReceiptService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public UpdateSellPricesProductModelReceiptService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateSellPricesProductModelReceipt(SellPricesProductModelReceiptFrm reqFrm, ResultGetTokenDto resultGetTokenDto)
    {
        Guid gCurrentUserId = Guid.Parse(resultGetTokenDto.UserId);
        //clsUserInfo currentUser = _context.Users.Where(x => x.Id == gCurrentUserId).FirstOrDefault();
        var result = _context.SellPricesProductModelStocks.FirstOrDefault(c => c.ID == reqFrm.SellPricesProductModelReceiptId);
        if (result != null)
        {
            bool blnCheck = _context.SellPricesProductModelStocks.Any(x => x.ID != reqFrm.SellPricesProductModelReceiptId &&
                                                                           x.RangesSellPriceId == reqFrm.RangesSellPriceId && x.CoPrCiId == reqFrm.CountryProvinceCityId
                                                                           && x.RouteId == reqFrm.RouteId && x.AreaId == reqFrm.AreaId);
            if (blnCheck)
            {
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = "the sales price range is repeated"
                };
            }

            result.CurrencyTypeId = reqFrm.CurrencyTypeId;
            result.RangesSellPriceId = reqFrm.RangesSellPriceId;
            result.Price = reqFrm.Price;
            result.CoPrCiId = reqFrm.CountryProvinceCityId;
            result.RouteId = reqFrm.RouteId;
            result.AreaId = reqFrm.AreaId;
            result.UpdateDateTime = DateTime.Now;
            result.UpdaterId = gCurrentUserId;
            _context.SaveChanges();

            string strMessage = "Update was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            string strMessage = "The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}