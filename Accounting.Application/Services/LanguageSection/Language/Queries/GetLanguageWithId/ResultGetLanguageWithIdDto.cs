namespace Accounting.Application.Services.LanguageSection.Language.Queries.GetLanguageWithId;

public class ResultGetLanguageWithIdDto
{
    public Guid LanguageId { get; set; }
    public string LanguageName { get; set; }
    public string Description { get; set; }
}