using Accounting.Application.Services.UserSection.User.Queries.GetWorkFollowForUser;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetWorkFollowForUser;

public interface IGetWorkFollowForUserService
{
    ResultDto<List<ResultWorkFollowForUserDto>> GetWorkFollowForUser(RequestWorkFollowForUserDto Request);
}