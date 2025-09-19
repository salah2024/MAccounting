using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.TabsContent;
using Accounting.Application.Interface.Store.TabsContent.Queries.StoreGetAllTabsContent;
using Accounting.Application.Services.Store.TabsContent.Queries.StoreGetAllTabsContent;

namespace Accounting.Application.Services.OtherSection.FacadPattern.Store.TabsContent;

public class TabsContentFacad : ITabsContentFacad
{
    private IDataBaseContext _context;
    public TabsContentFacad(IDataBaseContext context)
    {
        _context = context;
    }
    private IStoreGetAllTabsContentService _storeGetAllTabsContentService;
    public IStoreGetAllTabsContentService storeGetAllTabsContentService
    {
        get
        {
            return _storeGetAllTabsContentService = _storeGetAllTabsContentService ?? new StoreGetAllTabsContentService(_context);
        }
    }
}