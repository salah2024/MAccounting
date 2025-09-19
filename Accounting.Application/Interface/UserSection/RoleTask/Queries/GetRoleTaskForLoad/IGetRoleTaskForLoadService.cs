using Accounting.Application.Services.UserSection.RoleTask.Queries.GetRoleTaskForLoad;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.RoleTask.Queries.GetRoleTaskForLoad;

public interface IGetRoleTaskForLoadService
{
    public ResultDto<List<ResultAllRoleTasksForLoadDto>> GetRoleTaskForLoad(RequestAllRoleTasksForLoadDto request);
}