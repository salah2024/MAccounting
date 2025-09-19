using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Category;
using Accounting.Application.Interface.Store.Category.Queries.GetAllCategoryForTree;
using Accounting.Application.Services.Store.Category.Queries.GetAllCategoryForTree;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Category;

public class StoreCategoryFacad : IStoreCategoryFacad
{
    private readonly IDataBaseContext _context;
    public StoreCategoryFacad(IDataBaseContext context)
    {
        _context = context;
    }

    private IGetAllCategoryForTreeService _getAllCategoryForTreeService;
    public IGetAllCategoryForTreeService getAllCategoryForTreeService
    {
        get
        {
            return _getAllCategoryForTreeService = _getAllCategoryForTreeService ?? new GetAllCategoryForTreeService(_context);
        }
    }
}