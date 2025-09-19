namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAccountGroupForDetails;

public class ResultAccountGroupForDetailsDto
{
    public Guid NatureId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public string Color { get; set; }
    public string IsAlwaysText { get; set; }
    public string Description { get; set; }
}