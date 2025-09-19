using Accounting.Application.Services.UserSection.UserGroup.Queries.GetAllUserGroupForCombo;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.UserGroup.Queries.GetAllUserGroupForCombo;

public interface IGetAllUserGroupForComboService
{
    ResultDto<List<ResultGetAllUserGroupForComboDto>> GetAllUserGroupForCombo(ResultGetTokenDto resultGetTokenDto);
}