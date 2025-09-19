using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ChangeConfirmCustomerPlaceInfo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.CustomerPlaceInfo.Commands.ChangeConfirmCustomerPlaceInfo;

public interface IChangeConfirmCustomerPlaceInfoIraqService
{
    Task<ResultDto> ChangeConfirmCustomerPlaceInfoIraq(RequestChangeConfirmCustomerPlaceInfoIraqDto request);
}