using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.ChangePasswordUserByAdmin;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Constants;
using Accounting.Common.Dto;
using Accounting.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Application.Services.UserSection.User.Commands.ChangePasswordUserByAdmin;

public class ChangePasswordUserByAdminService(
    IApplicationUserManager userManager,
    IApplicationSignInManager signInManager, 
    IDataBaseContext context)
    : IChangePasswordUserByAdminService
{
    private readonly IApplicationUserManager _userManager = userManager;
    private readonly IApplicationSignInManager _signInManager = signInManager;
    private readonly IDataBaseContext _context = context;
    public async Task<ResultDto> ChangePasswordUserByAdmin(ChangePasswordUserByAdminFrm reqFrm)
    {
        var resultDto = new ResultDto { IsSuccess = false };
        if (reqFrm.Password != reqFrm.ConfirmPassword)
        {
            resultDto.Message = ConstantKeys.PasswordDoNotMatch;
            return resultDto;
        }
        clsUserInfo user = await _userManager.FindByIdAsync(reqFrm.UserId.ToString());
        if (user == null)
        {
            resultDto.Message = ConstantKeys.UserNotFound;
            return resultDto;
        }
        var isSameAsOldPassword = await _userManager.CheckPasswordAsync(user, reqFrm.Password);
        if (isSameAsOldPassword)
        {
            resultDto.Message = ConstantKeys.PasswordIsSameAsOld;
            return resultDto;
        }
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, reqFrm.Password);
        if (result.Succeeded)
        {
            user.HashedPasswordByArgon2 = reqFrm.Password;
            resultDto.IsSuccess = true;
            resultDto.Message = ConstantKeys.SuccessAddPassword;
            await _context.SaveChangesAsync();
            
        }
        if (!result.Succeeded)
        {
            resultDto.Message = string.Join(", ", result.Errors.Select(c => c.Description));
        }
       
        return resultDto;
    }
}