namespace Accounting.Application.Services.ProductSection.Property.Queries.GetAllPropertyWithSubProperties;

public class ResultGetAllPropertyWithSubPropertiesDto
{
    public Guid PropertyId { get; set; }
    public string PropertyName { get; set; }
    public string PropertyDescription { get; set; }
    public List<SubPropertyForGetAllPropertyWithSubPropertiesDto> lstSubProperties { get; set; }
}