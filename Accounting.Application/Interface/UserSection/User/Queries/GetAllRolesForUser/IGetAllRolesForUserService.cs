using Accounting.Application.Services.UserSection.User.Queries.GetAllRolesForUser;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetAllRolesForUser;

public interface IGetAllRolesForUserService
{
    ResultDto<List<ResultAllRolesForUserDto>> GetAllRolesForUser(ResultGetTokenDto resultGetTokenDto);
}