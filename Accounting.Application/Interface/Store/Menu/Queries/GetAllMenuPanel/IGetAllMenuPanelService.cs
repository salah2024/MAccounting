using Accounting.Application.Services.Store.Menu.Queries.GetAllMenuPanel;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.Store.Menu.Queries.GetAllMenuPanel;

public interface IGetAllMenuPanelService
{
    ResultDto<List<ResultGetAllMenuPanelDto>> GetAllMenu(RequestGetAllMenuPanelDto Request, ResultGetTokenDto resultGetTokenDto);
}