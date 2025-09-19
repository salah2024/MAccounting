using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.Language.Commands.DeleteLanguage;
using Accounting.Application.Interface.LanguageSection.Language.Commands.InsertNewLanguage;
using Accounting.Application.Interface.LanguageSection.Language.Commands.UpdateLanguage;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguage;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageForCombo;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageWithTranslate;
using Accounting.Application.Services.LanguageSection.Language.Commands.DeleteLanguage;
using Accounting.Application.Services.LanguageSection.Language.Commands.InsertNewLanguage;
using Accounting.Application.Services.LanguageSection.Language.Commands.UpdateLanguage;
using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguage;
using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageForCombo;
using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageWithTranslate;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetAllLanguageForDetails;
using Accounting.Application.Services.LanguageSection.Language.Queries.GetAllLanguageForDetails;
using Accounting.Application.Interface.LanguageSection.Language.Queries.GetlanguageWithId;
using Accounting.Application.Services.LanguageSection.Language.Queries.GetLanguageWithId;
using Accounting.Application.Interface.OtherSection.FacadPattern.Language;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Language;

public class LanguageFacad : ILanguageFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public LanguageFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IInsertNewLanguageService _insertNewLanguageService;
    public IInsertNewLanguageService insertNewLanguageService
    {
        get
        {
            return _insertNewLanguageService = _insertNewLanguageService ?? new InsertNewLanguageService(_context);
        }
    }

    private IGetAllLanguageService _getAllLanguageService;
    public IGetAllLanguageService getAllLanguageService
    {
        get
        {
            return _getAllLanguageService = _getAllLanguageService ?? new GetAllLanguageService(_context);
        }
    }

    private IGetLanguageWithLanguageIdService _getLanguageWithLanguageIdService;
    public IGetLanguageWithLanguageIdService getLanguageWithLanguageIdService
    {
        get
        {
            return _getLanguageWithLanguageIdService = _getLanguageWithLanguageIdService ?? new GetLanguageWithLanguageIdService(_context);
        }
    }

    private IGetAllLanguageForComboService _getAllLanguageForComboService;
    public IGetAllLanguageForComboService getAllLanguageForComboService
    {
        get
        {
            return _getAllLanguageForComboService = _getAllLanguageForComboService ?? new GetAllLanguageForComboService(_context, _appLogService);
        }
    }
    private IDeleteLanguageService _deleteLanguageService;
    public IDeleteLanguageService deleteLanguageService
    {
        get
        {
            return _deleteLanguageService = _deleteLanguageService ?? new DeleteLanguageService(_context);
        }
    }
    private IUpdateLanguageService _updateLanguageService;
    public IUpdateLanguageService updateLanguageService
    {
        get
        {
            return _updateLanguageService ?? new UpdateLanguageService(_context);
        }
    }

    private IGetAllLanguageWithTranslateService _getAllLanguageWithTranslateService;
    public IGetAllLanguageWithTranslateService getAllLanguageWithTranslateService
    {
        get
        {
            return _getAllLanguageWithTranslateService ?? new GetAllLanguageWithTranslateService(_context);
        }
    }
    private IGetAllLanguageForDetailsService _getAllLanguageForDetailsService;
    public IGetAllLanguageForDetailsService getAllLanguageForDetailsService
    {
        get
        {
            return _getAllLanguageForDetailsService ?? new GetAllLanguageForDetailsService(_context,_appLogService);
        }
    }

}