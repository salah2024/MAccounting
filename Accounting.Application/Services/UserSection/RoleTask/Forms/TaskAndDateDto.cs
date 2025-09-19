namespace Accounting.Application.Services.UserSection.RoleTask.Forms;

public class TaskAndDateDto
{
    public Guid TaskId { get; set; }
    public string FromDate { get; set; }
    public string ToDate { get; set; }
    public string DaysNum { get; set; }
}