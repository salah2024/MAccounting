using Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllRoleForWorkFollow;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.WorkFollowSection.WorkFollow.Queries.GetAllRoleForWorkFollow;

public interface IGetAllRoleForWorkFollowService
{
    ResultDto<List<ResultAllRolesForWorkFollowDto>> GetAllRoleForWorkFollow();
}