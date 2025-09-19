using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.BascketFavorite;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.DeleteProductModelFromBasket;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.InsertNewUserBascketFavorite;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.StorePortalInsertProductModelInBasket;
using Accounting.Application.Interface.Store.BascketFavorite.Commands.UpdateProductModelCountInBasket;
using Accounting.Application.Interface.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Application.Interface.Store.StorePortal.Commands.DeleteBasketFavorite;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetBascketCountWithUserId;
using Accounting.Application.Services.Application.SellFactorSection.InvoiceDraft.Commands.AddProductModelToInvoiceDraft;
using Accounting.Application.Services.Store.BascketFavorite.Commands.DeleteBasketFavorite;
using Accounting.Application.Services.Store.BascketFavorite.Commands.DeleteProductModelFromBasket;
using Accounting.Application.Services.Store.BascketFavorite.Commands.InsertNewUserBascketFavorite;
using Accounting.Application.Services.Store.BascketFavorite.Commands.StorePortalInsertProductModelInBasket;
using Accounting.Application.Services.Store.BascketFavorite.Commands.UpdateProductModelCountInBasket;
using Accounting.Application.Services.Store.BascketFavorite.Queries.GetProductModelInBascketWithUserId;
using Accounting.Application.Services.Store.StorePortal.Queries.GetBascketCountWithUserId;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.BascketFavorite;

public class BascketFavoriteFacad : IBascketFavoriteFacad
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public BascketFavoriteFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }
    private IInsertNewUserBascketService _insertNewUserBascketService;
    public IInsertNewUserBascketService insertNewUserBascketService
    {
        get
        {
            return _insertNewUserBascketService = _insertNewUserBascketService ?? new InsertNewUserBascketService(_context, _appLogService);
        }
    }

    private IStoreGetProductModelInBascketWithUserIdService _storeGetProductModelInBascketWithUserIdService;
    public IStoreGetProductModelInBascketWithUserIdService storeGetProductModelInBascketWithUserIdService
    {
        get
        {
            return _storeGetProductModelInBascketWithUserIdService = _storeGetProductModelInBascketWithUserIdService ??
                new StoreGetProductModelInBascketWithUserIdService(_context, _appLogService,_httpContextAccessor);
        }
    }
    private IStorePortalGetProductModelInBascketWithUserIdService _storePortalGetProductModelInBascketWithUserIdService;
    public IStorePortalGetProductModelInBascketWithUserIdService storePortalGetProductModelInBascketWithUserIdService
    {
        get
        {
            return _storePortalGetProductModelInBascketWithUserIdService = _storePortalGetProductModelInBascketWithUserIdService ??
                new StorePortalGetProductModelInBascketWithUserIdService(_context, _httpContextAccessor);
        }
    }
    private IGetBascketCountWithUserIdService _getBascketCountWithUserIdService;
    public IGetBascketCountWithUserIdService getBascketCountWithUserIdService
    {
        get
        {
            return _getBascketCountWithUserIdService = _getBascketCountWithUserIdService ??
                new GetBascketCountWithUserIdService(_context, _httpContextAccessor);
        }
    }

    private IDeleteProductModelFromBasketService _deleteProductModelFromBasketService;
    public IDeleteProductModelFromBasketService deleteProductModelFromBasketService
    {
        get
        {
            return _deleteProductModelFromBasketService = _deleteProductModelFromBasketService ??
                new DeleteProductModelFromBasketService(_context, _httpContextAccessor);
        }
    }

    private IDeleteBasketFavoriteService _deleteBasketFavoriteService;
    public IDeleteBasketFavoriteService deleteBasketFavoriteService
    {
        get
        {
            return _deleteBasketFavoriteService = _deleteBasketFavoriteService ??
                new DeleteBasketFavoriteService(_context, _httpContextAccessor);
        }
    }

    private IUpdateProductModelCountInBasketService _updateProductModelCountInBasketService;
    public IUpdateProductModelCountInBasketService updateProductModelCountInBasketService
    {
        get
        {
            return _updateProductModelCountInBasketService = _updateProductModelCountInBasketService ??
                new UpdateProductModelCountInBasketService(_context, _httpContextAccessor);
        }
    }
    private IStorePortalInsertProductModelInBasketService _storePortalInsertProductModelInBasketService;
    public IStorePortalInsertProductModelInBasketService storePortalInsertProductModelInBasketService
    {
        get
        {
            return _storePortalInsertProductModelInBasketService = _storePortalInsertProductModelInBasketService ??
                new StorePortalInsertProductModelInBasketService(_context, _httpContextAccessor,_dateTimeService);
        }
    }
}
