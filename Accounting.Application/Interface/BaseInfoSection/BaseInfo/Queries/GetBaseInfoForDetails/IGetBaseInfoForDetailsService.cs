using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetBaseInfoForDetails;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetBaseInfoForDetails;

public interface IGetBaseInfoForDetailsService
{
    ResultDto<ResultBaseInfoForDetailsDto> GetBaseInfoForDetails(RequestBaseInfoForDetailsDto Request, ResultGetTokenDto resultGetTokenDto);
}