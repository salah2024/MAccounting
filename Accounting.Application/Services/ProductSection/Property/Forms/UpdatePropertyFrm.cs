namespace Accounting.Application.Services.ProductSection.Property.Forms.UpdateProperty;

public class UpdatePropertyFrm
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public List<SubPropertiesForUpdatePropertyDto> lstSubProperties { get; set; }
}