using Accounting.Application.Services.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.CustomerPlaceInfo.Queries.GetAllCustomerPlaceInfo;

public interface IGetAllCustomerPlaceInfoService
{
    public ResultDto<List<ResultGetAllCustomerPlaceInfoDto>> GetAllCustomerPlace(RequestGetAllCustomerPlaceInfoDto Request);
}