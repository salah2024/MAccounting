namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllTasksForFunctionRelated;

public class ResultGetAllTasksForFunctionRelatedDto
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}