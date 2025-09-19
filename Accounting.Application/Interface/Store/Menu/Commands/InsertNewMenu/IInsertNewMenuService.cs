using Accounting.Application.Services.Store.Menu.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Menu.Commands.InsertNewMenu;

public interface IInsertNewMenuService
{
    ResultDto InsertNewMenu(InsertNewMenuFrm request);
}