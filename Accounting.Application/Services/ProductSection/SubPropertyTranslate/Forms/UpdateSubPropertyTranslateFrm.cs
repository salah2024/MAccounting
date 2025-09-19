namespace Accounting.Application.Services.ProductSection.SubPropertyTranslate.Forms;

public class UpdateSubPropertyTranslateFrm
{
    public Guid SubPropertyTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}