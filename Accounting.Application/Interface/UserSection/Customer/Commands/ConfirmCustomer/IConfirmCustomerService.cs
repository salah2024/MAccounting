using Accounting.Application.Services.UserSection.Customer.Commands.ConfirmCustomer;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.ConfirmCustomer;

public interface IConfirmCustomerService
{
    Task<ResultDto> ConfirmCustomerAsync(RequestConfirmCustomerDto customerId);
}