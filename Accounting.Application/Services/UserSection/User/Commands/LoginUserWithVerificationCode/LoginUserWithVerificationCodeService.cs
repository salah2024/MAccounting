using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.LoginUserWithVerificationCode;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.UserSection.User.Commands.LoginUserWithVerificationCode;

public class LoginUserWithVerificationCodeService : ILoginUserWithVerificationCodeService
{
    private IDataBaseContext _context;
    public LoginUserWithVerificationCodeService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultLoginUserWithVerificationCodeDto> CheckLoginWithVerificationCode(UserLoginWithVerificationCodeFrm u)
    {
        var checkUser = _context.Users.Include(a => a.UserIdentity)
            .Where(b => b.UserIdentity.UserName == u.UserName && b.UserIdentity.Password == u.Password)
            .SelectMany(c => c.VerificationCode).Select(z => new { z.VerificationCode, z.InsertDateTime, z.UserInfoId,z.ID}).OrderByDescending(z => z.InsertDateTime).FirstOrDefault();
        if (checkUser != null)
        {
            if (checkUser.VerificationCode == u.VerificationCode)
            {
                if (checkUser.InsertDateTime.AddMinutes(10) > DateTime.Now)
                {
                    return new ResultDto<ResultLoginUserWithVerificationCodeDto>()
                    {
                        IsSuccess = true,
                        Message = "اطلاعات کاربر تایید شد",
                        Data = new ResultLoginUserWithVerificationCodeDto()
                        {
                            Token = ApiToken.CreateNewToken(checkUser.ID.ToString()),
                        }
                    };
                }
                else
                {
                    return new ResultDto<ResultLoginUserWithVerificationCodeDto>()
                    {
                        IsSuccess = false,
                        Message = "کد کاربر منقضی شده است",
                        Data = new ResultLoginUserWithVerificationCodeDto()

                    };
                }
            }
        }
        return new ResultDto<ResultLoginUserWithVerificationCodeDto>()
        {
            IsSuccess = false,
            Message = "اطلاعات ورودی نامعتبر است",
            Data = new ResultLoginUserWithVerificationCodeDto()

        };
    }
}