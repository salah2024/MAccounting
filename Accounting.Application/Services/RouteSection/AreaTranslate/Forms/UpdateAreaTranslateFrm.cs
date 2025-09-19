namespace Accounting.Application.Services.RouteSection.AreaTranslate.Forms;

public class UpdateAreaTranslateFrm
{
    public Guid AreaTranslateId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Guid LanguageId { get; set; }
}