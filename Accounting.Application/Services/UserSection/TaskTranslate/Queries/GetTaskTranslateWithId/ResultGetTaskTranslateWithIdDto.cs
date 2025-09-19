namespace Accounting.Application.Services.UserSection.TaskTranslate.Queries.GetTaskTranslateWithId;

public class ResultGetTaskTranslateWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}