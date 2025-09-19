using Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Commands.ActiveDeActiveCustomer;

public interface IActiveDeActiveCustomerIraqService
{
    ResultDto ActiveDeActiveCustomerIraq(ActiveDeActiveCustomerIraqFrm request);
}