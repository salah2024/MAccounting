using Accounting.Application.Services.BaseInfoSection.DefaultValue.Queries.GetDefaultValueForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.DefaultValue.Queries.GetDefaultValueForDetails;

public interface IGetDefaultValueForDetailsService
{
    ResultDto<ResultDefaultValueForDetailsDto> GetDefaultValueForDetails(RequestDefaultValueForDetailsDto Request);
}