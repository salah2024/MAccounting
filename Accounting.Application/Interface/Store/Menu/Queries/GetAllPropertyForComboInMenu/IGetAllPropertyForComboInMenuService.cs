using Accounting.Application.Services.Store.Menu.Queries.GetAllPropertyForComboInMenu;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Menu.Queries.GetAllPropertyForComboInMenu;

public interface IGetAllPropertyForComboInMenuService
{
    ResultDto<List<ResultGetAllPropertyForComboInMenuDto>> GetAllPropertyForComboInMenu();
}