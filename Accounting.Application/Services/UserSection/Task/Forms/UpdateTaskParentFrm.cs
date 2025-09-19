namespace Accounting.Application.Services.UserSection.Task.Commands.Forms;

public class UpdateTaskParentFrm
{
    public Guid TaskId { get; set; }
    public Guid ParentId { get; set; }
}