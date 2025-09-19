using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.StorePortal;
using Accounting.Application.Interface.Store.StorePortal.Commands.InsertProductModelForOrderListing;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetAllProductModelForOrderListing;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetBrandForOrderListing;
using Accounting.Application.Interface.Store.StorePortal.Queries.GetCategoryForOrderListing;
using Accounting.Application.Interface.Store.StorePortal.Queries.StorePortalGetBrandMediaWithId;
using Accounting.Application.Interface.Store.StorePortal.Queries.StorePortalGetProductModelMediaWithId;
using Accounting.Application.Services.Store.StorePortal.Commands.InsertProductModelForOrderListing;
using Accounting.Application.Services.Store.StorePortal.Queries.GetAllProductModelForOrderListing;
using Accounting.Application.Services.Store.StorePortal.Queries.GetBrandForOrderListing;
using Accounting.Application.Services.Store.StorePortal.Queries.GetCategoryForOrderListing;
using Accounting.Application.Services.Store.StorePortal.Queries.StorePortalGetBrandMediaWithId;
using Accounting.Application.Services.Store.StorePortal.Queries.StorePortalGetProductModelMediaWithId;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.StorePortal;

public class StorePortalFacad : IStorePortalFacad
{
    private IDataBaseContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    public StorePortalFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor, IDateTimeService dateTimeService)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
    }
    private IGetAllProductModelForOrderListingService _getAllProductModelForOrderListingService;
    public IGetAllProductModelForOrderListingService getAllProductModelForOrderListingService
    {
        get
        {
            return _getAllProductModelForOrderListingService = _getAllProductModelForOrderListingService ?? new GetAllProductModelForOrderListingService(_context, _httpContextAccessor);
        }
    }

    private IGetBrandForOrderListingService _getBrandForOrderListingService;
    public IGetBrandForOrderListingService getBrandForOrderListingService
    {
        get
        {
            return _getBrandForOrderListingService = _getBrandForOrderListingService ?? new GetBrandForOrderListingService(_context);
        }
    }

    private IGetCategoryForOrderListingService _getCategoryForOrderListingService;
    public IGetCategoryForOrderListingService getCategoryForOrderListingService
    {
        get
        {
            return _getCategoryForOrderListingService = _getCategoryForOrderListingService ?? new GetCategoryForOrderListingService(_context, _httpContextAccessor);
        }
    }

    private IInsertProductModelForOrderListingService _insertProductModelForOrderListingService;
    public IInsertProductModelForOrderListingService insertProductModelForOrderListingService
    {
        get
        {
            return _insertProductModelForOrderListingService = _insertProductModelForOrderListingService ?? new InsertProductModelForOrderListingService(_context, _httpContextAccessor,_dateTimeService);
        }
    }

    private IStorePortalGetProductModelMediaWithIdService _storePortalGetProductModelMediaWithIdService;
    public IStorePortalGetProductModelMediaWithIdService storePortalGetProductModelMediaWithIdService
    {
        get
        {
            return _storePortalGetProductModelMediaWithIdService = _storePortalGetProductModelMediaWithIdService ?? new StorePortalGetProductModelMediaWithIdService(_context);
        }
    }
    private IStorePortalGetBrandMediaWithIdService _storePortalGetBrandMediaWithIdService;
    public IStorePortalGetBrandMediaWithIdService storePortalGetBrandMediaWithIdService
    {
        get
        {
            return _storePortalGetBrandMediaWithIdService = _storePortalGetBrandMediaWithIdService ?? new StorePortalGetBrandMediaWithIdService(_context);
        }
    }
}
