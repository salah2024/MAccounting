using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.UpdateCustomer;

public interface IUpdateCustomerIraqService
{
    ResultDto UpdateCustomerIraq(CustomerUpdateIraqFrm request);
}