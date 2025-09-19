using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.Product;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetAllProductMedia;
using Accounting.Application.Interface.ProductSection.Product.Commands.ActiveDeActiveProduct;
using Accounting.Application.Interface.ProductSection.Product.Commands.DeleteProduct;
using Accounting.Application.Interface.ProductSection.Product.Commands.DeleteProductMedia;
using Accounting.Application.Interface.ProductSection.Product.Commands.InsertNewProduct;
using Accounting.Application.Interface.ProductSection.Product.Commands.InsertProductMedia;
using Accounting.Application.Interface.ProductSection.Product.Commands.UpdateProduct;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetAllProduct;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetBrandsForProductInsert;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetCategoryForComboInProduct;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetGenerateCodeForProductInsert;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetMediaTypeForProductMedia;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetProductForDetails;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetProductMediaWithId;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetProductWithId;
using Accounting.Application.Services.ProductSection.Product.Commands.ActiveDeActiveProduct;
using Accounting.Application.Services.ProductSection.Product.Commands.DeleteProduct;
using Accounting.Application.Services.ProductSection.Product.Commands.DeleteProductMedia;
using Accounting.Application.Services.ProductSection.Product.Commands.InsertNewProduct;
using Accounting.Application.Services.ProductSection.Product.Commands.InsertProductMedia;
using Accounting.Application.Services.ProductSection.Product.Commands.UpdateProduct;
using Accounting.Application.Services.ProductSection.Product.Queries.GetAllProduct;
using Accounting.Application.Services.ProductSection.Product.Queries.GetAllProductMedia;
using Accounting.Application.Services.ProductSection.Product.Queries.GetBrandsForProductInsert;
using Accounting.Application.Services.ProductSection.Product.Queries.GetCategoryForComboInProduct;
using Accounting.Application.Services.ProductSection.Product.Queries.GetGenerateCodeForProductInsert;
using Accounting.Application.Services.ProductSection.Product.Queries.GetMediaTypeForProductMedia;
using Accounting.Application.Services.ProductSection.Product.Queries.GetProductForDetails;
using Accounting.Application.Services.ProductSection.Product.Queries.GetProductMediaWithId;
using Accounting.Application.Services.ProductSection.Product.Queries.GetProductWithId;
using DbLogger.Core.Application;
using Microsoft.AspNetCore.Http;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.Product;

public class ProductFacad : IProductFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDateTimeService _dateTimeService;
    private readonly IApplicationUserManager _userManager;
    public ProductFacad(
        IDataBaseContext context,
        IAppLogService appLogService,
        IHttpContextAccessor httpContextAccessor,
        IDateTimeService dateTimeService,
        IApplicationUserManager userManager)
    {
        _context = context;
        _appLogService = appLogService;
        _httpContextAccessor = httpContextAccessor;
        _dateTimeService = dateTimeService;
        _userManager = userManager;
    }
    private IGetGenerateCodeForProductInsertService _getGenerateCodeForProductInsertService;
    public IGetGenerateCodeForProductInsertService getGenerateCodeForProductInsertService
    {
        get
        {
            return _getGenerateCodeForProductInsertService = _getGenerateCodeForProductInsertService ?? new GetGenerateCodeForProductInsertService(_context);
        }
    }

    private IGetCategoryForComboInProductService _getCategoryForComboInProductService;
    public IGetCategoryForComboInProductService getCategoryForComboInProductService
    {
        get
        {
            return _getCategoryForComboInProductService = _getCategoryForComboInProductService ?? new GetCategoryForComboInProductService(_context, _httpContextAccessor);
        }
    }

    private IGetAllProductService _getAllProductService;
    public IGetAllProductService getAllProductService
    {
        get
        {
            return _getAllProductService = _getAllProductService ?? new GetAllProductService(_context, _httpContextAccessor);
        }
    }

    private IGetProductWithIdService _getProductWithIdService;
    public IGetProductWithIdService getProductWithIdService
    {
        get
        {
            return _getProductWithIdService = _getProductWithIdService ?? new GetProductWithIdService(_context, _appLogService);
        }
    }

    private IInsertNewProductService? _insertNewProductService;
    public IInsertNewProductService insertNewProductService
    {
        get
        {
            return _insertNewProductService ??= new InsertNewProductService(_context, _dateTimeService, _httpContextAccessor);
        }
    }

    private IUpdateProductService _updateProductService;
    public IUpdateProductService updateProductService
    {
        get
        {
            return _updateProductService = _updateProductService ?? new UpdateProductService(_context, _dateTimeService, _userManager);
        }
    }

    private IActiveDeActiveProductService? _activeDeActiveProductService;
    public IActiveDeActiveProductService activeDeActiveProductService
    {
        get
        {
            return _activeDeActiveProductService ??= new ActiveDeActiveProductService(_context, _appLogService);
        }
    }

    private IGetProductForDetailsService _getProductForDetailsService;
    public IGetProductForDetailsService getProductForDetailsService
    {
        get
        {
            return _getProductForDetailsService = _getProductForDetailsService ?? new GetProductForDetailsService(_context, _appLogService);
        }
    }

    private IInsertProductMediaService _insertProductMediaService;
    public IInsertProductMediaService insertProductMediaService
    {
        get
        {
            return _insertProductMediaService = _insertProductMediaService ?? new InsertProductMediaService(_context, _appLogService);
        }
    }

    private IGetAllProductMediaService _getAllProductMediaService;
    public IGetAllProductMediaService getAllProductMediaService
    {
        get
        {
            return _getAllProductMediaService = _getAllProductMediaService ?? new GetAllProductMediaService(_context, _appLogService);
        }
    }
    private IDeleteProductMediaService _deleteProductMediaService;
    public IDeleteProductMediaService deleteProductMediaService
    {
        get
        {
            return _deleteProductMediaService = _deleteProductMediaService ?? new DeleteProductMediaService(_context, _appLogService);
        }
    }
    private IDeleteProductService? _deleteProductService;
    public IDeleteProductService deleteProductService
    {
        get
        {
            return _deleteProductService ??= new DeleteProductService(_context, _dateTimeService, _httpContextAccessor);
        }
    }
    private IGetMediaTypeForProductMediaService _getMediaTypeForProductMediaService;
    public IGetMediaTypeForProductMediaService getMediaTypeForProductMediaService
    {
        get
        {
            return _getMediaTypeForProductMediaService = _getMediaTypeForProductMediaService ?? new GetMediaTypeForProductMediaService(_context, _appLogService);
        }
    }
    private IGetBrandsForProductInsertService _getBrandsForProductInsertService;
    public IGetBrandsForProductInsertService getBrandsForProductInsertService
    {
        get
        {
            return _getBrandsForProductInsertService = _getBrandsForProductInsertService ?? new GetBrandsForProductInsertService(_context, _appLogService);
        }
    }

    private IGetProductMediaWithIdService _getProductMediaWithIdService;
    public IGetProductMediaWithIdService getProductMediaWithIdService
    {
        get
        {
            return _getProductMediaWithIdService = _getProductMediaWithIdService ?? new GetProductMediaWithIdService(_context, _appLogService);
        }
    }
}