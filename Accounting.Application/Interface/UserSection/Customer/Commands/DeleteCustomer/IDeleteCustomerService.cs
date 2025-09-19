using Accounting.Application.Services.UserSection.Customer.Commands.DeleteCustomer;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.DeleteCustomer;

public interface IDeleteCustomerService
{
    Task<ResultDto> DeleteCustomer(RequestDeleteCustomerDto Request);
}