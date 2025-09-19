using Accounting.Application.Services.Application.Users.Queries.GetAllProvinceCityWithVisitorId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Users.Queries.GetAllProvinceCityWithVisitorId;

public interface IGetAllProvinceCityWithVisitorIdService
{
    ResultDto<List<ResultGetAllProvinceCityWithVisitorIdDto>> GetAllProvinceCityWithVisitorId(RequestGetAllProvinceCityWithVisitorIdDto request);
}