using Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroupForCheckBox;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.UserGroup.Queries.GetAllUserGroupForCheckBox;

public interface IGetAllUserGroupForCheckBoxService
{
    ResultDto<List<ResultGetAllUserGroupForCheckBoxDto>> GetAllUserGroupForCheckBox(ResultGetTokenDto resultGetTokenDto);
}