using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetPlaceNameWithCustomerPlaceId;

public interface IGetPlaceNameWithCustomerPlaceIdService
{
    Task<ResultDto<string>> GetPlaceNameWithCustomerPlaceIdAsync(Guid customerPlaceId);
}