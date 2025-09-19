using Accounting.Application.Services.Store.Menu.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.Menu.Commands.UpdateMenuParent;

public interface IUpdateMenuParentService
{
    ResultDto UpdateMenuParent(UpdateMenuParentFrm reqFrm);
}