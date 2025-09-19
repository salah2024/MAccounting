using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetWorkFollowWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetWorkFollowWithId;

public interface IGetWorkFollowWithIdService
{
    ResultDto<ResultWorkFollowWithIdDto> GetWorkFollowWithId(RequestWorkFollowWithIdDto Request);
}