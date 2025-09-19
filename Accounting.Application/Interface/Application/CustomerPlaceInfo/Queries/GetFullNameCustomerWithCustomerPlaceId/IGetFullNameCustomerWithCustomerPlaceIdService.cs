using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetFullNameCustomerWithCustomerPlaceId;

public interface IGetFullNameCustomerWithCustomerPlaceIdService
{
    Task<ResultDto<string>> GetFullNameCustomerWithCustomerPlaceIdAsync(Guid customerPlaceId);
}