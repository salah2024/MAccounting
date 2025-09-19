using Accounting.Application.Services.DocumentSection.AccountGroup.Commands.DeleteAccountGroup;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.DeleteAccountGroup;

public interface IDeleteAccountGroupService
{
    ResultDto DeleteAccountGroup(RequestDeleteAccountGroupDto request);
}