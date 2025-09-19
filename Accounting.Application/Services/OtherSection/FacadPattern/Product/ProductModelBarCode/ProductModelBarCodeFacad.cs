using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelBarCode;
using Accounting.Application.Interface.ProductSection.ProductModelBarCode.Cammands;
using Accounting.Application.Interface.ProductSection.ProductModelBarCode.Queries;
using Accounting.Application.Services.ProductSection.ProductModelBarCode.Commands;
using Accounting.Application.Services.ProductSection.ProductModelBarCode.Queries.GetAllProductModelBarCode;
using Accounting.Application.Services.ProductSection.ProductModelBarCode.Queries.GetProductModelBarCodeWithId;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.ProductModelBarCode;

public class ProductModelBarCodeFacad : IProductModelBarCodeFacad
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public ProductModelBarCodeFacad(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    private IInsertNewProductModelBarCodeService _insertNewProductModelBarCodeService;
    public IInsertNewProductModelBarCodeService insertNewProductModelBarCodeService
    {
        get
        {
            return _insertNewProductModelBarCodeService = _insertNewProductModelBarCodeService ?? new InsertNewProductModelBarCodeService(_context, _appLogService);
        }
    }

    private IUpdateProductModelBarCodeService _updateProductModelBarCodeService;
    public IUpdateProductModelBarCodeService updateProductModelBarCodeService
    {
        get
        {
            return _updateProductModelBarCodeService = _updateProductModelBarCodeService ?? new UpdateProductModelBarCodeService(_context, _appLogService);
        }
    }

    private IGetAllProductModelBarCodeService _getAllProductModelBarCodeService;
    public IGetAllProductModelBarCodeService getAllProductModelBarCodeService
    {
        get
        {
            return _getAllProductModelBarCodeService = _getAllProductModelBarCodeService ?? new GetAllProductModelBarCodeService(_context, _appLogService);
        }
    }

    private IGetProductModelBarCodeWithIdService _getProductModelBarCodeWithIdService;
    public IGetProductModelBarCodeWithIdService getProductModelBarCodeWithIdService
    {
        get
        {
            return _getProductModelBarCodeWithIdService = _getProductModelBarCodeWithIdService ?? new GetProductModelBarCodeWithIdService(_context, _appLogService);
        }
    }

    private IDeleteProductModelBarCodeService _deleteProductModelBarCodeService;
    public IDeleteProductModelBarCodeService deleteProductModelBarCodeService
    {
        get
        {
            return _deleteProductModelBarCodeService = _deleteProductModelBarCodeService ?? new DeleteProductModelBarCodeService(_context, _appLogService);
        }
    }
}