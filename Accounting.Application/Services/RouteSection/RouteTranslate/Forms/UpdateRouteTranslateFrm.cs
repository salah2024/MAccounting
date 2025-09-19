namespace Accounting.Application.Services.RouteSection.RouteTranslate.Forms;

public class UpdateRouteTranslateFrm
{
    public Guid RouteTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}