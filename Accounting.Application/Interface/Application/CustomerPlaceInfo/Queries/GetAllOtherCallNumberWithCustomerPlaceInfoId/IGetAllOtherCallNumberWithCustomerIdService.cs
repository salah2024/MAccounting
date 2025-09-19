using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllOtherCallNumberWithCustomerPlaceInfoId;

public interface IGetAllOtherCallNumberWithCustomerPlaceInfoIdService
{
    Task<ResultDto<List<ResultGetAllOtherCallNumberWithCustomerPlaceInfoIdDto>>> GetAllOtherCallNumberWithCustomerPlaceInfoId(
        RequestGetAllOtherCallNumberWithCustomerPlaceInfoIdDto lstRequest);
}