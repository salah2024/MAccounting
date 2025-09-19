using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.PropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.DeletePropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.InsertPropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Commands.UpdatePropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetAllLanguageForPropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetAllPropertyTranslate;
using Accounting.Application.Interface.ProductSection.PropertyTranslate.Queries.GetPropertyTranslateWithId;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Commands.DeletePropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Commands.InsertPropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Commands.UpdatePropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetAllLanguageForPropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetAllPropertyTranslate;
using Accounting.Application.Services.ProductSection.PropertyTranslate.Queries.GetPropertyTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.PropertyTranslate;

public class PropertyTranslateFacad : IPropertyTranslateFacad
{
    private readonly IDataBaseContext _context;
    public PropertyTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllPropertyTranslateService _getAllPropertyTranslateService;
    public IGetAllPropertyTranslateService getAllPropertyTranslateService
    {
        get
        {
            return _getAllPropertyTranslateService = _getAllPropertyTranslateService ?? new GetAllPropertyTranslateService(_context);
        }
    }

    private IInsertPropertyTranslateService _insertPropertyTranslateService;
    public IInsertPropertyTranslateService insertPropertyTranslateService
    {
        get
        {
            return _insertPropertyTranslateService = _insertPropertyTranslateService ?? new InsertPropertyTranslateService(_context);
        }
    }

    private IGetPropertyTranslateWithIdService _getPropertyTranslateWithIdService;
    public IGetPropertyTranslateWithIdService getPropertyTranslateWithIdService
    {
        get
        {
            return _getPropertyTranslateWithIdService = _getPropertyTranslateWithIdService ?? new GetPropertyTranslateWithIdService(_context);
        }
    }

    private IUpdatePropertyTranslateService _updatePropertyTranslateService;
    public IUpdatePropertyTranslateService updatePropertyTranslateService
    {
        get
        {
            return _updatePropertyTranslateService = _updatePropertyTranslateService ?? new UpdatePropertyTranslateService(_context);
        }
    }

    private IDeletePropertyTranslateService _deletePropertyTranslateService;
    public IDeletePropertyTranslateService deletePropertyTranslateService
    {
        get
        {
            return _deletePropertyTranslateService = _deletePropertyTranslateService ?? new DeletePropertyTranslateService(_context);
        }
    }

    private IGetAllLanguageForPropertyTranslateService _getAllLanguageForPropertyTranslateService;
    public IGetAllLanguageForPropertyTranslateService getAllLanguageForPropertyTranslateService
    {
        get
        {
            return _getAllLanguageForPropertyTranslateService = _getAllLanguageForPropertyTranslateService ?? new GetAllLanguageForPropertyTranslateService(_context);
        }
    }
}