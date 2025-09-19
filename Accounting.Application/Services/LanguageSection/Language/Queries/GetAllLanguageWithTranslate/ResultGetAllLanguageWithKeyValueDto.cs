namespace Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageWithTranslate;

public class ResultGetAllLanguageWithKeyValueDto
{
    public string LanguageName { get; set; }
    public List<ResultGetAllKeyValueDto> LstKeyValue { get; set; }
}