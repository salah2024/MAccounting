using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerMediaWithId;

public interface IGetCustomerMediaWithIdService
{
    ResultDto<ResultCustomerMediaWithIdDto> GetCustomerMediaWithId(RequestCustomerMediaWithIdDto Request);
}