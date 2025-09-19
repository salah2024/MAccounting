using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllUsersWithRoleIdForWorkFollow;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllUsersWithRoleIdForWorkFollow;

public interface IGetAllUsersWithRoleIdForWorkFollowService
{
    ResultDto<List<ResultAllUsersForWorkFollowDto>>
        GetAllUsersWithRoleIdForWorkFollow(RequestGetAllUsersWithRolesForWorkFollowDto Request);
}