using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Commands.DeleteBaseInfoTypeTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Commands.InsertBaseInfoTypeTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Commands.UpdateBaseInfoTypeTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetAllBaseInfoTypeTranslate;
using Accounting.Application.Interface.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetBaseInfoTypeTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.BaseInfoType;
using Accounting.Application.Interface.ProductSection.BaseInfoTypeTranslate.Queries.GetAllLanguageForBaseInfoTypeTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Commands.DeleteBaseInfoTypeTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Commands.InsertBaseInfoTypeTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Commands.UpdateBaseInfoTypeTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetAllBaseInfoTypeTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetAllLanguageForBaseInfoTypeTranslate;
using Accounting.Application.Services.BaseInfoSection.BaseInfoTypeTranslate.Queries.GetBaseInfoTypeTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.BaseInfo;

public class BaseInfoTypeTranslateFacad:IBaseInfoTypeTranslateFacad
{
    private readonly IDataBaseContext _context;
    public BaseInfoTypeTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllBaseInfoTypeTranslateService _getAllBaseInfoTypeTranslateService;
    public IGetAllBaseInfoTypeTranslateService getAllBaseInfoTypeTranslateService
    {
        get
        {
            return _getAllBaseInfoTypeTranslateService = _getAllBaseInfoTypeTranslateService ?? new GetAllBaseInfoTypeTranslateService(_context);
        }
    }

    private IInsertBaseInfoTypeTranslateService _insertBaseInfoTypeTranslateService;
    public IInsertBaseInfoTypeTranslateService insertBaseInfoTypeTranslateService
    {
        get
        {
            return _insertBaseInfoTypeTranslateService = _insertBaseInfoTypeTranslateService ?? new InsertBaseInfoTypeTranslateService(_context);
        }
    }

    private IGetBaseInfoTypeTranslateWithIdService _getBaseInfoTypeTranslateWithIdService;
    public IGetBaseInfoTypeTranslateWithIdService getBaseInfoTypeTranslateWithIdService
    {
        get
        {
            return _getBaseInfoTypeTranslateWithIdService = _getBaseInfoTypeTranslateWithIdService ?? new GetBaseInfoTypeTranslateWithIdService(_context);
        }
    }

    private IUpdateBaseInfoTypeTranslateService _updateBaseInfoTypeTranslateService;
    public IUpdateBaseInfoTypeTranslateService updateBaseInfoTypeTranslateService
    {
        get
        {
            return _updateBaseInfoTypeTranslateService = _updateBaseInfoTypeTranslateService ?? new UpdateBaseInfoTypeTranslateService(_context);
        }
    }

    private IDeleteBaseInfoTypeTranslateService _deleteBaseInfoTypeTranslateService;
    public IDeleteBaseInfoTypeTranslateService deleteBaseInfoTypeTranslateService
    {
        get
        {
            return _deleteBaseInfoTypeTranslateService = _deleteBaseInfoTypeTranslateService ?? new DeleteBaseInfoTypeTranslateService(_context);
        }
    }

    private IGetAllLanguageForBaseInfoTypeTranslateService _getAllLanguageForBaseInfoTypeTranslateService;
    public IGetAllLanguageForBaseInfoTypeTranslateService getAllLanguageForBaseInfoTypeTranslateService
    {
        get
        {
            return _getAllLanguageForBaseInfoTypeTranslateService = _getAllLanguageForBaseInfoTypeTranslateService ?? new GetAllLanguageForBaseInfoTypeTranslateService(_context);
        }
    }
}