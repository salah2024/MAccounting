using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.DeleteSellPricesProductModelReceipt;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.StoreHouseReceiptSection.SellPricesProductModelReceipt.Commands.DeleteSellPricesProductModelReceipt;



public class DeleteSellPricesProductModelReceiptService : IDeleteSellPricesProductModelReceiptService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteSellPricesProductModelReceiptService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteSellPricesProductModelReceipt(RequestDeleteSellPricesProductModelReceiptDto request, ResultGetTokenDto resultGetTokenDto)
    {
        Guid gCurrentUserId = Guid.Parse(resultGetTokenDto.UserId);
        clsUserInfo currentUser = _context.Users.Where(x => x.Id == gCurrentUserId).FirstOrDefault();
        var result = _context.SellPricesProductModelStocks.FirstOrDefault(c => c.ID == request.SellPricesProductModelReceiptId);
        if (result != null)
        {
            result.IsDeleted = true;
            result.RemoveDateTime = DateTime.Now;
            result.DeleterId = currentUser.Id;
            _context.SaveChanges();

            string strMessage = "Delete was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage//حذف با موفقیت انجام شد
            };
        }
        else
        {
            string strMessage = "The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage//رکورد یافت نشد
            };
        }
    }
}