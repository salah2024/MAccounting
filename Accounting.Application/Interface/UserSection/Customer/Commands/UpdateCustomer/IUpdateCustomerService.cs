using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.UpdateCustomer;

public interface IUpdateCustomerService
{
    ResultDto UpdateCustomer(CustomerUpdateFrm request);
}