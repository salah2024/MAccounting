using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Product.CategoryTranslate;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.DeleteCategoryTranslate;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.InsertCategoryTranslate;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Commands.UpdateCategoryTranslate;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetAllCategoryTranslate;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetCategoryTranslateWithId;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Commands.DeleteCategoryTranslate;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Commands.InsertCategoryTranslate;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Commands.UpdateCategoryTranslate;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Queries.GetAllCategoryTranslate;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Queries.GetCategoryTranslateWithId;
using Accounting.Application.Interface.ProductSection.CategoryTranslate.Queries.GetAllLanguageForCategoryTranslate;
using Accounting.Application.Services.ProductSection.CategoryTranslate.Queries.GetAllLanguageForCategoryTranslate;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Product.CategoryTranslate;

public class CategoryTranslateFacad : ICategoryTranslateFacad
{
    private readonly IDataBaseContext _context;
    public CategoryTranslateFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllCategoryTranslateService _getAllCategoryTranslateService;
    public IGetAllCategoryTranslateService getAllCategoryTranslateService
    {
        get
        {
            return _getAllCategoryTranslateService = _getAllCategoryTranslateService ?? new GetAllCategoryTranslateService(_context);
        }
    }

    private IInsertCategoryTranslateService _insertCategoryTranslateService;
    public IInsertCategoryTranslateService insertCategoryTranslateService
    {
        get
        {
            return _insertCategoryTranslateService = _insertCategoryTranslateService ?? new InsertCategoryTranslateService(_context);
        }
    }

    private IGetCategoryTranslateWithIdService _getCategoryTranslateWithIdService;
    public IGetCategoryTranslateWithIdService getCategoryTranslateWithIdService
    {
        get
        {
            return _getCategoryTranslateWithIdService = _getCategoryTranslateWithIdService ?? new GetCategoryTranslateWithIdService(_context);
        }
    }

    private IUpdateCategoryTranslateService _updateCategoryTranslateService;
    public IUpdateCategoryTranslateService updateCategoryTranslateService
    {
        get
        {
            return _updateCategoryTranslateService = _updateCategoryTranslateService ?? new UpdateCategoryTranslateService(_context);
        }
    }

    private IDeleteCategoryTranslateService _deleteCategoryTranslateService;
    public IDeleteCategoryTranslateService deleteCategoryTranslateService
    {
        get
        {
            return _deleteCategoryTranslateService = _deleteCategoryTranslateService ?? new DeleteCategoryTranslateService(_context);
        }
    }
    private IGetAllLanguageForCategoryTranslateService _getAllLanguageForCategoryTranslateService;
    public IGetAllLanguageForCategoryTranslateService getAllLanguageForCategoryTranslateService
    {
        get
        {
            return _getAllLanguageForCategoryTranslateService = _getAllLanguageForCategoryTranslateService 
                                                                ?? new GetAllLanguageForCategoryTranslateService(_context);
        }
    }
}