using Accounting.Application.Services.Application.Users.Queries.GetAllSocialNumberWithUserId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Application.Users.Queries.GetAllSocialNumberWithUserId;

public interface IGetAllSocialNumberWithUserIdService
{
    ResultDto<List<ResultGetAllSocialNumberWithUserIdDto>> GetAllSocialNumberWithUserId(List<RequestGetAllSocialNumberWithUserIdDto> lstRequest);
}