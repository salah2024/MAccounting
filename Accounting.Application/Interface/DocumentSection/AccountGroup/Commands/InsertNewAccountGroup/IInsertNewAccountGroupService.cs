using Accounting.Application.Services.DocumentSection.AccountGroup.Commands.InsertNewAccountGroup;
using Accounting.Application.Services.DocumentSection.AccountGroup.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountGroup.Commands.InsertNewAccountGroup;

public interface IInsertNewAccountGroupService
{
    ResultDto<ResultAddNewAccountGroupDto> InsertNewAccountGroup(NewAccountGroupFrm reFrm);
}