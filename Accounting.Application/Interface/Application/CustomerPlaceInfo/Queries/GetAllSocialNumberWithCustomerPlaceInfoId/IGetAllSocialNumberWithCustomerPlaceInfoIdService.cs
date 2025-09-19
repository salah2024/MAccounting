using Accounting.Common.Dto;
using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoId;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllSocialNumberWithCustomerPlaceInfoId;
public interface IGetAllSocialNumberWithCustomerPlaceInfoIdService
{
    Task<ResultDto<List<ResultGetAllSocialNumberWithCustomerPlaceInfoIdDto>>> GetAllSocialNumberWithCustomerPlaceInfoId(
        RequestGetAllSocialNumberWithCustomerPlaceInfoIdDto request);
}
