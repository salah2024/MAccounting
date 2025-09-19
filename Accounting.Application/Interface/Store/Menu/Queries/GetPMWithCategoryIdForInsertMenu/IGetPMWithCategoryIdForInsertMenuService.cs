using Accounting.Application.Services.Store.Menu.Queries.GetPMWithCategoryIdForInsertMenu;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.Store.Menu.Queries.GetPMWithCategoryIdForInsertMenu;

public interface IGetPMWithCategoryIdForInsertMenuService
{
    ResultDto<List<ResultPMWithCategoryIdForInsertMenuDto>>
        GetPMWithCategoryIdForInsertMenu(RequestGetAllPMWithCategoryIdForInsertMenuDto Request, ResultGetTokenDto resultGetTokenDto);
}