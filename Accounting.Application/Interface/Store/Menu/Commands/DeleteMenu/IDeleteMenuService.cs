using Accounting.Application.Services.Store.Menu.Commands.DeleteMenu;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Menu.Commands.DeleteMenu;

public interface IDeleteMenuService
{
    ResultDto DeleteMenu(RequestDeleteMenuDto request);
}