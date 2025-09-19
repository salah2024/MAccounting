using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnConfirm;
using Accounting.Application.Services.Common.StorehouseReceiptReturnAutoDocumenting;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Common.IdentityToolkit;
using Accounting.Domain.Entities.StoreHouseReceipt;
using AutoMapper;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceiptReturn.Commands.StoreHouseReceiptReturnConfirm;

public class StoreHouseReceiptReturnConfirmService(IDataBaseContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IStoreHouseReceiptReturnConfirmService
{
    private IDataBaseContext _context = context;
    private readonly DateTime _now = dateTimeService.GetDateTimeNow();
    private readonly Guid _userId = httpContextAccessor.HttpContext.GetLoggedInUserId();
    private readonly IMapper _mapper = mapper;
    public ResultDto StoreHouseReceiptReturnConfirm(RequestStoreHouseReceiptReturnConfirmDto reqFrm)
    {
        clsStoreHouseReceiptReturn? storeHouseReceiptReturn = _context.StoreHouseReceiptReturns.FirstOrDefault(x => x.ID == reqFrm.StoreHouseReceiptReturnId);
        if (storeHouseReceiptReturn != null)
        {
            ///برگشت از خرید تایید میشود
            storeHouseReceiptReturn.Confirm = true;
            ///سند زده میشود
            StorehouseReceiptReturnAutoDocumentingService2.StorehouseReceiptReturnAutoDocumenting(_context, mapper, reqFrm.StoreHouseReceiptReturnId, _userId, _now);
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