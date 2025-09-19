using Accounting.Application.Services.Store.Menu.Queries.GetAllSubPropertyForComboInMenu;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Menu.Queries.GetAllSubPropertyForComboInMenu;

public interface IGetAllSubPropertyForComboInMenuService
{
    ResultDto<List<ResultGetAllSubPropertyForComboInMenuDto>>
        GetAllSubPropertyForComboInMenu(RequestGetAllSubPropertyForComboInMenuDto Request);
}