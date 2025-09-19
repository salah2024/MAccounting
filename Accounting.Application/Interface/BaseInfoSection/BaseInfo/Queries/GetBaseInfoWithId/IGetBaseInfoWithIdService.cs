using Accounting.Application.Services.BaseInfoSection.BaseInfo.Queries.GetBaseInfoWithId;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfo.Queries.GetBaseInfoWithId;

public interface IGetBaseInfoWithIdService
{
    ResultDto<ResultBaseInfoDto> GetBaseInfoWithId(RequestBaseInfoDto Request, ResultGetTokenDto resultGetTokenDto);
}