using Accounting.Application.Services.UserSection.User.Queries.GetSocialTypeForInsertUser;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetSocialTypeForInsertUser;

public interface IGetSocialTypeForInsertUserService
{
    Task<ResultDto<List<ResultGetSocialTypeForInsertUserDto>>> GetSocialTypeForInsertUser();
}