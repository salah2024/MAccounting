using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.StoreHouseReceipt.PropertySubPropertyForPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.DeletePropertySubPropertyForPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.InsertPropertySubPropertyForPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.UpdatePropertySubPropertyForPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetAllPMSHRPropertySubProperty;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetPropertySubPropertyForPMSHR;
using Accounting.Application.Interface.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetPropertySubPropertyForPMSHRWithId;
using Accounting.Application.Services.StoreHouseReceiptSection.ProductModelStoreHouseReceipt.Queries.GetPropertySubPropertyForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.DeletePropertySubPropertyForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.InsertPropertySubPropertyForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Commands.UpdatePropertySubPropertyForPMSHR;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetAllPMSHRPropertySubProperty;
using Accounting.Application.Services.StoreHouseReceiptSection.PropertySubPropertyForPMSHR.Queries.GetPropertySubPropertyForPMSHRWithId;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.StoreHouseReceipt.PropertySubPropertyForPMSHR;

public class PropertySubPropertyForPMSHRFacad : IPropertySubPropertyForPMSHRFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public PropertySubPropertyForPMSHRFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    private IInsertNewPropertySubPropertyForPMSHRService _insertNewPropertySubPropertyForPMSHRService;
    public IInsertNewPropertySubPropertyForPMSHRService insertNewPropertySubPropertyForPMSHRService
    {
        get
        {
            return _insertNewPropertySubPropertyForPMSHRService = _insertNewPropertySubPropertyForPMSHRService ?? new InsertNewPropertySubPropertyForPMSHRService(_context, _appLogService);
        }
    }
    private IUpdatePropertySubPropertyForPMSHRService _updatePropertySubPropertyForPMSHRService;
    public IUpdatePropertySubPropertyForPMSHRService updatePropertySubPropertyForPMSHRService
    {
        get
        {
            return _updatePropertySubPropertyForPMSHRService = _updatePropertySubPropertyForPMSHRService ?? new UpdatePropertySubPropertyForPMSHRService(_context, _appLogService);
        }
    }
    private IDeletePropertySubPropertyForPMSHRService _deletePropertySubPropertyForPMSHRService;
    public IDeletePropertySubPropertyForPMSHRService deletePropertySubPropertyForPMSHRService
    {
        get
        {
            return _deletePropertySubPropertyForPMSHRService = _deletePropertySubPropertyForPMSHRService ?? new DeletePropertySubPropertyForPMSHRService(_context, _appLogService);
        }
    }
    private IGetPropertySubPropertyForPMSHRService _getPropertySubPropertyForPMSHRService;
    public IGetPropertySubPropertyForPMSHRService getPropertySubPropertyForPMSHRService
    {
        get
        {
            return _getPropertySubPropertyForPMSHRService = _getPropertySubPropertyForPMSHRService ?? new GetPropertySubPropertyForPMSHRService(_context, _appLogService);
        }
    }

    private IGetPropertySubPropertyForPMSHRWithIdService _getPropertySubPropertyForPMSHRWithIdService;
    public IGetPropertySubPropertyForPMSHRWithIdService getPropertySubPropertyForPMSHRWithIdService
    {
        get
        {
            return _getPropertySubPropertyForPMSHRWithIdService = _getPropertySubPropertyForPMSHRWithIdService ?? new GetPropertySubPropertyForPMSHRWithIdService(_context, _appLogService);
        }
    }
    private IGetAllPMSHRPropertySubPropertyService _getAllPMSHRPropertySubPropertyService;
    public IGetAllPMSHRPropertySubPropertyService getAllPMSHRPropertySubPropertyService
    {
        get
        {
            return _getAllPMSHRPropertySubPropertyService = _getAllPMSHRPropertySubPropertyService ?? new GetAllPMSHRPropertySubPropertyService(_context, _appLogService);
        }
    }
}