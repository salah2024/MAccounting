using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Language;
using Accounting.Application.Interface.Store.Language.Queries.StoreGetAllLanguages;
using Accounting.Application.Interface.Store.Language.Queries.StoreGetTranslateKeyWithLanguageName;
using Accounting.Application.Services.Store.Language.Queries.StoreGetAllLanguages;
using Accounting.Application.Services.Store.Language.Queries.StoreGetTranslateKeyWithLanguageName;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.Language;

public class StoreLanguageFacad : IStoreLanguageFacad
{
    private readonly IDataBaseContext _context;
    public StoreLanguageFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IStoreGetTranslateKeyWithLanguageNameService _storeGetTranslateKeyWithLanguageNameService;
    public IStoreGetTranslateKeyWithLanguageNameService storeGetTranslateKeyWithLanguageNameService
    {
        get
        {
            return _storeGetTranslateKeyWithLanguageNameService = _storeGetTranslateKeyWithLanguageNameService ?? new StoreGetTranslateKeyWithLanguageNameService(_context);
        }
    }

    private IStoreGetAllLanguagesService _storeGetAllLanguagesService;
    public IStoreGetAllLanguagesService storeGetAllLanguagesService
    {
        get
        {
            return _storeGetAllLanguagesService = _storeGetAllLanguagesService ?? new StoreGetAllLanguagesService(_context);
        }
    }
}