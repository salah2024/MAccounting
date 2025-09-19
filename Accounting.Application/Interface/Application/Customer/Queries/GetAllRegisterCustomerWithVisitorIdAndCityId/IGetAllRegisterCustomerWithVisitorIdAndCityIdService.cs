using Accounting.Application.Services.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Customer.Queries.GetAllRegisterCustomerWithVisitorIdAndCityId;

public interface IGetAllRegisterCustomerWithVisitorIdAndCityIdService
{
    ResultDto<List<ResultGetAllRegisterCustomerWithVisitorIdAndCityIdDto>> GetAllRegisterCustomerWithVisitorIdAndCityId(
        RequestGetAllRegisterCustomerWithVisitorIdAndCityIdDto request);
}