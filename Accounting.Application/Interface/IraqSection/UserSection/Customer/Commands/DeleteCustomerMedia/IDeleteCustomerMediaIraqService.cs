using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.DeleteCustomerMedia;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.DeleteCustomerMedia;

public interface IDeleteCustomerMediaIraqService
{
    ResultDto DeleteCustomerMediaIraq(RequestDeleteCustomerMediaIraqDto request);
}