namespace Accounting.Application.Services.ProductSection.ProductTranslate.Forms;

public class UpdateProductTranslateFrm
{
    public Guid ProductTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}