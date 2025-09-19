namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetAllAccountGroup;

public class ResultGetAllAccountGroupDto
{
    public Guid AccountGroupId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public string Color { get; set; }
    public string Description { get; set; }
    public string TypeText { get; set; }
    public string NatureText { get; set; }
        
}