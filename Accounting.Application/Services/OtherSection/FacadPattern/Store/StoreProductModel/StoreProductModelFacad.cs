using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StoreProductModel;
using Accounting.Application.Interface.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Application.Interface.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Application.Interface.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;
using Accounting.Application.Interface.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;
using Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Application.Services.Store.ProductModel.Queries.GetAllProductModel;
using Accounting.Application.Services.Store.ProductModel.Queries.GetProductModelWithAdditionalCode;
using Accounting.Application.Services.Store.SellFactor.Commands.InsertNewSellFactorAndProductModels;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.StoreProductModel;

public class StoreProductModelFacad(IDataBaseContext context, IAppLogService appLogService, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService) : IStoreProductModelFacad
{
    private IDataBaseContext _context = context;
    private readonly IAppLogService _appLogService = appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IDateTimeService _dateTimeService = dateTimeService;

    private IStoreGetAllProductModelService _storeGetAllProductModelService;
    public IStoreGetAllProductModelService storeGetAllProductModelService
    {
        get
        {
            return _storeGetAllProductModelService = _storeGetAllProductModelService ?? new StoreGetAllProductModelService(_context);
        }
    }
    private IStoreGetProductModelWithAdditionalCodeService _storeGetProductModelWithAdditionalCodeService;
    public IStoreGetProductModelWithAdditionalCodeService storeGetProductModelWithAdditionalCodeService
    {
        get
        {
            return _storeGetProductModelWithAdditionalCodeService = _storeGetProductModelWithAdditionalCodeService ?? new StoreGetProductModelWithAdditionalCodeService(_context);
        }
    }
    private IStoreGetProductModelInBascketWithUserIdService _storeGetProductModelInBascketWithUserIdService;
    public IStoreGetProductModelInBascketWithUserIdService storeGetProductModelInBascketWithUserIdService
    {
        get
        {
            return _storeGetProductModelInBascketWithUserIdService = _storeGetProductModelInBascketWithUserIdService
                ?? new StoreGetProductModelInBascketWithUserIdService(_context, _appLogService, _httpContextAccessor);
        }
    }
    private IInsertNewSellFactorAndProductModelsService _insertNewSellFactorAndProductModelsService;
    public IInsertNewSellFactorAndProductModelsService insertNewSellFactorAndProductModelsService
    {
        get
        {
            return _insertNewSellFactorAndProductModelsService = _insertNewSellFactorAndProductModelsService ?? new InsertNewSellFactorAndProductModelsService(_context, _dateTimeService,_httpContextAccessor);
        }
    }
}