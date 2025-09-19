namespace Accounting.Application.Services.ProductSection.BrandTranslate.Forms;

public class NewBrandTranslateFrm
{
    public Guid BrandId { get; set; }
    public Guid LanguageId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}