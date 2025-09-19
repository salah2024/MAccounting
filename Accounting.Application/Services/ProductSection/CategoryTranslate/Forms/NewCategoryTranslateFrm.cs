namespace Accounting.Application.Services.ProductSection.CategoryTranslate.Forms;

public class NewCategoryTranslateFrm
{
    public Guid CategoryId { get; set; }
    public Guid LanguageId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}