using Accounting.Application.Services.UserSection.User.Commands.LoginUser;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.LoginUser;

public interface ILoginUserService
{
    Task<ResultDto<ResultLoginUserDto>> CheckUserLogin(UserLoginFrm userLoginFrm);
}