namespace Accounting.Application.Services.ProductSection.PropertyTranslate.Forms;

public class UpdatePropertyTranslateFrm
{
    public Guid PropertyTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}