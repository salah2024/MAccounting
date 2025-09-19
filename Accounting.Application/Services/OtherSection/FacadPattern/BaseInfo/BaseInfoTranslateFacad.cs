using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.DeleteBaseInfoTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.InsertBaseInfoTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Commands.UpdateBaseInfoTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Queries.GetAllBaseInfoTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTranslate.Queries.GetBaseInfoTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfo;
using Accounting.Application.Interface.ProductSection.BaseInfoTranslate.Queries.GetAllLanguageForBaseInfoTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Commands.DeleteBaseInfoTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Commands.InsertBaseInfoTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Commands.UpdateBaseInfoTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetAllBaseInfoTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetAllLanguageForBaseInfoTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTranslate.Queries.GetBaseInfoTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.BaseInfo;

public class BaseInfoTranslateFacad:IBaseInfoTranslateFacad
{
    private readonly IDataBaseContext _context;
    public BaseInfoTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllBaseInfoTranslateService _getAllBaseInfoTranslateService;
    public IGetAllBaseInfoTranslateService getAllBaseInfoTranslateService
    {
        get
        {
            return _getAllBaseInfoTranslateService = _getAllBaseInfoTranslateService ?? new GetAllBaseInfoTranslateService(_context);
        }
    }

    private IInsertBaseInfoTranslateService _insertBaseInfoTranslateService;
    public IInsertBaseInfoTranslateService insertBaseInfoTranslateService
    {
        get
        {
            return _insertBaseInfoTranslateService = _insertBaseInfoTranslateService ?? new InsertBaseInfoTranslateService(_context);
        }
    }

    private IGetBaseInfoTranslateWithIdService _getBaseInfoTranslateWithIdService;
    public IGetBaseInfoTranslateWithIdService getBaseInfoTranslateWithIdService
    {
        get
        {
            return _getBaseInfoTranslateWithIdService = _getBaseInfoTranslateWithIdService ?? new GetBaseInfoTranslateWithIdService(_context);
        }
    }

    private IUpdateBaseInfoTranslateService _updateBaseInfoTranslateService;
    public IUpdateBaseInfoTranslateService updateBaseInfoTranslateService
    {
        get
        {
            return _updateBaseInfoTranslateService = _updateBaseInfoTranslateService ?? new UpdateBaseInfoTranslateService(_context);
        }
    }

    private IDeleteBaseInfoTranslateService _deleteBaseInfoTranslateService;
    public IDeleteBaseInfoTranslateService deleteBaseInfoTranslateService
    {
        get
        {
            return _deleteBaseInfoTranslateService = _deleteBaseInfoTranslateService ?? new DeleteBaseInfoTranslateService(_context);
        }
    }

    private IGetAllLanguageForBaseInfoTranslateService _getAllLanguageForBaseInfoTranslateService;
    public IGetAllLanguageForBaseInfoTranslateService getAllLanguageForBaseInfoTranslateService
    {
        get
        {
            return _getAllLanguageForBaseInfoTranslateService = _getAllLanguageForBaseInfoTranslateService ?? new GetAllLanguageForBaseInfoTranslateService(_context);
        }
    }
}