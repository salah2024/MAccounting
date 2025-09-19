using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceMediaWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceMediaWithId;

public interface IGetCustomerPlaceMediaWithIdService
{
    ResultDto<ResultCustomerPlaceMediaWithIdDto> GetCustomerPlaceMediaWithId(RequestCustomerPlaceMediaWithIdDto Request);
}