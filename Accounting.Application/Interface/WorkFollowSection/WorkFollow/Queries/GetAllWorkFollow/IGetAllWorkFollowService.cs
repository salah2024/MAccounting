using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollow;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollow;

public interface IGetAllWorkFollowService
{
    ResultDto<List<ResultGetAllWorkFollowDto>> GetAllWorkFollow(RequestGetAllWorkFollowDto Request);
}