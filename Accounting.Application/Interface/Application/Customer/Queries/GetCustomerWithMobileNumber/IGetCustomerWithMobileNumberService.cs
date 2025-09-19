using Accounting.Application.Services.Application.Customer.Queries.GetCustomerWithMobileNumber;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Customer.Queries.GetCustomerWithMobileNumber;

public interface IGetCustomerWithMobileNumberService
{
    Task<ResultDto<ResultGetCustomerWithMobileNumberDto>> GetCustomerWithMobileNumber(RequestGetCustomerWithMobileNumberDto request);
}