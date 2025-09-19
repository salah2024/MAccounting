namespace Accounting.Application.Services.ProductSection.Property.Queries.GetPropertyForDetails;

public class ResultPropertyForDetailsDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public List<SubPropertyForGetPropertyDetailsDto> lstSubProperties { get; set; }
}