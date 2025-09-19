using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactorReturn.Commands.DeleteSellFactorReturn;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.DeleteSellFactorReturn;

public class DeleteSellFactorReturnService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteSellFactorReturnService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public ResultDto DeleteSellFactorReturn(RequestDeleteSellFactorReturnDto request)
    {
        var result = _context.SellFactorReturns.FirstOrDefault(a => a.ID == request.SellFactorReturnId);
        if (result != null)
        {
            if (result.Confirm != null)
            {
                if (result.Confirm == true)
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "this sellfactor return is confirmed, can not delete it"
                    };
                }
            }
            result.IsDeleted = true;
            result.RemoveDateTime = _now;
            result.DeleterId = _userId;
            _context.SaveChanges();

            string strMessage = ConstantKeys.DeleteDoneSuccessfully;// "Delete was successful";
            return new ResultDto()
            {
                IsSuccess = true,
                Message = strMessage
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound;// "The record was not found";
            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}
