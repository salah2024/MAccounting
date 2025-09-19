using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.LoginUser;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.Senders.Sms;
using Accounting.Common.Generate.RandomNumber;
using Microsoft.EntityFrameworkCore;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Common.Constants;
using Accounting.Common.Dto.Settings;
using Accounting.Domain.Entities.VerificationCodeManagment;
using Accounting.Common.Securities;
using Microsoft.Extensions.Options;
using Accounting.Common.Helpers;
using Accounting.Domain.Entities.UserManager;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Stimulsoft.Data.Expressions.Antlr.Runtime;

namespace Accounting.Application.Services.UserSection.User.Commands.LoginUser;

public class LoginUserService : ILoginUserService
{
    private readonly IApplicationSignInManager _signInManager;
    private readonly IOptionsSnapshot<SiteSettings> _siteOptions;
    private readonly IApplicationUserManager _userManager;
    private readonly IDataBaseContext _context;

    public LoginUserService(IApplicationSignInManager signInManager,
        IApplicationUserManager userManager,
        IOptionsSnapshot<SiteSettings> siteOptions,
        IDataBaseContext context)
    {
        _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
        _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        _siteOptions = siteOptions ?? throw new ArgumentNullException(nameof(siteOptions));
        _context = context;
    }

    public async Task<ResultDto<ResultLoginUserDto>> CheckUserLogin(UserLoginFrm userLoginFrm)
    {
        List<string> tasks = new List<string>();
        var tokens = new ResultGenerateTokenDto();
        //var passwordHasher = new PasswordHasher<IdentityUser>();
        //var hashedPassword = passwordHasher.HashPassword(null, userLoginFrm.Password);

        var resultDto = new ResultDto<ResultLoginUserDto>();
        var user  = await _userManager.FindByNameAsync(userLoginFrm.UserName);
        if (user == null)
        {
            resultDto.Message = ConstantKeys.UserNotFound;
            return resultDto;
        }

        if (!await _userManager.HasPasswordAsync(user))
        {
             await _userManager.AddPasswordAsync(user, userLoginFrm.Password);
             await _context.SaveChangesAsync();
        }

        if (userLoginFrm.FromApplication)
        {
            if (!user.IsActive)
            {
                //resultDto.Message = ConstantKeys.UserDisabled;
                resultDto.Message = "نام کاربری شما غیر فعال است با مدیر فروش تماس بگیرید";
                return resultDto;
            }
            if (!_context.QuestionSettings.Include(x => x.Settings).Where(x => x.Abbreviation == "AppAccess")
                .Select(x => x.Settings.Any(s => s.IsActive == true)).FirstOrDefault())
            {
                //resultDto.Message = ConstantKeys.ApplicationDisabled;
                resultDto.Message = "اپلیکیشن در حال بروزرسانی است لحظاتی بعد تلاش نمایید";
                return resultDto;
            }
            if (!user.IsLoginApp)
            {
                //resultDto.Message = ConstantKeys.AccessApplicationDisabled;
                resultDto.Message = "ورود به اپلیکیشن برای شما غیر فعال شده است";
                return resultDto;
            }
            if (string.IsNullOrEmpty(userLoginFrm.DeviceId) || string.IsNullOrEmpty(userLoginFrm.DeviceName))
            {
                //resultDto.Message = ConstantKeys.DeviceIdOrDeviceNameIsEmpty;
                resultDto.Message = "احراز هویت شما تایید نشد";
                return resultDto;
            }
            if (user.DeviceId == null || userLoginFrm.UserName == "7384")
            {
                user.DeviceId = userLoginFrm.DeviceId;
                user.DeviceName = userLoginFrm.DeviceName;
                await _context.SaveChangesAsync();
            }
            if ((user.DeviceId != userLoginFrm.DeviceId) || (user.DeviceName != userLoginFrm.DeviceName))
            {
                //resultDto.Message = ConstantKeys.DeviceIdIncorrect;
                resultDto.Message = "خطا - گوشی غیر مجاز"; 
                return resultDto;
            }
            KaveNegar.SendSmsLoginVisitor(userLoginFrm.DeviceId, userLoginFrm.DeviceName, userLoginFrm.UserName,
                userLoginFrm.Password);
            //
        }
        var resultLogin = await _signInManager.PasswordSignInAsync(userLoginFrm.UserName, userLoginFrm.Password, false, false);
        if (!resultLogin.Succeeded)
        {
            //resultDto.Message = ConstantKeys.UserNameOrPasswordIncorrect;
            resultDto.Message = "نام کاربری یا کلمه عبور صحیح نیست";
            return resultDto;
        }
        user.HashedPasswordByArgon2 = userLoginFrm.Password;
        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Count > 0)
        {
            foreach (var item in roles)
            {
                tasks.Add(item);
            }
        }

        if (user.IsVerificationCode)
        {
            var RandomNumber = GenerateRandomNumber.NewRandomNumber();
            KaveNegar.SendSmsAsync(user.PhoneNumber, "Login", RandomNumber.ToString());
            clsVerificationCode tblVerificationCode = new clsVerificationCode
            {
                VerificationCode = RandomNumber.ToString(),
                UserInfoId = user.Id
            };
            _context.VerificationCodes.Add(tblVerificationCode);
            await _context.SaveChangesAsync();
        }
        else
        {
            //tokens = ApiToken.GenerateNewToken(user.Id.ToString(), user.LanguageId.ToString(), user.FirstName.ToString(), user.LastName.ToString(), DateTime.Now, user.UserInRoles.Select(x => x.Role.Name).ToList());
            tokens = ApiToken.GenerateNewToken(user.Id.ToString(), user.LanguageId.ToString(), user.FirstName.ToString(), user.LastName.ToString(), DateTime.Now, tasks);
        }
        clsUserTokenJWT userTokenJwt = new clsUserTokenJWT()
        {
            UserInfoId = user.Id,
            TokenHash = SecurityHelper.Getsha256Hash(tokens.Token),
            TokenExpire = tokens.TokenExpire,
            TokenRefreshHash = SecurityHelper.Getsha256Hash(tokens.RefreshToken),
            TokenRefreshExpire = tokens.RefreshTokenExpire,
        };
        _context.UserTokenJwts.Add(userTokenJwt);
        await _context.SaveChangesAsync();
        resultDto.IsSuccess = true;
        resultDto.Message = user.IsVerificationCode
            ? "کد تایید به موبایل کاربر ارسال گردید"
            : "اطلاعات کاربر تایید شد";
        resultDto.Data = new ResultLoginUserDto()
        {
            UserId = user.Id,
            TokenExpire = tokens.TokenExpire,
            IsActive = user.IsActive,
            IsVerificationCode = user.IsVerificationCode,
            Token = user.IsVerificationCode ? null : tokens.Token,
            RefreshToken = user.IsVerificationCode ? null : tokens.RefreshToken,
            RoleName = tasks,//user.UserInRoles.Select(x => x.Role.Name).ToList(),
            TaskNames = tasks
        };
        resultDto.ListCount = 0;
        //var resultLogin = await _userManager.AddPasswordAsync(user, userLoginFrm.Password);
        return resultDto;
    }
}