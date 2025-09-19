using Accounting.Application.Services.Store.Menu.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Menu.Commands.UpdateMenu;

public interface IUpdateMenuService
{
    ResultDto UpdateMenu(UpdateMenuFrm reqFrm);
}