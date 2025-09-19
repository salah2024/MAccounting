using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierCircular;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.DeleteSupplierCircular;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.DeleteSupplierCircularMedia;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.InsertNewSupplierCircularMedias;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.InsertSupplierCircular;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.UpdateSupplierCircular;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetAllSupplierForSC;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetMediaTypeForSupplierCircularMedia;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetSupplierCircularWithId;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircularMedia;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.InsertNewSupplierCircularMedias;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.InsertSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.UpdateSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierForSC;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetMediaTypeForSupplierCircularMedia;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularWithId;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Supplier.SupplierCircular;

public class SupplierCircularFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : ISupplierCircularFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    private IInsertSupplierCircularService _insertSupplierCircularService;
    public IInsertSupplierCircularService insertSupplierCircularService
    {
        get
        {
            return _insertSupplierCircularService = _insertSupplierCircularService ?? new InsertSupplierCircularService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllSupplierForSCService _getAllSupplierForSCService;
    public IGetAllSupplierForSCService getAllSupplierForSCService
    {
        get
        {
            return _getAllSupplierForSCService = _getAllSupplierForSCService ?? new GetAllSupplierForSCService(_context);
        }
    }

    private IUpdateSupplierCircularService _updateSupplierCircularService;
    public IUpdateSupplierCircularService updateSupplierCircularService
    {
        get
        {
            return _updateSupplierCircularService = _updateSupplierCircularService ?? new UpdateSupplierCircularService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetSupplierCircularWithIdService _getSupplierCircularWithIdService;
    public IGetSupplierCircularWithIdService getSupplierCircularWithIdService
    {
        get
        {
            return _getSupplierCircularWithIdService = _getSupplierCircularWithIdService ?? new GetSupplierCircularWithIdService(_context);
        }
    }

    private IDeleteSupplierCircularService _deleteSupplierCircularService;
    public IDeleteSupplierCircularService deleteSupplierCircularService
    {
        get
        {
            return _deleteSupplierCircularService = _deleteSupplierCircularService ?? new DeleteSupplierCircularService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IInsertNewSupplierCircularMediasService _insertNewSupplierCircularMediasService;
    public IInsertNewSupplierCircularMediasService insertNewSupplierCircularMediasService
    {
        get
        {
            return _insertNewSupplierCircularMediasService = _insertNewSupplierCircularMediasService ?? new InsertNewSupplierCircularMediasService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IDeleteSupplierCircularMediaService _deleteSupplierCircularMediaService;
    public IDeleteSupplierCircularMediaService deleteSupplierCircularMediaService
    {
        get
        {
            return _deleteSupplierCircularMediaService = _deleteSupplierCircularMediaService ?? new DeleteSupplierCircularMediaService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllSupplierCircularMediaService _getAllSupplierCircularMediaService;
    public IGetAllSupplierCircularMediaService getAllSupplierCircularMediaService
    {
        get
        {
            return _getAllSupplierCircularMediaService = _getAllSupplierCircularMediaService ?? new GetAllSupplierCircularMediaService(_context);
        }
    }

    private IGetSupplierCircularMediaWithIdService _getSupplierCircularMediaWithIdService;
    public IGetSupplierCircularMediaWithIdService getSupplierCircularMediaWithIdService
    {
        get
        {
            return _getSupplierCircularMediaWithIdService = _getSupplierCircularMediaWithIdService ?? new GetSupplierCircularMediaWithIdService(_context);
        }
    }

    private IGetMediaTypeForSupplierCircularMediaService _getMediaTypeForSupplierCircularMediaService;
    public IGetMediaTypeForSupplierCircularMediaService getMediaTypeForSupplierCircularMediaService
    {
        get
        {
            return _getMediaTypeForSupplierCircularMediaService = _getMediaTypeForSupplierCircularMediaService ?? new GetMediaTypeForSupplierCircularMediaService(_context);
        }
    }
}
