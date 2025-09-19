using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.Search;
using Accounting.Application.Interface.Store.Search.StoreGetAllCategoriesWithName;
using Accounting.Application.Interface.Store.Search.StoreGetAllProductModelsWithName;
using Accounting.Application.Services.Store.Search.Queries.StoreGetAllCategoriesWithName;
using Accounting.Application.Services.Store.Search.Queries.StoreGetAllProductModelsWithName;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.Search;

public class StoreSearchFacad : IStoreSearchFacad
{
    private IDataBaseContext _context;
    public StoreSearchFacad(IDataBaseContext context)
    {
        _context = context;
    }
    private IStoreGetAllCategoriesWithNameService _storeGetAllCategoriesWithNameService;
    public IStoreGetAllCategoriesWithNameService storeGetAllCategoriesWithNameService
    {
        get
        {
            return _storeGetAllCategoriesWithNameService = _storeGetAllCategoriesWithNameService ?? new StoreGetAllCategoriesWithNameService(_context);
        }
    }
        
    private IStoreGetAllProductModelsWithNameService _storeGetAllProductModelsWithNameService;
    public IStoreGetAllProductModelsWithNameService storeGetAllProductModelsWithNameService
    {
        get
        {
            return _storeGetAllProductModelsWithNameService = _storeGetAllProductModelsWithNameService ?? new StoreGetAllProductModelsWithNameService(_context);
        }
    }
}