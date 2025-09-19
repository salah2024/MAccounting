using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.Visitor.Commands.DeleteVisitor;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.Visitor.Commands.DeleteVisitor;

public class DeleteVisitorService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteVisitorService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid? _userId = httpContextAccessor.HttpContext != null ? httpContextAccessor.HttpContext.GetLoggedInUserId() : null;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();

    public async Task<ResultDto> DeleteVisitor(RequestDeleteVisitorDto Request)
    {
        clsUserInfo? CurrentVisitorInfo = await _context.Users.FirstOrDefaultAsync(x => x.Id == Request.VisitorId);
        if (CurrentVisitorInfo != null)
        {
            bool blnHasSellFactor = await _context.SellFactors.AnyAsync(x => x.BuyerId == Request.VisitorId);
            if (blnHasSellFactor)
            {
                string strMessageHasSellFactor = "Can Not Delete This User, has SellFactor";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessageHasSellFactor,
                };
            }

            bool blnHasStorehouseReceipt = await _context.StoreHouseReceipts.AnyAsync(x => x.UserInfoId == Request.VisitorId);
            if (blnHasStorehouseReceipt)
            {
                string strMessageHasStorehouseReceipt = "Can Not Delete This User, has StorehouseReceipt";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessageHasStorehouseReceipt,
                };
            }

            bool blnHasDocument = await _context.DocumentDetailses.AnyAsync(x => x.UserInfoId == Request.VisitorId);
            if (blnHasDocument)
            {
                string strMessageHasDocument = "Can Not Delete This User, has Document";
                return new ResultDto
                {
                    IsSuccess = false,
                    Message = strMessageHasDocument,
                };
            }

            CurrentVisitorInfo.DeleterId = _userId;
            CurrentVisitorInfo.IsDeleted = true;
            CurrentVisitorInfo.RemoveDateTime = _now;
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