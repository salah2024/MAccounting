using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.DeleteProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.InsertProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Commands.UpdateProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Queries.GetAllLanguageForProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Queries.GetAllProductModelTranslate;
using Accounting.Application.Interface.ProductSection.ProductModelTranslate.Queries.GetProductModelTranslateWithId;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Commands.DeleteProductModelTranslate;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Commands.InsertProductModelTranslate;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Commands.UpdateProductModelTranslate;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Queries.GetAllProductModelTranslate;
using Accounting.Application.Services.ProductSection.ProductModelTranslate.Queries.GetProductModelTranslateWithId;
using Accounting.Application.Services.UserSection.User.Queries.GetAllLanguageForProductModelTranslate;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.ProductModelTranslate;

public class ProductModelTranslateFacad : IProductModelTranslateFacad
{
    private readonly IDataBaseContext _context;
    public ProductModelTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllProductModelTranslateService _getAllProductModelTranslateService;
    public IGetAllProductModelTranslateService getAllProductModelTranslateService
    {
        get
        {
            return _getAllProductModelTranslateService = _getAllProductModelTranslateService ?? new GetAllProductModelTranslateService(_context);
        }
    }

    private IInsertProductModelTranslateService _insertProductModelTranslateService;
    public IInsertProductModelTranslateService insertProductModelTranslateService
    {
        get
        {
            return _insertProductModelTranslateService = _insertProductModelTranslateService ?? new InsertProductModelTranslateService(_context);
        }
    }

    private IGetProductModelTranslateWithIdService _getProductModelTranslateWithIdService;
    public IGetProductModelTranslateWithIdService getProductModelTranslateWithIdService
    {
        get
        {
            return _getProductModelTranslateWithIdService = _getProductModelTranslateWithIdService ?? new GetProductModelTranslateWithIdService(_context);
        }
    }

    private IUpdateProductModelTranslateService _updateProductModelTranslateService;
    public IUpdateProductModelTranslateService updateProductModelTranslateService
    {
        get
        {
            return _updateProductModelTranslateService = _updateProductModelTranslateService ?? new UpdateProductModelTranslateService(_context);
        }
    }

    private IDeleteProductModelTranslateService _deleteProductModelTranslateService;
    public IDeleteProductModelTranslateService deleteProductModelTranslateService
    {
        get
        {
            return _deleteProductModelTranslateService = _deleteProductModelTranslateService ?? new DeleteProductModelTranslateService(_context);
        }
    }

    private IGetAllLanguageForProductModelTranslateService _getAllLanguageForProductModelTranslateService;
    public IGetAllLanguageForProductModelTranslateService getAllLanguageForProductModelTranslateService
    {
        get
        {
            return _getAllLanguageForProductModelTranslateService = _getAllLanguageForProductModelTranslateService ?? new GetAllLanguageForProductModelTranslateService(_context);
        }
    }
}