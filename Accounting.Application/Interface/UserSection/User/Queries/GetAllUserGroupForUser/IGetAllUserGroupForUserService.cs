using Accounting.Application.Services.UserSection.User.Queries.GetAllUserGroupForUser;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetAllUserGroupForUser;

public interface IGetAllUserGroupForUserService
{
    ResultDto<List<ResultGetAllUserGroupForUserDto>> GetAllUserGroupForUser(ResultGetTokenDto resultGetTokenDto);
}