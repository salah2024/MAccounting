using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Storehouse;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.DeleteStorehouseTranslate;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.InsertStorehouseTranslate;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Commands.UpdateStorehouseTranslate;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetAllLanguageFotStorehouseTranslate;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetAllStoreHouseTranslate;
using Accounting.Application.Interface.StorehouseSection.StorehouseTranslate.Queries.GetStoreHouseTranslateWithId;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Commands.DeleteStorehouseTranslate;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Commands.InsertStorehouseTranslate;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Commands.UpdateStorehouseTranslate;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetAllLanguageFotStorehouseTranslate;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetAllStoreHouseTranslate;
using Accounting.Application.Services.StorehouseSection.StorehouseTranslate.Queries.GetStoreHouseTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Storehouse;

public class StoreHouseTranslateFacad : IStoreHouseTranslateFacad
{
    private IDataBaseContext _context;

    public StoreHouseTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IInsertStorehouseTranslateService _insertStorehouseTranslateService;

    public IInsertStorehouseTranslateService insertStorehouseTranslateService
    {
        get
        {
            return _insertStorehouseTranslateService = _insertStorehouseTranslateService ??
                                                       new InsertStorehouseTranslateService(_context);
        }
    }




    private IUpdateStorehouseTranslateService _updateStorehouseTranslateService;

    public IUpdateStorehouseTranslateService updateStorehouseTranslateService
    {
        get
        {
            return _updateStorehouseTranslateService = _updateStorehouseTranslateService ??
                                                       new UpdateStorehouseTranslateService(_context);
        }
    }

    private IDeleteStorehouseTranslateService _deleteStorehouseTranslateService;

    public IDeleteStorehouseTranslateService deleteStorehouseTranslateService
    {
        get
        {
            return _deleteStorehouseTranslateService = _deleteStorehouseTranslateService ??
                                                       new DeleteStorehouseTranslateService(_context);
        }
    }

    private IGetAllStoreHouseTranslateService _getAllStoreHouseTranslateService;

    public IGetAllStoreHouseTranslateService getAllStoreHouseTranslateService
    {
        get
        {
            return _getAllStoreHouseTranslateService = _getAllStoreHouseTranslateService ??
                                                       new GetAllStoreHouseTranslateService(_context);
        }
    }

    private IGetAllLanguageFotStorehouseTranslateService _getAllLanguageFotStorehouseTranslateService;

    public IGetAllLanguageFotStorehouseTranslateService getAllLanguageFotStorehouseTranslateService
    {
        get
        {
            return _getAllLanguageFotStorehouseTranslateService = _getAllLanguageFotStorehouseTranslateService ??
                                                                  new GetAllLanguageFotStorehouseTranslateService(
                                                                      _context);
        }
    }

    private IGetStoreHouseTranslateWithIdService _getStoreHouseTranslateWithIdService;

    public IGetStoreHouseTranslateWithIdService getStoreHouseTranslateWithIdService
    {
        get
        {
            return _getStoreHouseTranslateWithIdService = _getStoreHouseTranslateWithIdService ??
                                                          new GetStoreHouseTranslateWithIdService(_context);
        }
    }
}