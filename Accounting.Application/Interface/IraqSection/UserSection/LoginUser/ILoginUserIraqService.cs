using Accounting.Application.Services.IraqSection.UserSection.LoginUser;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.LoginUser;

public interface ILoginUserIraqService
{
    Task<ResultDto<ResultLoginUserIraqDto>> CheckUserLoginIraq(UserLoginIraqFrm userLoginFrm);
}