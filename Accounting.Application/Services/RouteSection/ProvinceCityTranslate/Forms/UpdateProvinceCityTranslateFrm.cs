namespace Accounting.Application.Services.RouteSection.ProvinceCityTranslate.Forms;

public class UpdateProvinceCityTranslateFrm
{
    public Guid ProvinceCityTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}