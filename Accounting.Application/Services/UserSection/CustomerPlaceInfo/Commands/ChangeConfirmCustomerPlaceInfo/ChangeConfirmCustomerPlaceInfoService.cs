using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.PlaceManagement;

namespace Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;

public class ChangeConfirmCustomerPlaceInfoService(IDataBaseContext context, IDateTimeService dateTime) : IChangeConfirmCustomerPlaceInfoService
{
    private IDataBaseContext _context = context;
    private IDateTimeService _dateTime = dateTime;

    public async Task<ResultDto> ChangeConfirmCustomerPlaceInfo(RequestChangeConfirmCustomerPlaceInfoDto request)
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