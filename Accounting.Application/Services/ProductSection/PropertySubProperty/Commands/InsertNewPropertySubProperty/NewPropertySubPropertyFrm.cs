namespace Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.InsertNewPropertySubProperty;

public class NewPropertySubPropertyFrm
{
    public Guid PropertyId { get; set; }
    public List<SubPropertyDto> lstSubPropertyIds { get; set; }
}