namespace Accounting.Application.Services.Store.Language.Queries.StoreGetTranslateKeyWithLanguageName;

public class RequestGetTranslateKeyWithLanguageNameDto
{
    public string ToLang { get; set; }
    public List<string> lstKeys { get; set; }
}