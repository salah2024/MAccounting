using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.BrandTranslate;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.DeleteBrandTranslate;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.InsertBrandTranslate;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Commands.UpdateBrandTranslate;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetAllBrandTranslate;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetBrandTranslateWithId;
using Accounting.Application.Services.ProductSection.BrandTranslate.Commands.DeleteBrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Commands.InsertBrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Commands.UpdateBrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetAllBrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetBrandTranslateWithId;
using Accounting.Application.Interface.ProductSection.BrandTranslate.Queries.GetAllLanguageForBrandTranslate;
using Accounting.Application.Services.ProductSection.BrandTranslate.Queries.GetAllLanguageForBrandTranslate;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.BrandTranslate;

public class BrandTranslateFacad : IBrandTranslateFacad
{
    private readonly IDataBaseContext _context;
    public BrandTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllBrandTranslateService _getAllBrandTranslateService;
    public IGetAllBrandTranslateService getAllBrandTranslateService
    {
        get
        {
            return _getAllBrandTranslateService = _getAllBrandTranslateService ?? new GetAllBrandTranslateService(_context);
        }
    }

    private IInsertBrandTranslateService _insertBrandTranslateService;
    public IInsertBrandTranslateService insertBrandTranslateService
    {
        get
        {
            return _insertBrandTranslateService = _insertBrandTranslateService ?? new InsertBrandTranslateService(_context);
        }
    }

    private IGetBrandTranslateWithIdService _getBrandTranslateWithIdService;
    public IGetBrandTranslateWithIdService getBrandTranslateWithIdService
    {
        get
        {
            return _getBrandTranslateWithIdService = _getBrandTranslateWithIdService ?? new GetBrandTranslateWithIdService(_context);
        }
    }

    private IUpdateBrandTranslateService _updateBrandTranslateService;
    public IUpdateBrandTranslateService updateBrandTranslateService
    {
        get
        {
            return _updateBrandTranslateService = _updateBrandTranslateService ?? new UpdateBrandTranslateService(_context);
        }
    }

    private IDeleteBrandTranslateService _deleteBrandTranslateService;
    public IDeleteBrandTranslateService deleteBrandTranslateService
    {
        get
        {
            return _deleteBrandTranslateService = _deleteBrandTranslateService ?? new DeleteBrandTranslateService(_context);
        }
    }
    private IGetAllLanguageForBrandTranslateService _getAllLanguageForBrandTranslateService;
    public IGetAllLanguageForBrandTranslateService getAllLanguageForBrandTranslateService
    {
        get
        {
            return _getAllLanguageForBrandTranslateService = _getAllLanguageForBrandTranslateService 
                                                             ?? new GetAllLanguageForBrandTranslateService(_context);
        }
    }
}