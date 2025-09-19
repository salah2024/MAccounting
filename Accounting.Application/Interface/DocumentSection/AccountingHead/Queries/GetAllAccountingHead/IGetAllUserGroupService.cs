using Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroup;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;

public interface IGetAllUserGroupService
{
    public ResultDto<List<ResultAllUserGroupDto>> GetAllUserGroup(RequestAllUserGroupDto Request, ResultGetTokenDto resultGetTokenDto);
}