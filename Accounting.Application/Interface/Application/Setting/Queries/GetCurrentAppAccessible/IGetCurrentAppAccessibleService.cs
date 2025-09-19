using Accounting.Application.Services.Application.Setting.Queries.GetCurrentAppAccessible;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Setting.Queries.GetCurrentAppAccessible;

public interface IGetCurrentAppAccessibleService
{
    ResultDto<ResultGetCurrentAppAccessibleDto> GetCurrentAppAccessibleDto();
}