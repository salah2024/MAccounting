namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetFunctionsRelatedToTaskWithId;

public class ResultGetFunctionsRelatedToTaskWithIdDto
{
    public Guid ToolsOnFormId { get; set; }
    public string FunctionName { get; set; }
    public string Description { get; set; }
}