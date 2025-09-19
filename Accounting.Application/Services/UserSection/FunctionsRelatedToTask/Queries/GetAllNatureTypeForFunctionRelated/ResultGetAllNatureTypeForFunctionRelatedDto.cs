namespace Accounting.Application.Services.UserSection.FunctionsRelatedToTask.Queries.GetAllNatureForFunctionRelated;

public class ResultGetAllNatureTypeForFunctionRelatedDto
{
    public Guid NatureId { get; set; }
    public string NatureName { get; set; }
    public int Order { get; set; }
}