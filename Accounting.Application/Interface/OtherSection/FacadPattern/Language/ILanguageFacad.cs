using Accounting.Application.Interface.LanguageSection.Language.Commands.DeleteLanguage;
using Accounting.Application.Interface.LanguageSection.Language.Commands.InsertNewLanguage;
using Accounting.Application.Interface.LanguageSection.Language.Commands.UpdateLanguage;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguage;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageForCombo;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageWithTranslate;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageForDetails;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetlanguageWithId;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Language;

public interface ILanguageFacad
{
    IInsertNewLanguageService insertNewLanguageService { get; }
    IGetAllLanguageService getAllLanguageService { get; }
    IGetLanguageWithLanguageIdService getLanguageWithLanguageIdService { get; }
    IGetAllLanguageForComboService getAllLanguageForComboService { get; }
    IDeleteLanguageService deleteLanguageService { get; }
    IUpdateLanguageService updateLanguageService { get; }
    IGetAllLanguageWithTranslateService getAllLanguageWithTranslateService { get; }
    IGetAllLanguageForDetailsService getAllLanguageForDetailsService { get; }

}