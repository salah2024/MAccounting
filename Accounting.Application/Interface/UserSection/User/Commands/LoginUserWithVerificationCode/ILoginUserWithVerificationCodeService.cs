using Accounting.Application.Services.UserSection.User.Commands.LoginUserWithVerificationCode;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands.LoginUserWithVerificationCode;

public interface ILoginUserWithVerificationCodeService
{
    ResultDto<ResultLoginUserWithVerificationCodeDto> CheckLoginWithVerificationCode(UserLoginWithVerificationCodeFrm userLoginWithVerificationCodeFrm);
}