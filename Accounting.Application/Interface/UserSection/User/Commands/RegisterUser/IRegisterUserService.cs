using Accounting.Application.Services.UserSection.User.Commands.RegisterUser;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Commands;

public interface IRegisterUserService
{
    ResultWithValidationDto<ResultRegisterUserDto> RegisterUser(UserRegisterFrm userRegister);
}