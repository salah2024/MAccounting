namespace Accounting.Application.Services.ProductSection.MenuTranslate.Forms;

public class UpdateMenuTranslateFrm
{
    public Guid MenuTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}