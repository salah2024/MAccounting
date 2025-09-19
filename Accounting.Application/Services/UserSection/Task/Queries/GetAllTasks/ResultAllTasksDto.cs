namespace Accounting.Application.Services.UserSection.Task.Queries.GetAllTasks;

public class ResultAllTasksDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}