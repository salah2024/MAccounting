namespace Accounting.Application.Services.UserSection.RoleTask.Commands.InsertRoleTasks;

public class RequestRoleTaskDto
{
    public Guid RoleId { get; set; }
    public List<Guid> lstTaskId { get; set; }
}