using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfoWithCustomerId;
using Accounting.Application.Services.Application.Pwa.CustomerPlace.Queries.GetCustomerPlaceWithCustomerPlaceId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerId;

public interface IGetFullNameCustomerWithCustomerIdService
{
    Task<ResultDto<string>> GetFullNameCustomerWithCustomerIdAsync(Guid customerId);
}