namespace Accounting.Application.Services.ProductSection.Property.Forms.InsertNewProperty;

public class NewPropertyFrm
{
    public string Name { get; set; }
    public string Description { get; set; }
    public List<SubPropertiesForInsertPropertyDto> lstSubProperties { get; set; }
}