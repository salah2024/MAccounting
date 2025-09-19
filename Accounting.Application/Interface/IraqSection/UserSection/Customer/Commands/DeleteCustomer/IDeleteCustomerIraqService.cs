using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomer;
using Accounting.Application.Services.UserSection.Customer.Commands.DeleteCustomer;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.DeleteCustomer;

public interface IDeleteCustomerIraqService
{
    Task<ResultDto> DeleteCustomerIraq(RequestDeleteCustomerIraqDto Request);
}