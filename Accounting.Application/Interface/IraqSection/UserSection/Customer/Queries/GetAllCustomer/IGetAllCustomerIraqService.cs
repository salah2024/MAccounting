using Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers;
using Accounting.Application.Services.IraqSection.UserSection.Customer.Queries.GetAllCustomers;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.IraqSection.UserSection.Customer.Queries.GetAllCustomer;

public interface IGetAllCustomerIraqService
{
    ResultDto<List<ResultAllCustomersIraqDto>> GetAllCustomerIraq(RequestGetAllCustomersIraqDto Request);
}