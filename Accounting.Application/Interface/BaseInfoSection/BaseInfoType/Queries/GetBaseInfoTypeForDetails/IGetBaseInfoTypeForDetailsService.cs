using Accounting.Application.Services.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.BaseInfoSection.BaseInfoType.Queries.GetBaseInfoTypeForDetails;

public interface IGetBaseInfoTypeForDetailsService
{
    ResultDto<ResultBaseInfoTypeForDetailsDto> GetBaseInfoTypeForDetails(RequestBaseInfoTypeForDetailsDto Request, string LangId);
}