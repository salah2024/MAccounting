using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Brand;
using Accounting.Application.Interface.ProductSection.Brand.Commands.DeleteBrand;
using Accounting.Application.Interface.ProductSection.Brand.Commands.DeleteBrandMedia;
using Accounting.Application.Interface.ProductSection.Brand.Commands.DisplayBrand;
using Accounting.Application.Interface.ProductSection.Brand.Commands.InsertBrandMedia;
using Accounting.Application.Interface.ProductSection.Brand.Commands.InsertNewBrand;
using Accounting.Application.Interface.ProductSection.Brand.Commands.UpdateBrand;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetAllBrand;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetAllBrandMedia;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetBrandMediaWithId;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetBrandWithId;
using Accounting.Application.Interface.ProductSection.Brand.Queries.GetMediaTypeForBrandMedia;
using Accounting.Application.Interface.Store.Brand.Queries;
using Accounting.Application.Services.ProductSection.Brand.Commands.DeleteBrand;
using Accounting.Application.Services.ProductSection.Brand.Commands.DeleteBrandMedia;
using Accounting.Application.Services.ProductSection.Brand.Commands.DisplayBrand;
using Accounting.Application.Services.ProductSection.Brand.Commands.InsertBrandMedia;
using Accounting.Application.Services.ProductSection.Brand.Commands.InsertNewBrand;
using Accounting.Application.Services.ProductSection.Brand.Commands.UpdateBrand;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrand;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetAllBrandMedia;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetBrandMediaWithId;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetBrandWithId;
using Accounting.Application.Services.ProductSection.Brand.Queries.GetMediaTypeForBrandMedia;
using Accounting.Application.Services.Store.Brand.Queries.GetAllBrandForStore;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.Brand;

public class BrandFacad(IDataBaseContext context, IHttpContextAccessor httpContextAccessor) :IBrandFacad
{
    private readonly IDataBaseContext _context= context;
    private readonly IHttpContextAccessor _httpContextAccessor= httpContextAccessor;

    private IGetAllBrandForStoreService _getAllBrandForStoreService;
    public IGetAllBrandForStoreService getAllBrandForStoreService
    {
        get
        {
            return _getAllBrandForStoreService = _getAllBrandForStoreService ?? new GetAllBrandForStoreService(_context,_httpContextAccessor);
        }
    }

    private IInsertNewBrandService _insertNewBrandService;
    public IInsertNewBrandService insertNewBrandService
    {
        get
        {
            return _insertNewBrandService = _insertNewBrandService ?? new InsertNewBrandService(_context);
        }
    }

    private IUpdateBrandService _updateBrandService;
    public IUpdateBrandService updateBrandService
    {
        get
        {
            return _updateBrandService = _updateBrandService ?? new UpdateBrandService(_context);
        }
    }

    private IInsertBrandMediaService _insertBrandMediaService;
    public IInsertBrandMediaService insertBrandMediaService
    {
        get
        {
            return _insertBrandMediaService = _insertBrandMediaService ?? new InsertBrandMediaService(_context);
        }
    }

    private IDeleteBrandService _deleteBrandService;
    public IDeleteBrandService deleteBrandService
    {
        get
        {
            return _deleteBrandService = _deleteBrandService ?? new DeleteBrandService(_context);
        }
    }

    private IDeleteBrandMediaService _deleteBrandMediaService;
    public IDeleteBrandMediaService deleteBrandMediaService
    {
        get
        {
            return _deleteBrandMediaService = _deleteBrandMediaService ?? new DeleteBrandMediaService(_context);
        }
    }

    private IGetAllBrandService _getAllBrandService;
    public IGetAllBrandService getAllBrandService
    {
        get
        {
            return _getAllBrandService = _getAllBrandService ?? new GetAllBrandService(_context);
        }
    }

    private IGetAllBrandMediaService _getAllBrandMediaService;
    public IGetAllBrandMediaService getAllBrandMediaService
    {
        get
        {
            return _getAllBrandMediaService = _getAllBrandMediaService ?? new GetAllBrandMediaService(_context);
        }
    }

    private IGetBrandMediaWithIdService _getBrandMediaWithIdService;
    public IGetBrandMediaWithIdService getBrandMediaWithIdService
    {
        get
        {
            return _getBrandMediaWithIdService = _getBrandMediaWithIdService ?? new GetBrandMediaWithIdService(_context);
        }
    }

    private IGetBrandWithIdService _getBrandWithIdService;
    public IGetBrandWithIdService getBrandWithIdService
    {
        get
        {
            return _getBrandWithIdService = _getBrandWithIdService ?? new GetBrandWithIdService(_context);
        }
    }

    private IGetMediaTypeForBrandMediaService _getMediaTypeForBrandMediaService;
    public IGetMediaTypeForBrandMediaService getMediaTypeForBrandMediaService
    {
        get
        {
            return _getMediaTypeForBrandMediaService = _getMediaTypeForBrandMediaService ?? new GetMediaTypeForBrandMediaService(_context);
        }
    }
    private IDisplayBrandService _displayBrandService;
    public IDisplayBrandService displayBrandService
    {
        get
        {
            return _displayBrandService = _displayBrandService ?? new DisplayBrandService(_context);
        }
    }
}