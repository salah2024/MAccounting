namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupWithId;

public class ResultAccountGroupWithIdDto
{
    public string Name { get; set; }
    public string Code { get; set; }
    public string Color { get; set; }
    public string Description { get; set; }
    public Guid Nature { get; set; }
    public bool IsAlways { get; set; }
}