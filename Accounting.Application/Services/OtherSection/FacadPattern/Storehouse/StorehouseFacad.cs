using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Storehouse;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.DeleteStorehouse;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.InsertNewStorehouse;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Commands.UpdateStorehouse;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetAllStorehouse;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetGenerateCodeForStorehouseInsert;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetStorehouseForDetails;
using Accounting.Application.Interface.StorehouseSection.Storehouse.Queries.GetStorehouseWithId;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.DeleteStorehouseArrangement;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.DeleteStorehouseArrangementWithStorehouseId;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.InsertNewStorehouseArrangement;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Commands.UpdateStorehouseArrangement;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetAllStorehouseArrangementWithStorehouseId;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetGenerateCodeForStorehouseArrangementInsert;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementForDetails;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementWithId;
using Accounting.Application.Services.StorehouseSection.Storehouse.Commands.DeleteStorehouse;
using Accounting.Application.Services.StorehouseSection.Storehouse.Commands.InsertNewStorehouse;
using Accounting.Application.Services.StorehouseSection.Storehouse.Commands.UpdateStorehouse;
using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetAllStorehouse;
using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetGenerateCodeForStorehouseInsert;
using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetStorehouseForDetails;
using Accounting.Application.Services.StorehouseSection.Storehouse.Queries.GetStorehouseWithId;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Cammands.DeleteStorehouseArrangement;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Cammands.DeleteStorehouseArrangementWithParentId;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Cammands.InsertNewStorehouseArrangement;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Cammands.UpdateStorehouseArrangement;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetAllStorehouseArrangementWithStorehouseId;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetGenerateCodeForStorehouseArrangementInsert;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementForDetails;
using Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetStorehouseArrangementWithId;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Storehouse;

public class StorehouseFacad(IDataBaseContext context, IAppLogService appLogService) : IStorehouseFacad
{
    private readonly IDataBaseContext _context = context;
    private readonly IAppLogService _appLogService = appLogService;

    private IInsertNewStorehouseService _insertNewStorehouseService;
    public IInsertNewStorehouseService insertNewStorehouseService
    {
        get
        {
            return _insertNewStorehouseService = _insertNewStorehouseService ?? new InsertNewStorehouseService(_context);
        }
    }

    private IGetGenerateCodeForStorehouseInsertService _getGenerateCodeForStorehouseInsertService;
    public IGetGenerateCodeForStorehouseInsertService getGenerateCodeForStorehouseInsertService
    {
        get
        {
            return _getGenerateCodeForStorehouseInsertService = _getGenerateCodeForStorehouseInsertService ?? new GetGenerateCodeForStorehouseInsertService(_context, _appLogService);
        }
    }

    private IGetStorehouseForDetailsService _getStorehouseForDetailsService;
    public IGetStorehouseForDetailsService getStorehouseForDetailsService
    {
        get
        {
            return _getStorehouseForDetailsService = _getStorehouseForDetailsService ?? new GetStorehouseForDetailsService(_context, _appLogService);
        }
    }

    private IGetAllStorehouseService _getAllStorehouseService;
    public IGetAllStorehouseService getAllStorehouseService
    {
        get
        {
            return _getAllStorehouseService = _getAllStorehouseService ?? new GetAllStorehouseService(_context, _appLogService);
        }
    }

    private IGetStorehouseWithIdService _getStorehouseWithIdService;
    public IGetStorehouseWithIdService getStorehouseWithIdService
    {
        get
        {
            return _getStorehouseWithIdService = _getStorehouseWithIdService ?? new GetStorehouseWithIdService(_context, _appLogService);
        }
    }

    private IUpdateStorehouseService _updateStorehouseService;
    public IUpdateStorehouseService updateStorehouseService
    {
        get
        {
            return _updateStorehouseService = _updateStorehouseService ?? new UpdateStorehouseService(_context, _appLogService);
        }
    }

    private IDeleteStorehouseService _deleteStorehouseService;
    public IDeleteStorehouseService deleteStorehouseService
    {
        get
        {
            return _deleteStorehouseService = _deleteStorehouseService ?? new DeleteStorehouseService(_context, _appLogService);
        }
    }

    private IInsertNewStorehouseArrangementService _insertNewStorehouseArrangementService;
    public IInsertNewStorehouseArrangementService insertNewStorehouseArrangementService
    {
        get
        {
            return _insertNewStorehouseArrangementService = _insertNewStorehouseArrangementService ?? new InsertNewStorehouseArrangementService(_context, _appLogService);
        }
    }

    private IUpdateStorehouseArrangementService _updateStorehouseArrangementService;
    public IUpdateStorehouseArrangementService updateStorehouseArrangementService
    {
        get
        {
            return _updateStorehouseArrangementService = _updateStorehouseArrangementService ?? new UpdateStorehouseArrangementService(_context, _appLogService);
        }
    }

    private IDeleteStorehouseArrangementService _deleteStorehouseArrangementService;
    public IDeleteStorehouseArrangementService deleteStorehouseArrangementService
    {
        get
        {
            return _deleteStorehouseArrangementService = _deleteStorehouseArrangementService ?? new DeleteStorehouseArrangementService(_context, _appLogService);
        }
    }

    private IDeleteStorehouseArrangementWithStorehouseIdService _deleteStorehouseArrangementWithStorehouseIdService;
    public IDeleteStorehouseArrangementWithStorehouseIdService deleteStorehouseArrangementWithStorehouseIdService
    {
        get
        {
            return _deleteStorehouseArrangementWithStorehouseIdService = _deleteStorehouseArrangementWithStorehouseIdService ?? new DeleteStorehouseArrangementWithStorehouseIdService(_context, _appLogService);
        }
    }

    private IGetAllStorehouseArrangementWithStorehouseIdService _getAllStorehouseArrangementWithStorehouseIdService;
    public IGetAllStorehouseArrangementWithStorehouseIdService getAllStorehouseArrangementWithStorehouseIdService
    {
        get
        {
            return _getAllStorehouseArrangementWithStorehouseIdService = _getAllStorehouseArrangementWithStorehouseIdService ?? new GetAllStorehouseArrangementWithStorehouseIdService(_context, _appLogService);
        }
    }

    private IGetStorehouseArrangementForDetailsService _getStorehouseArrangementForDetailsService;
    public IGetStorehouseArrangementForDetailsService getStorehouseArrangementForDetailsService
    {
        get
        {
            return _getStorehouseArrangementForDetailsService = _getStorehouseArrangementForDetailsService ?? new GetStorehouseArrangementForDetailsService(_context, _appLogService);
        }
    }

    private IGetStorehouseArrangementWithIdService _getStorehouseArrangementWithIdService;
    public IGetStorehouseArrangementWithIdService getStorehouseArrangementWithIdService
    {
        get
        {
            return _getStorehouseArrangementWithIdService = _getStorehouseArrangementWithIdService ?? new GetStorehouseArrangementWithIdService(_context, _appLogService);
        }
    }

    private IGetGenerateCodeForStorehouseArrangementInsertService _getGenerateCodeForStorehouseArrangementInsertService;
    public IGetGenerateCodeForStorehouseArrangementInsertService getGenerateCodeForStorehouseArrangementInsertService
    {
        get
        {
            return _getGenerateCodeForStorehouseArrangementInsertService = _getGenerateCodeForStorehouseArrangementInsertService ?? new GetGenerateCodeForStorehouseArrangementInsertService(_context, _appLogService);
        }
    }
}