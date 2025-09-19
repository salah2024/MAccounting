using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetCustomerPlaceInfoWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.GetCustomerPlaceInfoWithId;

public interface IGetCustomerPlaceInfoWithIdService
{
    public ResultDto<ResultCustomerPlaceInfoDto> GetCustomerPlaceInfoWithId(RequestCustomerPlaceInfoDto Request);
}