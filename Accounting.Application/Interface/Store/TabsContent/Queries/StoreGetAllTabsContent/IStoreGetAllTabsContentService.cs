using Accounting.Application.Services.Store.TabsContent.Queries.StoreGetAllTabsContent;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.TabsContent.Queries.StoreGetAllTabsContent;

public interface IStoreGetAllTabsContentService
{
    ResultDto<List<ResultStoreGetAllTabsContentDto>> StoreGetAllTabsContent();
}