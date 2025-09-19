using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Property;
using Accounting.Application.Interface.ProductSection.Property.Commands.DeleteProperty;
using Accounting.Application.Interface.ProductSection.Property.Commands.InsertNewProperty;
using Accounting.Application.Interface.ProductSection.Property.Commands.UpdateProperty;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllPropertyForCombo;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllPropertyWithSubProperties;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllSubPropertyForAutoCompleteInProperty;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllSubPropertyForProperty;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetPropertyForDetails;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetPropertyWithId;
using Accounting.Application.Services.ProductSection.Property.Commands.DeleteProperty;
using Accounting.Application.Services.ProductSection.Property.Commands.InsertNewProperty;
using Accounting.Application.Services.ProductSection.Property.Commands.UpdateProperty;
using Accounting.Application.Services.ProductSection.Property.Queries.GetAllProperty;
using Accounting.Application.Services.ProductSection.Property.Queries.GetAllPropertyWithSubProperties;
using Accounting.Application.Services.ProductSection.Property.Queries.GetAllSubPropertyForAutoCompleteInProperty;
using Accounting.Application.Services.ProductSection.Property.Queries.GetAllSubPropertyInProperty;
using Accounting.Application.Services.ProductSection.Property.Queries.GetPropertyForDetails;
using Accounting.Application.Services.ProductSection.Property.Queries.GetPropertyWithId;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.Property;

public class PropertyFacad : IPropertyFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public PropertyFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IInsertNewPropertyService _insertNewPropertyService;
    public IInsertNewPropertyService insertNewPropertyService
    {
        get
        {
            return _insertNewPropertyService = _insertNewPropertyService ?? new InsertNewPropertyService(_context, _appLogService);
        }
    }

    private IDeletePropertyService _deletePropertyService;
    public IDeletePropertyService deletePropertyService
    {
        get
        {
            return _deletePropertyService = _deletePropertyService ?? new DeletePropertyService(_context, _appLogService);
        }
    }

    private IUpdatePropertyService _updatePropertyService;
    public IUpdatePropertyService updatePropertyService
    {
        get
        {
            return _updatePropertyService = _updatePropertyService ?? new UpdatePropertyService(_context, _appLogService);
        }
    }

    private IGetAllPropertyForComboService _getAllPropertyForComboService;
    public IGetAllPropertyForComboService getAllPropertyForComboService
    {
        get
        {
            return _getAllPropertyForComboService = _getAllPropertyForComboService ?? new GetAllPropertyForComboService(_context, _appLogService);
        }
    }

    private IGetAllPropertyWithSubPropertiesService _getAllPropertyWithSubPropertiesService;
    public IGetAllPropertyWithSubPropertiesService getAllPropertyWithSubPropertiesService
    {
        get
        {
            return _getAllPropertyWithSubPropertiesService = _getAllPropertyWithSubPropertiesService ?? new GetAllPropertyWithSubPropertiesService(_context, _appLogService);
        }
    }

    private IGetPropertyForDetailsService _getPropertyForDetailsService;
    public IGetPropertyForDetailsService getPropertyForDetailsService
    {
        get
        {
            return _getPropertyForDetailsService = _getPropertyForDetailsService ?? new GetPropertyForDetailsService(_context, _appLogService);
        }
    }

    private IGetPropertyWithIdService _getPropertyWithIdService;
    public IGetPropertyWithIdService getPropertyWithIdService
    {
        get
        {
            return _getPropertyWithIdService = _getPropertyWithIdService ?? new GetPropertyWithIdService(_context, _appLogService);
        }
    }

    private IGetAllSubPropertyForAutoCompleteInPropertyService _getAllSubPropertyForAutoCompleteInPropertyService;
    public IGetAllSubPropertyForAutoCompleteInPropertyService getAllSubPropertyForAutoCompleteInPropertyService
    {
        get
        {
            return _getAllSubPropertyForAutoCompleteInPropertyService = _getAllSubPropertyForAutoCompleteInPropertyService ?? new GetAllSubPropertyForAutoCompleteInPropertyService(_context, _appLogService);
        }
    }

    private IGetAllSubPropertyForPropertyService _getAllSubPropertyForPropertyService;
    public IGetAllSubPropertyForPropertyService getAllSubPropertyForPropertyService
    {
        get
        {
            return _getAllSubPropertyForPropertyService = _getAllSubPropertyForPropertyService ?? new GetAllSubPropertyForPropertyService(_context, _appLogService);
        }
    }

}