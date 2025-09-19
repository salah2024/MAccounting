namespace Accounting.Application.Services.UserSection.RoleTask.Queries.GetRoleTaskForLoad;

public class ResultAllRoleTasksForLoadDto
{
    public Guid TaskId { get; set; }
    public ResultAllRoleTasksDateForLoadDto resultAllRoleTasksDateForLoadDto { get; set; }
}