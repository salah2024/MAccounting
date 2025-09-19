using Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetDefaultValueWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetDefaultValueWithId;

public interface IGetDefaultValueWithIdService
{
    ResultDto<ResultDefaultValueDto> GetDefaultValueWithId(RequestDefaultValueDto Request);

}