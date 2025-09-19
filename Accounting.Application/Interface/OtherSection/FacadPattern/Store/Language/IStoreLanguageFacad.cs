using Accounting.Application.Interface.Store.Language.Queries.StoreGetAllLanguages;
using Accounting.Application.Interface.Store.Language.Queries.StoreGetTranslateKeyWithLanguageName;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.Language;

public interface IStoreLanguageFacad
{
    IStoreGetTranslateKeyWithLanguageNameService storeGetTranslateKeyWithLanguageNameService { get; }
    IStoreGetAllLanguagesService storeGetAllLanguagesService { get; }
}