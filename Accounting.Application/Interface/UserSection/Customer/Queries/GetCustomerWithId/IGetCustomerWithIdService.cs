using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerWithId;

public interface IGetCustomerWithIdService
{
    ResultDto<ResultGetCustomerWithIdDto> GetCustomerWithId(RequestGetCustomerWithIdDto Request);
}