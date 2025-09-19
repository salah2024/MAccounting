using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Property;
using Accounting.Application.Interface.ProductSection.SubProperty.Commands.DeleteSubProperty;
using Accounting.Application.Interface.ProductSection.SubProperty.Commands.InsertNewSubProperty;
using Accounting.Application.Interface.ProductSection.SubProperty.Commands.UpdateSubProperty;
using Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetAllSubProperty;
using Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetAllSubPropertyForCombo;
using Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetSubPropertyForDetails;
using Accounting.Application.Interface.ProductSection.SubProperty.Queries.GetSubPropertyWithId;
using Accounting.Application.Services.ProductSection.SubProperty.Commands.DeleteSubProperty;
using Accounting.Application.Services.ProductSection.SubProperty.Commands.InsertNewSubProperty;
using Accounting.Application.Services.ProductSection.SubProperty.Commands.UpdateSubProperty;
using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetAllSubProperty;
using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetAllSubPropertyForCombo;
using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetSubPropertyForDetails;
using Accounting.Application.Services.ProductSection.SubProperty.Queries.GetSubPropertyWithId;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.Property;

public class SubPropertyFacad : ISubPropertyFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public SubPropertyFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IInsertNewSubPropertyService _insertNewSubPropertyService;
    public IInsertNewSubPropertyService insertNewSubPropertyService
    {
        get
        {
            return _insertNewSubPropertyService = _insertNewSubPropertyService ?? new InsertNewSubPropertyService(_context, _appLogService);
        }
    }

    private IUpdateSubPropertyService _updateSubPropertyService;
    public IUpdateSubPropertyService updateSubPropertyService
    {
        get
        {
            return _updateSubPropertyService = _updateSubPropertyService ?? new UpdateSubPropertyService(_context, _appLogService);
        }
    }

    private IDeleteSubPropertyService _deleteSubPropertyService;
    public IDeleteSubPropertyService deleteSubPropertyService
    {
        get
        {
            return _deleteSubPropertyService = _deleteSubPropertyService ?? new DeleteSubPropertyService(_context, _appLogService);
        }
    }

    private IGetAllSubPropertyForComboService _getAllSubPropertyForComboService;
    public IGetAllSubPropertyForComboService getAllSubPropertyForComboService
    {
        get
        {
            return _getAllSubPropertyForComboService = _getAllSubPropertyForComboService ?? new GetAllSubPropertyForComboService(_context, _appLogService);
        }
    }

    private IGetSubPropertyForDetailsService _getSubPropertyForDetailsService;
    public IGetSubPropertyForDetailsService getSubPropertyForDetailsService
    {
        get
        {
            return _getSubPropertyForDetailsService = _getSubPropertyForDetailsService ?? new GetSubPropertyForDetailsService(_context, _appLogService);
        }
    }

    private IGetSubPropertyWithIdService _getSubPropertyWithIdService;
    public IGetSubPropertyWithIdService getSubPropertyWithIdService
    {
        get
        {
            return _getSubPropertyWithIdService = _getSubPropertyWithIdService ?? new GetSubPropertyWithIdService(_context, _appLogService);
        }
    }

    private IGetAllSubPropertyService _getAllSubPropertyService;
    public IGetAllSubPropertyService getAllSubPropertyService
    {
        get
        {
            return _getAllSubPropertyService = _getAllSubPropertyService ?? new GetAllSubPropertyService(_context, _appLogService);
        }
    }
}