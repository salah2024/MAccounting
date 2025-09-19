using Accounting.Common.Dto;
using Accounting.Application.Services.UserSection.Customer.Queries.GetCustomerTempWithId;

namespace Accounting.Application.Interface.UserSection.Customer.Queries.GetCustomerTempWithId;

public interface IGetCustomerTempWithIdService
{
    ResultDto<ResultGetCustomerTempWithIdDto> GetCustomerTempWithId(RequestGetCustomerTempWithIdDto Request);
}