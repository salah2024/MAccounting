namespace Accounting.Application.Services.ProductSection.ProductTranslate.Forms;

public class NewProductTranslateFrm
{
    public Guid ProductId { get; set; }
    public Guid LanguageId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}