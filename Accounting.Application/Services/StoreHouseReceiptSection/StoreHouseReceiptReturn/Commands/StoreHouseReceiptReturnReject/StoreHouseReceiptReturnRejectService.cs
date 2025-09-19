using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnReject;
using Accounting.Application.Services.DateTimeSection;
using Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnReject;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.AspNetCore.Http;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnReject;

public class StoreHouseReceiptReturnRejectService(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IStoreHouseReceiptReturnRejectService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    public ResultDto StoreHouseReceiptReturnReject(RequestStoreHouseReceiptReturnRejectDto reqFrm)
    {
        clsStoreHouseReceiptReturn? StoreHouseReceiptReturn = _context.StoreHouseReceiptReturns.FirstOrDefault(x => x.ID == reqFrm.StoreHouseReceiptReturnId);
        if (StoreHouseReceiptReturn != null)
        {
            ///برگشت از خرید رد میشود
            StoreHouseReceiptReturn.Confirm = false;
            StoreHouseReceiptReturn.UpdateDateTime = _now;
            StoreHouseReceiptReturn.UpdaterId = _userId;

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
