using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.DeleteLanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.InsertNewLanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Commands.UpdateLanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValue;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValueForCombo;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueForDetails;
using Accounting.Application.Interface.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueWithId;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Commands.DeleteLanguageKeyValue;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Commands.InsertNewLanguageKeyValue;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Commands.UpdateLanguageKeyValue;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValue;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValueForDetails;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetLanguageKeyValueWithId;
using Accounting.Application.Services.LanguageSection.LanguageKeyValue.Queries.GetAllLanguageKeyValueForCombo;
using DbLogger.Core.Application;
using Accounting.Application.Interface.OtherSection.FacadPattern.Language;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Language;

public class LanguageKeyValueFacad : ILanguageKeyValueFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public LanguageKeyValueFacad(IDataBaseContext conetxt, IAppLogService appLogService)
    {
        _context = conetxt;
        _appLogService = appLogService;
    }
    private IInsertNewLanguageKeyValueService _insertNewLanguageKeyValueService;
    public IInsertNewLanguageKeyValueService insertNewLanguageKeyValueService
    {
        get
        {
            return _insertNewLanguageKeyValueService = _insertNewLanguageKeyValueService ?? new InsertNewLanguageKeyValueService(_context);
        }
    }

    private IGetAllLanguageKeyValueService _getAllLanguageKeyValueService;
    public IGetAllLanguageKeyValueService getAllLanguageKeyValueService
    {
        get
        {
            return _getAllLanguageKeyValueService = _getAllLanguageKeyValueService ?? new GetAllLanguageKeyValueService(_context);
        }
    }
    private IDeleteLanguageKeyValueService _deleteLanguageKeyValueService;
    public IDeleteLanguageKeyValueService deleteLanguageKeyValueService
    {
        get
        {
            return _deleteLanguageKeyValueService ?? new DeleteLanguageKeyValueService(_context);
        }
    }
    private IUpdateLanguageKeyValueService _updateLanguageKeyValueService;
    public IUpdateLanguageKeyValueService updateLanguageKeyValueService
    {
        get
        {
            return _updateLanguageKeyValueService ?? new UpdateLanguageKeyValueService(_context);
        }
    }

    private IGetLanguageKeyValueForDetailsService _getLanguageKeyValueForDetailsService;
    public IGetLanguageKeyValueForDetailsService getLanguageKeyValueForDetailsService
    {
        get
        {
            return _getLanguageKeyValueForDetailsService ?? new GetLanguageKeyValueForDetailsService(_context);
        }
    }

    private IGetLanguageKeyValueWithIdService _getLanguageKeyValueWithIdService;
    public IGetLanguageKeyValueWithIdService getLanguageKeyValueWithIdService
    {
        get
        {
            return _getLanguageKeyValueWithIdService ?? new GetLanguageKeyValueWithIdService(_context);
        }
    }

    private IGetAllLanguageKeyValueForComboService _getAllLanguageKeyValueForComboService;
    public IGetAllLanguageKeyValueForComboService getAllLanguageKeyValueForComboService
    {
        get
        {
            return _getAllLanguageKeyValueForComboService ?? new GetAllLanguageKeyValueForComboService(_context);
        }
    }
}