using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.ConfirmCustomer;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.ConfirmCustomer;

public interface IConfirmCustomerIraqService
{
    Task<ResultDto> ConfirmCustomerIraqAsync(RequestConfirmCustomerIraqDto customerId);
}