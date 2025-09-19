using Accounting.Application.Services.Store.User.RegisterUser.Commands;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.Store.User.RegisterUser.Commands;

public interface IRegisterUserServices
{
    public Task<(ResultDto Result, bool Succeeded)> RegisterUserAsync(RequestRegisterUserDto request);
    public Task<(ResultDto result, bool Succeeded)> ConfirmCodeRegisterUserAsync(ResultConfirmCodeForRegisterUserDto request);
}