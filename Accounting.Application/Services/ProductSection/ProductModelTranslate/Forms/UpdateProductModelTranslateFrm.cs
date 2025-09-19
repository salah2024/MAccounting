namespace Accounting.Application.Services.ProductSection.ProductModelTranslate.Forms;

public class UpdateProductModelTranslateFrm
{
    public Guid ProductModelTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string KeyWord { get; set; }
    public Guid LanguageId { get; set; }
}