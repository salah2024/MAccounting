namespace Accounting.Application.Services.UserSection.Task.Commands.UpdateTaskParent;

public class RequestCheckValidParentIdForUpdateTask
{
    public Guid TaskId { get; set; }
    public Guid ParentId { get; set; }

}