using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeWithId;

public interface IGetBaseInfoTypeWithIdService
{
    ResultDto<ResultBaseInfoTypeDto> GetBaseInfoTypeWithId(RequestBaseInfoTypeDto Request);
}