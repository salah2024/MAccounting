using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetOwnershipTypeForCustomerPlace;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetOwnershipTypeForCustomerPlace;

public interface IGetOwnershipTypeForCustomerPlaceService
{
    ResultDto<List<ResultOwnershipTypeForCustomerPlaceDto>> GetOwnershipTypeForCustomerPlace();
}