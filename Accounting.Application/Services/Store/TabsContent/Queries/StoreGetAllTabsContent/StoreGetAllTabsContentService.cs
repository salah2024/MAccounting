using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.TabsContent.Queries.StoreGetAllTabsContent;
using Accounting.Common.Dto;

namespace Accounting.Application.Services.Store.TabsContent.Queries.StoreGetAllTabsContent;

public class StoreGetAllTabsContentService: IStoreGetAllTabsContentService
{
    private IDataBaseContext _context;

    public StoreGetAllTabsContentService(IDataBaseContext context)
    {
        _context = context;
    }

    public ResultDto<List<ResultStoreGetAllTabsContentDto>> StoreGetAllTabsContent()
    {
        List<ResultStoreGetAllTabsContentDto> lstAllTabsContent = _context.TabsContents.Select(Tab => new ResultStoreGetAllTabsContentDto
        {
            CategoryId = Tab.CategoryId,
            TabContentName = Tab.BaseInfo.Name,
        }).ToList();
        return new ResultDto<List<ResultStoreGetAllTabsContentDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = lstAllTabsContent,
            ListCount = lstAllTabsContent.Count
        };
    }
}