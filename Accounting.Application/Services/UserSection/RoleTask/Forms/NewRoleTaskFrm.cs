namespace Accounting.Application.Services.UserSection.RoleTask.Forms;

public class NewRoleTaskFrm
{
    public Guid RoleId { get; set; }
    public List<TaskAndDateDto> lstTasksAndDates { get; set; }

    public List<RoleTaskFunctionsRelatedToTaskAndDateDto> lstRoleTaskFunctionsRelatedToTaskAndDates { get; set; }
}

public class RoleTaskFunctionsRelatedToTaskAndDateDto
{
    public Guid RoleTaskId{ get; set; }
    public Guid FunctionRelatedToTaskId{ get; set; }
    public string FromDate { get; set; }
    public string ToDate { get; set; }
    public string DaysNum { get; set; }
}