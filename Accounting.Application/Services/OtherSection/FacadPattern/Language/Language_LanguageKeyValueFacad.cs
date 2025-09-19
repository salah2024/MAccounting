using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Commands.NewLanguage_LanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Commands.UpdateLanguage_LanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualAll;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Commands.NewLanguage_LanguageKeyValue;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualAll;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Commands.UpdateLanguage_LanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithLanguageId;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithLanguageName;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithLanguageName;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithLanguageId;
using Accounting.Application.Interface.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithId;
using Accounting.Application.Services.LanguageSection.Language_LanguageKeyValue.Queries.GetLanguageAndLanguageKeyValueEqualWithId;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.Language;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Language;

public class Language_LanguageKeyValueFacad : ILanguage_LanguageKeyValueFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public Language_LanguageKeyValueFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IInsertNewLanguage_LanguageKeyValueService _insertNewLanguage_LanguageKeyValueService;
    public IInsertNewLanguage_LanguageKeyValueService insertNewLanguage_LanguageKeyValueService
    {
        get
        {
            return _insertNewLanguage_LanguageKeyValueService = _insertNewLanguage_LanguageKeyValueService ?? new InsertNewLanguage_LanguageKeyValueService(_context, _appLogService);
        }
    }

    private IGetLanguageAndLanguageKeyValueEqualAllService _getLanguageAndLanguageKeyValueEqualAllService;
    public IGetLanguageAndLanguageKeyValueEqualAllService getLanguageAndLanguageKeyValueEqualAllService
    {
        get
        {
            return _getLanguageAndLanguageKeyValueEqualAllService = _getLanguageAndLanguageKeyValueEqualAllService ?? new GetLanguageAndLanguageKeyValueEqualAllService(_context);
        }
    }

    private IGetLanguageAndLanguageKeyValueEqualWithLanguageIdService _getLanguageAndLanguageKeyValueEqualWithLanguageIdService;
    public IGetLanguageAndLanguageKeyValueEqualWithLanguageIdService getLanguageAndLanguageKeyValueEqualWithLanguageIdService
    {
        get
        {
            return _getLanguageAndLanguageKeyValueEqualWithLanguageIdService = _getLanguageAndLanguageKeyValueEqualWithLanguageIdService ?? new GetLanguageAndLanguageKeyValueEqualWithLanguageIdService(_context);
        }
    }
    private IGetLanguageAndLanguageKeyValueEqualWithLanguageNameService _getLanguageAndLanguageKeyValueEqualWithLanguageNameService;
    public IGetLanguageAndLanguageKeyValueEqualWithLanguageNameService getLanguageAndLanguageKeyValueEqualWithLanguageNameService
    {
        get
        {
            return _getLanguageAndLanguageKeyValueEqualWithLanguageNameService = _getLanguageAndLanguageKeyValueEqualWithLanguageNameService ?? new GetLanguageAndLanguageKeyValueEqualWithLanguageNameService(_context);
        }
    }

    private IUpdateLanguage_LanguageKeyValueService _updateLanguage_languageKeyValueService;
    public IUpdateLanguage_LanguageKeyValueService updateLanguage_languageKeyValueService
    {
        get
        {
            return _updateLanguage_languageKeyValueService = _updateLanguage_languageKeyValueService ?? new UpdateLanguage_LanguageKeyValueService(_context);
        }
    }

    private IGetLanguageAndLanguageKeyValueEqualWithIdService _getLanguageAndLanguageKeyValueEqualWithIdService;
    public IGetLanguageAndLanguageKeyValueEqualWithIdService getLanguageAndLanguageKeyValueEqualWithIdService
    {
        get
        {
            return _getLanguageAndLanguageKeyValueEqualWithIdService ??
                   new GetLanguageAndLanguageKeyValueEqualWithIdService(_context);
        }
    }
}