using Accounting.Application.Services.UserSection.User.Queries.GetSocialNumberTypeForUpdateUser;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.GetSocialNumberTypeForUpdateUser;

public interface IGetSocialNumberTypeForUpdateUserService
{
    ResultDto<List<ResultGetSocialNumberTypeForUpdateUserDto>> GetSocialNumberTypeForUpdateUser();
}