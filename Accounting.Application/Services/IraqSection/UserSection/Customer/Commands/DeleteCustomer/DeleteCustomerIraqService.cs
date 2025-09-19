using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.DeleteCustomer;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomer;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerIraq;

public class DeleteCustomerIraqService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteCustomerIraqService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    public async Task<ResultDto> DeleteCustomerIraq(RequestDeleteCustomerIraqDto Request)
    {
        clsUserInfo? CurrentCustomerInfo = await _context.Users.FirstOrDefaultAsync(x => x.Id == Request.CustomerId);
        if (CurrentCustomerInfo != null)
        {
            bool blnHasSellFactor = await _context.SellFactors.AnyAsync(x => x.BuyerId == Request.CustomerId);
            if (blnHasSellFactor)
            {
                string strMessageHasSellFactor = "Can Not Delete This User, has SellFactor";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessageHasSellFactor,
                };
            }

            bool blnHasStorehouseReceipt = await _context.StoreHouseReceipts.AnyAsync(x => x.UserInfoId == Request.CustomerId);
            if (blnHasStorehouseReceipt)
            {
                string strMessageHasStorehouseReceipt = "Can Not Delete This User, has StorehouseReceipt";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessageHasStorehouseReceipt,
                };
            }

            bool blnHasDocument = await _context.DocumentDetailses.AnyAsync(x => x.UserInfoId == Request.CustomerId);
            if (blnHasDocument)
            {
                string strMessageHasDocument = "Can Not Delete This User, has Document";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessageHasDocument,
                };
            }

            CurrentCustomerInfo.IsDeleted = true;
            CurrentCustomerInfo.DeleterId = _userId;
            CurrentCustomerInfo.RemoveDateTime = _now;

            await _context.SaveChangesAsync();

            string strMessage = ConstantKeys.DeleteDoneSuccessfully; //"Delete was successful";
            return new ResultDto
            {
                IsSuccess = true,
                Message = strMessage,
            };
        }
        else
        {
            string strMessage = ConstantKeys.RecordNotFound; //"The record was not found";
            return new ResultDto
            {
                IsSuccess = false,
                Message = strMessage,
            };
        }
    }
}