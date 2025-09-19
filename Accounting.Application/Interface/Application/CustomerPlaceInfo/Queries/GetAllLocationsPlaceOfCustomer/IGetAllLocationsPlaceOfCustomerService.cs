using Accounting.Application.Services.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomer;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.CustomerPlaceInfo.Queries.GetAllLocationsPlaceOfCustomer;

public interface IGetAllLocationsPlaceOfCustomerService
{
    Task<ResultDto<List<ResultGetAllLocationsPlaceOfCustomerDto>>> GetAllLocationsPlaceOfCustomerAsync(RequestGetAllLocationsPlaceOfCustomerDto request);
}