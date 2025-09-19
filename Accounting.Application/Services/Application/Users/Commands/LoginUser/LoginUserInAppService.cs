using Accounting.Application.Interface.Application.Users.Commands.LoginUser;
using Accounting.Application.Interface.DateTimeSection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Services.Application.Users.Forms;
using Accounting.Common.Dto;
using Accounting.Common.Generate.RandomNumber;
using Accounting.Common.Generate.Token;
using Accounting.Common.Helpers;
using Accounting.Common.Securities;
using Accounting.Common.Senders.Sms;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.UserManager;
using Accounting.Domain.Entities.VerificationCodeManagment;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Application.Users.Commands.LoginUser;

public class LoginUserInAppService: ILoginUserInAppService
{
    private readonly IDataBaseContext _context;
    public bool resultRegisterDeviceId = false;
    public bool checkDeviceId = false;
    public readonly DateTime _now;

    public LoginUserInAppService(IDataBaseContext context, IDateTimeService dateTimeService)
    {
            _context = context;
            _now = dateTimeService.GetDateTimeNow();
        }
    private bool SetDeviceId(clsUserInfo userInfo, string deviceId)
    {
            try
            {
                userInfo.DeviceId = deviceId;
                var result = _context.SaveChanges();
                resultRegisterDeviceId = (result == 1);
            }
            catch (Exception)
            {
                resultRegisterDeviceId = false;
            }
            return resultRegisterDeviceId;

        }
    public ResultDto<ResultLoginUserInAppDto> CheckUserLoginInApp(UserLoginInAppFrm userLoginFrm)
    {
            var result = new ResultDto<ResultLoginUserInAppDto>();
            
            try
            {
                List<string> tasks = new List<string>();
                var Displayname = string.Empty;
                var tokens = new ResultGenerateTokenDto();
                if (userLoginFrm.UserName != null && userLoginFrm.Password != null && userLoginFrm.DeviceId != null)
                {
                    var checkUser = _context.Users.Include(u => u.UserIdentity).Include(u =>
                            u.UserInRoles)
                        .ThenInclude(x => x.Role)
                        .ThenInclude(r => r.RoleClaimJwts)
                        .FirstOrDefault(x =>
                            x.UserIdentity.UserName == userLoginFrm.UserName &&
                            x.UserIdentity.Password == HashEncode.HashPassword(userLoginFrm.Password));
                    if (checkUser != null)
                    {
                       // در این قسمت بررسی میکنیم که دیواس آی دی در سمت سرور ثبت شده است یا نه ؟
                       // اگر دیواس اس دی در دیتا بیس خالی باشد آن را ثبت میکنیم 
     if (checkUser.DeviceId == null)
                        {
                            // توسط این متد دیوایس آی دی ثبت می شود
                            // اگر ثبت ناموفق باشد خطا را به کاربر بر میگردانیم و روند کار متوقف می شود
                            // اگر ثبت موفق باشد به روند لاگین ادامه پیدا میکند
                            resultRegisterDeviceId = SetDeviceId(checkUser, userLoginFrm.DeviceId);
                            if (!resultRegisterDeviceId)
                            {
                                result.Data = new ResultLoginUserInAppDto();
                                result.Message = "خطای در ثبت دستگاه شما رخ داده است مجددا تلاش نمایید";
                                return result;
                            }
                        }
                        // در این قسمت بررسی میشود که دیواس ای دی در دیتا بیس ثبت شده باشد 
     // اگر دیواس ای دی ثبت شده با دیواس ای دی ارسال شده کاربر مغایرت داشته باشد 
     //پیغام خطا بر میگردانیم
                        // و اگر صحیح باشد ادامه فرایند لاگین انجام میپذیرد
                        if (checkUser.DeviceId != null)
                        {
                            checkDeviceId = (checkUser.DeviceId == userLoginFrm.DeviceId);
                            if (!checkDeviceId)
                            {
                                result.Data = new ResultLoginUserInAppDto();
                                result.Message = "دستگاه موبایل شما قبلا برای کاربر دیگری با شماره موبایل دیگری ثبت شده است";
                                return result;
                            }
                        }
                        if (checkUser.UserInRoles.Count > 0)
                        {
                            foreach (var item in checkUser.UserInRoles)
                            {
                                foreach (var item1 in item.Role.RoleClaimJwts)
                                {
                                    tasks.Add(item1.ClaimValue);
                                }
                            }
                        }
                        if (checkUser.IsVerificationCode)
                        {
                            var RandomNumber = GenerateRandomNumber.NewRandomNumber();
                            KaveNegar.SendSmsAsync(checkUser.PhoneNumber, "Login", RandomNumber.ToString());
                            clsVerificationCode tblVerificationCode = new clsVerificationCode
                            {
                                VerificationCode = RandomNumber.ToString(),
                                UserInfoId = checkUser.Id
                            };
                            _context.VerificationCodes.Add(tblVerificationCode);
                            _context.SaveChanges();
                        }
                        else
                        {
                            var x = _now;
                            tokens = ApiToken.GenerateNewToken(checkUser.Id.ToString(), checkUser.LanguageId.ToString(), checkUser.FirstName.ToString(), checkUser.LastName.ToString(), DateTime.Now, checkUser.UserInRoles.Select(x => x.Role.Name).ToList());
                        }
                        clsUserTokenJWT userTokenJwt = new clsUserTokenJWT()
                        {
                            UserInfoId = checkUser.Id,
                            TokenHash = SecurityHelper.Getsha256Hash(tokens.Token),
                            TokenExpire = tokens.TokenExpire,
                            TokenRefreshHash = SecurityHelper.Getsha256Hash(tokens.RefreshToken),
                            TokenRefreshExpire = tokens.RefreshTokenExpire,
                        };
                        _context.UserTokenJwts.Add(userTokenJwt);
                        _context.SaveChanges();
                        result.IsSuccess = true;
                        result.Message = checkUser.IsVerificationCode
                            ? "کد تایید به موبایل کاربر ارسال گردید"
                            : "اطلاعات کاربر تایید شد";
                        result.Data = new ResultLoginUserInAppDto()
                        {
                            UserId = checkUser.Id,
                            TokenExpire = tokens.TokenExpire,
                            IsActive = checkUser.IsActive,
                            IsVerificationCode = checkUser.IsVerificationCode,
                            Token = checkUser.IsVerificationCode ? null : tokens.Token,
                            RefreshToken = checkUser.IsVerificationCode ? null : tokens.RefreshToken,
                            RoleName = checkUser.UserInRoles.Select(x => x.Role.Name).ToList(),
                            TaskNames = tasks
                        };
                        result.ListCount = 0;
                    }
                    else
                    {
                        result.Data = new ResultLoginUserInAppDto();
                        result.Message = "نام کاربری یا کلمه عبور صحیح نیست";
                    }
                }
                else
                {
                    result.Data = new ResultLoginUserInAppDto();
                    result.Message = "مقادیر ارسالی نامعتبر میباشد";
                }
            }
            catch (Exception)
            {
                result.Data = new ResultLoginUserInAppDto();
                result.Message = "خطای ناشناخته ، مجددا تلاش کنید";
            }
            return result;
        }

        
}