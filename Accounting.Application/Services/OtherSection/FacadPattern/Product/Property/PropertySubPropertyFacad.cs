using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Property;
using Accounting.Application.Interface.ProductSection.PropertySubProperty.Commands.DeleteAllPropertySubPropertyWithPropertyId;
using Accounting.Application.Interface.ProductSection.PropertySubProperty.Commands.DeletePropertySubPropertyWithPropertyIdSubPropertyId;
using Accounting.Application.Interface.ProductSection.PropertySubProperty.Commands.InsertNewPropertySubProperty;
using Accounting.Application.Interface.ProductSection.PropertySubProperty.Queries.GetAllPropertySubProperty;
using Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.DeleteAllPropertySubPropertyWithPropertyId;
using Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.DeletePropertySubPropertyWithPropertyIdSubPropertyId;
using Accounting.Application.Services.ProductSection.PropertySubProperty.Commands.InsertNewPropertySubProperty;
using Accounting.Application.Services.ProductSection.PropertySubProperty.Queries.GetAllPropertySubProperty;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.Property;

public class PropertySubPropertyFacad : IPropertySubPropertyFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public PropertySubPropertyFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IInsertNewPropertySubPropertyService _insertNewPropertySubPropertyService;
    public IInsertNewPropertySubPropertyService insertNewPropertySubPropertyService
    {
        get
        {
            return _insertNewPropertySubPropertyService = _insertNewPropertySubPropertyService ?? new InsertNewPropertySubPropertyService(_context, _appLogService);
        }
    }

    private IDeletePropertySubPropertyWithPropertyIdSubPropertyIdService _deletePropertySubPropertyWithPropertyIdSubPropertyIdService;
    public IDeletePropertySubPropertyWithPropertyIdSubPropertyIdService deletePropertySubPropertyWithPropertyIdSubPropertyIdService
    {
        get
        {
            return _deletePropertySubPropertyWithPropertyIdSubPropertyIdService = _deletePropertySubPropertyWithPropertyIdSubPropertyIdService ?? new DeletePropertySubPropertyWithPropertyIdSubPropertyIdService(_context, _appLogService);
        }
    }

    private IDeleteAllPropertySubPropertyWithPropertyIdService _deleteAllPropertySubPropertyWithPropertyIdService;
    public IDeleteAllPropertySubPropertyWithPropertyIdService deleteAllPropertySubPropertyWithPropertyIdService
    {
        get
        {
            return _deleteAllPropertySubPropertyWithPropertyIdService = _deleteAllPropertySubPropertyWithPropertyIdService ?? new DeleteAllPropertySubPropertyWithPropertyIdService(_context, _appLogService);
        }
    }

    private IGetAllPropertySubPropertyService _getAllPropertySubPropertyService;
    public IGetAllPropertySubPropertyService getAllPropertySubPropertyService
    {
        get
        {
            return _getAllPropertySubPropertyService = _getAllPropertySubPropertyService ?? new GetAllPropertySubPropertyService(_context, _appLogService);
        }
    }
}