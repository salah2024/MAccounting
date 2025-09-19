using Accounting.Common.Dto;
using Accounting.Application.Services.Application.Users.Commands.LoginUser;
using Accounting.Application.Services.Application.Users.Forms;

namespace Accounting.Application.Interface.Application.Users.Commands.LoginUser;

public interface ILoginUserInAppService
{
    ResultDto<ResultLoginUserInAppDto> CheckUserLoginInApp(UserLoginInAppFrm userLoginFrm);
}