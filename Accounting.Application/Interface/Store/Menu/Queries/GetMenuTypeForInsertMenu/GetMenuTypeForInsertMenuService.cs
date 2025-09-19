using Accounting.Application.Services.Store.Menu.Queries.GetMenuTypeForInsertMenu;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.Store.Menu.Queries.GetMenuTypeForInsertMenu;

public interface IGetMenuTypeForInsertMenuService
{
    ResultDto<List<ResultMenuTypeForMenuDto>> GetMenuTypeForInsertMenu(ResultGetTokenDto resultGetTokenDto);
}