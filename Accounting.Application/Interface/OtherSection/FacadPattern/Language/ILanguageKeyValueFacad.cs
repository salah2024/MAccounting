using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.DeleteLanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.InsertNewLanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.UpdateLanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueForDetails;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueWithId;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValueForCombo;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Language;

public interface ILanguageKeyValueFacad
{
    IInsertNewLanguageKeyValueService insertNewLanguageKeyValueService { get; }
    IGetAllLanguageKeyValueService getAllLanguageKeyValueService { get; }
    IDeleteLanguageKeyValueService deleteLanguageKeyValueService { get; }
    IUpdateLanguageKeyValueService updateLanguageKeyValueService { get; }
    IGetLanguageKeyValueForDetailsService getLanguageKeyValueForDetailsService { get; }
    IGetLanguageKeyValueWithIdService getLanguageKeyValueWithIdService { get; }
    IGetAllLanguageKeyValueForComboService getAllLanguageKeyValueForComboService { get; }
}