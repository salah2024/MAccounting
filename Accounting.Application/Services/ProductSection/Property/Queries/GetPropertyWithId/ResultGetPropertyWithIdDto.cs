namespace Accounting.Application.Services.ProductSection.Property.Queries.GetPropertyWithId;

public class ResultGetPropertyWithIdDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public List<SubPropertyForGetPropertyWithIdDto> lstSubProperties { get; set; }
}