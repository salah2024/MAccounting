using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;
using Accounting.Application.Services.Common.SellFactorReturnAutoDocumenting;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.SellFactor;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.SellFactorReturnConfirm;

public class SellFactorReturnConfirmService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : ISellFactorReturnConfirmService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    public ResultDto SellFactorReturnConfirm(RequestSellFactorReturnConfirmDto reqFrm)
    {
        clsSellFactorReturn? sellFactorReturn = _context.SellFactorReturns.FirstOrDefault(x => x.ID == reqFrm.SellFactorReturnId);
        if (sellFactorReturn != null)
        {
            ///برگشت از فروش تایید میشود
            sellFactorReturn.Confirm = true;
            ///سند زده میشود
            SellFactorReturnAutoDocumentingService2.SellFactorAutoDocumenting(_context, reqFrm.SellFactorReturnId, _userId, _now);
            _context.SaveChanges();

            string strMessage = ConstantKeys.ConfirmIsSuccess;// "Confirm is successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            return new ResultDto()
            {
                IsSuccess = false,
                Message = ConstantKeys.RecordNotFound
            };
        }
    }
}
