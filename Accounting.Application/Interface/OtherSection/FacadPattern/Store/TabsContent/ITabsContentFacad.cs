using Accounting.Application.Interface.Store.TabsContent.Queries.StoreGetAllTabsContent;

namespace Accounting.Application.Interface.OtherSection.FacadPattern.Store.TabsContent;

public interface ITabsContentFacad
{
    IStoreGetAllTabsContentService storeGetAllTabsContentService { get; }
}