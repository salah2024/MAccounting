using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.ProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.DeleteProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.InsertProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Commands.UpdateProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetAllLanguageForProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetAllProductTranslate;
using Accounting.Application.Interface.ProductSection.ProductTranslate.Queries.GetProductTranslateWithId;
using Accounting.Application.Services.ProductSection.ProductTranslate.Commands.DeleteProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Commands.InsertProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Commands.UpdateProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetAllLanguageForProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetAllProductTranslate;
using Accounting.Application.Services.ProductSection.ProductTranslate.Queries.GetProductTranslateWithId;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.ProductTranslate;

public class ProductTranslateFacad : IProductTranslateFacad
{
    private readonly IDataBaseContext _context;
    public ProductTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllProductTranslateService _getAllProductTranslateService;
    public IGetAllProductTranslateService getAllProductTranslateService
    {
        get
        {
            return _getAllProductTranslateService = _getAllProductTranslateService ?? new GetAllProductTranslateService(_context);
        }
    }

    private IInsertProductTranslateService _insertProductTranslateService;
    public IInsertProductTranslateService insertProductTranslateService
    {
        get
        {
            return _insertProductTranslateService = _insertProductTranslateService ?? new InsertProductTranslateService(_context);
        }
    }

    private IGetProductTranslateWithIdService _getProductTranslateWithIdService;
    public IGetProductTranslateWithIdService getProductTranslateWithIdService
    {
        get
        {
            return _getProductTranslateWithIdService = _getProductTranslateWithIdService ?? new GetProductTranslateWithIdService(_context);
        }
    }

    private IUpdateProductTranslateService _updateProductTranslateService;
    public IUpdateProductTranslateService updateProductTranslateService
    {
        get
        {
            return _updateProductTranslateService = _updateProductTranslateService ?? new UpdateProductTranslateService(_context);
        }
    }

    private IDeleteProductTranslateService _deleteProductTranslateService;
    public IDeleteProductTranslateService deleteProductTranslateService
    {
        get
        {
            return _deleteProductTranslateService = _deleteProductTranslateService ?? new DeleteProductTranslateService(_context);
        }
    }

    private IGetAllLanguageForProductTranslateService _getAllLanguageForProductTranslateService;
    public IGetAllLanguageForProductTranslateService getAllLanguageForProductTranslateService
    {
        get
        {
            return _getAllLanguageForProductTranslateService = _getAllLanguageForProductTranslateService ?? new GetAllLanguageForProductTranslateService(_context);
        }
    }
}