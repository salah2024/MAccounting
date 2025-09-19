using Accounting.Application.Services.CustomerSection.Customer.Queries.GetAllCustomers;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetAllCustomer;

public interface IGetAllCustomerService
{
    ResultDto<List<ResultAllCustomersDto>> GetAllCustomer(RequestGetAllCustomersDto Request);
}