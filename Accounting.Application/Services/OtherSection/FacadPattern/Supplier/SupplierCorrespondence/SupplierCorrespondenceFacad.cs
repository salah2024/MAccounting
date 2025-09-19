using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Supplier.SupplierCorrespondence;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.DeleteSupplierCircularMedia;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.InsertNewSupplierCircularMedias;
using Accounting.Application.Interface.Supplier.SupplierCircular.Commands.InsertSupplierCircular;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetMediaTypeForSupplierCircularMedia;
using Accounting.Application.Interface.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondence;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondenceMedia;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.InsertNewSupplierCorrespondence;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.InsertNewSupplierCorrespondenceMedias;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Commands.UpdateSupplierCorrespondence;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondence;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondenceMedia;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllSupplierForInsertSC;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetAllUsersInSupplierForInsertSC;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetMediaTypeForSupplierCorrespondenceMedia;
using Accounting.Application.Interface.Supplier.SupplierCorrespondence.Queries.GetSupplierCorrespondenceMediaWithId;
using Accounting.Application.Services.DateTimeSection;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.DeleteSupplierCircularMedia;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.InsertNewSupplierCircularMedias;
using Accounting.Application.Services.Supplier.SupplierCircular.Commands.InsertSupplierCircular;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetAllSupplierCircularMedia;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetMediaTypeForSupplierCircularMedia;
using Accounting.Application.Services.Supplier.SupplierCircular.Queries.GetSupplierCircularMediaWithId;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondence;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.DeleteSupplierCorrespondenceMedia;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.InsertNewSupplierCorrespondence;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.InsertNewSupplierCorrespondenceMedias;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Commands.UpdateSupplierCorrespondence;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondence;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierCorrespondenceMedia;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllSupplierForInsertSC;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetAllUsersInSupplierForInsertSC;
using Accounting.Application.Services.Supplier.SupplierCorrespondence.Queries.GetMediaTypeForSupplierCorrespondenceMedia;
using Microsoft.AspNetCore.Http;
using Stimulsoft.Blockly.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Supplier.SupplierCorrespondence;

public class SupplierCorrespondenceFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : ISupplierCorrespondenceFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    private IInsertNewSupplierCorrespondenceService _insertNewSupplierCorrespondenceService;
    public IInsertNewSupplierCorrespondenceService insertNewSupplierCorrespondenceService
    {
        get
        {
            return _insertNewSupplierCorrespondenceService = _insertNewSupplierCorrespondenceService ?? new InsertNewSupplierCorrespondenceService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllSupplierForInsertSCService _getAllSupplierForInsertSCService;
    public IGetAllSupplierForInsertSCService getAllSupplierForInsertSCService
    {
        get
        {
            return _getAllSupplierForInsertSCService = _getAllSupplierForInsertSCService ?? new GetAllSupplierForInsertSCService(_context);
        }
    }

    private IGetAllUsersInSupplierForInsertSCService _getAllUsersInSupplierForInsertSCService;
    public IGetAllUsersInSupplierForInsertSCService getAllUsersInSupplierForInsertSCService
    {
        get
        {
            return _getAllUsersInSupplierForInsertSCService = _getAllUsersInSupplierForInsertSCService ?? new GetAllUsersInSupplierForInsertSCService(_context);
        }
    }

    private IGetAllSupplierCorrespondenceService _getAllSupplierCorrespondenceService;
    public IGetAllSupplierCorrespondenceService getAllSupplierCorrespondenceService
    {
        get
        {
            return _getAllSupplierCorrespondenceService = _getAllSupplierCorrespondenceService ?? new GetAllSupplierCorrespondenceService(_context);
        }
    }

    private IDeleteSupplierCorrespondenceService _deleteSupplierCorrespondenceService;
    public IDeleteSupplierCorrespondenceService deleteSupplierCorrespondenceService
    {
        get
        {
            return _deleteSupplierCorrespondenceService = _deleteSupplierCorrespondenceService ?? new DeleteSupplierCorrespondenceService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IUpdateSupplierCorrespondenceService _updateSupplierCorrespondenceService;
    public IUpdateSupplierCorrespondenceService updateSupplierCorrespondenceService
    {
        get
        {
            return _updateSupplierCorrespondenceService = _updateSupplierCorrespondenceService ?? new UpdateSupplierCorrespondenceService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IInsertNewSupplierCorrespondenceMediasService _insertNewSupplierCorrespondenceMediasService;
    public IInsertNewSupplierCorrespondenceMediasService insertNewSupplierCorrespondenceMediasService
    {
        get
        {
            return _insertNewSupplierCorrespondenceMediasService = _insertNewSupplierCorrespondenceMediasService ?? new InsertNewSupplierCorrespondenceMediasService(_context, _httpContextAccessor, _dateTimeService);
        }
    }
    private IDeleteSupplierCorrespondenceMediaService _deleteSupplierCorrespondenceMediaService;
    public IDeleteSupplierCorrespondenceMediaService deleteSupplierCorrespondenceMediaService
    {
        get
        {
            return _deleteSupplierCorrespondenceMediaService = _deleteSupplierCorrespondenceMediaService ?? new DeleteSupplierCorrespondenceMediaService(_context, _httpContextAccessor, _dateTimeService);
        }
    }

    private IGetAllSupplierCorrespondenceMediaService _getAllSupplierCorrespondenceMediaService;
    public IGetAllSupplierCorrespondenceMediaService getAllSupplierCorrespondenceMediaService
    {
        get
        {
            return _getAllSupplierCorrespondenceMediaService = _getAllSupplierCorrespondenceMediaService ?? new GetAllSupplierCorrespondenceMediaService(_context);
        }
    }

    private IGetSupplierCorrespondenceMediaWithIdService _getSupplierCorrespondenceMediaWithIdService;
    public IGetSupplierCorrespondenceMediaWithIdService getSupplierCorrespondenceMediaWithIdService
    {
        get
        {
            return _getSupplierCorrespondenceMediaWithIdService = _getSupplierCorrespondenceMediaWithIdService ?? new GetSupplierCorrespondenceMediaWithIdService(_context);
        }
    }

    private IGetMediaTypeForSupplierCorrespondenceMediaService _getMediaTypeForSupplierCorrespondenceMediaService;
    public IGetMediaTypeForSupplierCorrespondenceMediaService getMediaTypeForSupplierCorrespondenceMediaService
    {
        get
        {
            return _getMediaTypeForSupplierCorrespondenceMediaService = _getMediaTypeForSupplierCorrespondenceMediaService ?? new GetMediaTypeForSupplierCorrespondenceMediaService(_context);
        }
    }

}
