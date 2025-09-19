namespace Accounting.Application.Services.UserSection.RoleTask.Queries.GetRoleTaskForLoad;

public class ResultAllRoleTasksDateForLoadDto
{
    public string DaysNum { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public Guid RoleTaskId { get; set; }
    public bool IsDeleted { get; set; }
}