using Accounting.Application.Services.UserSection.Customer.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Commands.ActiveDeActiveCustomer;

public interface IActiveDeActiveCustomerService
{
    ResultDto ActiveDeActiveCustomer(ActiveDeActiveCustomerFrm request);
}