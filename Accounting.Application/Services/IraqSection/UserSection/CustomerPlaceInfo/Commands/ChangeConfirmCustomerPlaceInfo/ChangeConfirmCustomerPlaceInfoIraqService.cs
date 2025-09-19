using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ChangeConfirmCustomerPlaceInfo;
using Accounting.Common.Constants;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ChangeConfirmCustomerPlaceInfoIraq;

public class ChangeConfirmCustomerPlaceInfoIraqService(IDataBaseContext context, IDateTimeService dateTime) : IChangeConfirmCustomerPlaceInfoIraqService
{
    private IDataBaseContext _context = context;
    private IDateTimeService _dateTime = dateTime;

    public async Task<ResultDto> ChangeConfirmCustomerPlaceInfoIraq(RequestChangeConfirmCustomerPlaceInfoIraqDto request)
    {
        var resultDto = new ResultDto();
        var customerPlaceInfo = _context.CustomerPlaceInfo.FirstOrDefault(x => x.ID == request.CustomerPlaceInfoId);
        if (customerPlaceInfo == null)
        {
            resultDto.Message = ConstantKeys.CustomerPlaceInfoNotFound; 
            return resultDto;
        }
        customerPlaceInfo.Confirm = request.IsConfirm;
        customerPlaceInfo.ConfirmTime = _dateTime.GetDateTimeNow();
        await _context.SaveChangesAsync();
        resultDto.IsSuccess = true;
        resultDto.Message = ConstantKeys.ConfirmIsSuccess;
        return resultDto;
    }
}