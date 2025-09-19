using Accounting.Application.Services.DocumentSection.AccountGroup.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.UpdateAccountGroup;

public interface IUpdateAccountGroupService
{
    ResultDto UpdateAccountGroup(UpdateAccountGroupFrm reqFrm);
}