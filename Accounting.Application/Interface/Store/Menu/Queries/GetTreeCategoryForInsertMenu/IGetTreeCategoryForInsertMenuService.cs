using Accounting.Application.Services.Store.Menu.Queries.GetTreeCategoryForInsertMenu;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.Store.Menu.Queries.GetTreeCategoryForInsertMenu;

public interface IGetTreeCategoryForInsertMenuService
{
    ResultDto<List<ResultGetTreeCategoryForInsertMenuDto>> GetTreeCategoryForInsertMenu(ResultGetTokenDto resultGetTokenDto);
}