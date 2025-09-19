namespace Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Forms;

public class UpdateStorehouseTranslateFrm
{
    public Guid StorehouseTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}