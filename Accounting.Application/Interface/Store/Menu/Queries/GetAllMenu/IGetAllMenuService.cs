using Accounting.Application.Services.Store.Menu.Queries.GetAllMenu;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Menu.Queries.GetAllMenu;

public interface IGetAllMenuService
{
    ResultDto<List<ResultGetAllMenuDto>> GetAllMenu(string LangId);
}