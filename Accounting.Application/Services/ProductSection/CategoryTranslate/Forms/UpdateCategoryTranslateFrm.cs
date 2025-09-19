namespace Accounting.Application.Services.ProductSection.CategoryTranslate.Forms;

public class UpdateCategoryTranslateFrm
{
    public Guid CategoryTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}