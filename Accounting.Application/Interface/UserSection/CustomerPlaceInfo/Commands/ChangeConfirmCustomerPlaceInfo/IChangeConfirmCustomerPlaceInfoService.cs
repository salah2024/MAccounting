using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;

public interface IChangeConfirmCustomerPlaceInfoService
{
    Task<ResultDto> ChangeConfirmCustomerPlaceInfo(RequestChangeConfirmCustomerPlaceInfoDto request);
}