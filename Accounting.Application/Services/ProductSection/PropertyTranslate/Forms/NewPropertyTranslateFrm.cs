namespace Accounting.Application.Services.ProductSection.PropertyTranslate.Forms;

public class NewPropertyTranslateFrm
{
    public Guid PropertyId { get; set; }
    public Guid LanguageId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}