using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetAllBaseInfo;

public interface IGetAllBaseInfoService
{
    ResultDto<List<ResultGetAllBaseInfoDto>> GetAllBaseInfo(RequestGetAllBaseInfoDto Request);
}