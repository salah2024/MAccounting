using Accounting.Application.Services.Application.Customer.Queries.GetAllCustomerWithCustomerId;

namespace Accounting.Application.Interface.Application.Customer.Queries.GetAllCustomerWithCustomerId;

public interface IGetAllCustomerWithCustomerIdService
{
    ResultIdsDto<List<ResultGetAllCustomerWithCustomerIdDto>> GetAllCustomerWithCustomerId(List<RequestGetAllCustomerWithCustomerIdDto> request);
}