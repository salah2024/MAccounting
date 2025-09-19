using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.DeleteMenuTranslate;
using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.InsertMenuTranslate;
using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Commands.UpdateMenuTranslate;
using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Queries.GetAllMenuTranslate;
using Accounting.Application.Interface.BaseInfoSection.MenuTranslate.Queries.GetMenuTranslateWithId;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.MenuTranslate.Queries.GetAllLanguageForMenuTranslate;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.MenuTranslate;
using Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetMenuTranslateWithId;
using Accounting.Application.Services.ProductSection.MenuTranslate.Commands.UpdateMenuTranslate;
using Accounting.Application.Services.ProductSection.MenuTranslate.Commands.DeleteMenuTranslate;
using Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetAllLanguageForMenuTranslate;
using Accounting.Application.Services.ProductSection.MenuTranslate.Commands.InsertMenuTranslate;
using Accounting.Application.Services.ProductSection.MenuTranslate.Queries.GetAllMenuTranslate;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.MenuTranslate;

public class MenuTranslateFacad:IMenuTranslateFacad
{
    private readonly IDataBaseContext _context;
    public MenuTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllMenuTranslateService _getAllMenuTranslateService;
    public IGetAllMenuTranslateService getAllMenuTranslateService
    {
        get
        {
            return _getAllMenuTranslateService = _getAllMenuTranslateService ?? new GetAllMenuTranslateService(_context);
        }
    }

    private IInsertMenuTranslateService _insertMenuTranslateService;
    public IInsertMenuTranslateService insertMenuTranslateService
    {
        get
        {
            return _insertMenuTranslateService = _insertMenuTranslateService ?? new InsertMenuTranslateService(_context);
        }
    }

    private IGetMenuTranslateWithIdService _getMenuTranslateWithIdService;
    public IGetMenuTranslateWithIdService getMenuTranslateWithIdService
    {
        get
        {
            return _getMenuTranslateWithIdService = _getMenuTranslateWithIdService ?? new GetMenuTranslateWithIdService(_context);
        }
    }

    private IUpdateMenuTranslateService _updateMenuTranslateService;
    public IUpdateMenuTranslateService updateMenuTranslateService
    {
        get
        {
            return _updateMenuTranslateService = _updateMenuTranslateService ?? new UpdateMenuTranslateService(_context);
        }
    }

    private IDeleteMenuTranslateService _deleteMenuTranslateService;
    public IDeleteMenuTranslateService deleteMenuTranslateService
    {
        get
        {
            return _deleteMenuTranslateService = _deleteMenuTranslateService ?? new DeleteMenuTranslateService(_context);
        }
    }

    private IGetAllLanguageForMenuTranslateService _getAllLanguageForMenuTranslateService;
    public IGetAllLanguageForMenuTranslateService getAllLanguageForMenuTranslateService
    {
        get
        {
            return _getAllLanguageForMenuTranslateService = _getAllLanguageForMenuTranslateService ?? new GetAllLanguageForMenuTranslateService(_context);
        }
    }
}