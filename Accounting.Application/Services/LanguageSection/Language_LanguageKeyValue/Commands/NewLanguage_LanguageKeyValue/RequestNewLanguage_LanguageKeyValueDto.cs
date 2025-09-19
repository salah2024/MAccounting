namespace Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Commands.NewLanguage_LanguageKeyValue;



public class RequestNewLanguage_LanguageKeyValueDto
{
    public Guid LanguageKeyValueId { get; set; }
    public Guid LanguageId { get; set; }
    public string Equal { get; set; }
}