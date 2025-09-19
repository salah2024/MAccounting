using Accounting.Application.Services.Application.Setting.Queries.GetCurrentAppVersion;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Setting.Queries.GetCurrentAppVersion;

public interface IGetCurrentAppVersionService
{
    ResultDto<ResultGetCurrentAppVersionDto> GetCurrentAppVersion();
}