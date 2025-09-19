using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.DeleteStoreHouseReceiptReturn;
using Accounting.Application.Services.DateTimeSection;
using Accounting.Application.Services.SellFactorSection.SellFactorReturn.Commands.DeleteSellFactorReturn;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Microsoft.AspNetCore.Http;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.DeleteStoreHouseReceiptReturn;

public class DeleteStoreHouseReceiptReturnService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IDeleteStoreHouseReceiptReturnService
{
    private readonly IDataBaseContext _context = context;
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    public ResultDto DeleteStoreHouseReceiptReturn(RequestDeleteStoreHouseReceiptReturnDto request)
    {
        var result = _context.StoreHouseReceiptReturns.FirstOrDefault(a => a.ID == request.StoreHouseReceiptReturnId);
        if (result != null)
        {
            if (result.Confirm != null)
            {
                if (result.Confirm == true)
                {
                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = "this StoreHouseReceipt return is confirmed, can not delete it"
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