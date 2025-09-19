namespace Accounting.Application.Services.ProductSection.ProductModelTranslate.Forms;

public class NewProductModelTranslateFrm
{
    public Guid ProductModelId { get; set; }
    public Guid LanguageId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string KeyWord { get; set; }
}