namespace Accounting.Application.Services.ProductSection.BrandTranslate.Forms;

public class UpdateBrandTranslateFrm
{
    public Guid BrandTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}