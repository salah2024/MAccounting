using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.Store.User.RegisterUser.Commands;
using Accounting.Common.Dto;
using Accounting.Common.Senders.Sms;
using Accounting.Domain.Entities.Identity;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Services.Store.User.RegisterUser.Commands;

public class RegisterUserServices : IRegisterUserServices
{
    private readonly IMapper _mapper;
    private readonly IApplicationUserManager _userManager;
    private readonly IDataBaseContext _context;
    public event EventHandler UserRegistred;
    public RegisterUserServices(IApplicationUserManager userManager, IMapper mapper, IDataBaseContext context)
    {
        _userManager = userManager;
        _mapper = mapper;
        _context = context;
    }

    protected virtual void OnUserRegistred(EventArgs args)
    {
        UserRegistred?.Invoke(this, args);
    }
    public async Task<(ResultDto Result, bool Succeeded)> RegisterUserAsync(RequestRegisterUserDto request)
    {
        var result = new ResultDto();
        var getUserInfo = await _userManager.FindByNameAsync(request.PhoneNumber);
        if (getUserInfo == null)
        {
            var userAdd = _mapper.Map<clsUserInfo>(request);
            userAdd.Id = Guid.NewGuid();
            userAdd.LanguageId   = GetLanguageId();
            userAdd.NationalityId = GetNationalityId();
            userAdd.Email         = $"{Guid.NewGuid()}@kardanico{Guid.NewGuid()}.com";
            userAdd.UserName      = request.PhoneNumber;
            var resultCreateUser  = await _userManager.CreateAsync(userAdd);
            if (!resultCreateUser.Succeeded)
            {
                result.AddError("خطایی در ثبت اطلاعات رخ داد مجددا تلاش نمایید");
                return (result, false);
            }
            var token = await _userManager.GenerateUserTokenAsync(userAdd, "Phone", request.PhoneNumber);
            var resultSendSms = await KaveNegar.SendSmsAsync(request.PhoneNumber, "Register", token);
            if (resultSendSms.Status!=5)
            {
                result.AddError("در ارسال پیام کد تایید خطایی رخ داد مجدداد تلاش نمایید");
                return (result, false);
            }
            var resultAddUserToken = await AddUserTokenAsync(Convert.ToString(resultSendSms.Messageid), userAdd.Id, "KaveNegar", token, Domain.Entities.Identity.clsUserToken.purpose.Register, _context);
            if (resultAddUserToken == 0)
            {
                result.AddError("خطای در ذخیره اطلاعات رخ داده است مجدداد تلاش نمایید");
                return (result, false);
            }

            result.IsSuccess = true;
            return (result, true);
        }
        if (getUserInfo != null && getUserInfo.PhoneNumberConfirmed)
        {
            result.AddError($"شماره {request.PhoneNumber} قبلا در سیستم ثبت و فعال شده است ");
            return (result, false);
        }
        
        if (getUserInfo != null )
        {
            if (getUserInfo.PhoneNumberConfirmed == false)
            {
                var getInfoSendSmsFromUserToken = await
                    _context.MyUserTokens.Select(x => new ResultInsertUserTokenDto()
                    {
                        UserId = x.UserId,
                        InsertDate = x.InsertDateTime,
                        SendPurpose = x.SendPurpose,
                        TokenNumber = x.TokenNumber
                    }).OrderByDescending(x=>x.InsertDate).FirstOrDefaultAsync(f => f.UserId == getUserInfo.Id);
                
                var dd = GetdateAsync(getInfoSendSmsFromUserToken.InsertDate);
                
                if (dd > 5)
                {
                    var token = await _userManager.GenerateUserTokenAsync(getUserInfo, "Phone", request.PhoneNumber);
                    
                    var resultSendSms = KaveNegar.SendSmsAsync(request.PhoneNumber, "Register", token);
                    
                    if (resultSendSms.IsFaulted)
                    {
                        result.AddError("در ارسال  کد تایید خطایی رخ داد مجدداد تلاش نمایید");
                        return (result, false);
                    }
                    await AddUserTokenAsync(Convert.ToString(resultSendSms.Id), getUserInfo.Id, "KaveNegar", token, Domain.Entities.Identity.clsUserToken.purpose.Register, _context);
                    
                    return (result, true);
                }
                else
                {
                    result.AddError("امکان رسال کد تایید هر 6 دقیقه یک بار امکان پذیر می باشد");
                    
                    result.AddError($"زمان ارسال مجدد کد در تاریخ و ساعت : {getInfoSendSmsFromUserToken.InsertDate.AddMinutes(6)} ");
                    
                    return (result, false);
                }
            }

            result.AddError("خطایی ناشناخه در سیستم رخ داده است ، دقایقی بعد مجددا تلاش نمایید");
            
            return (result, false);
        }

        result.AddError("خطایی ناشناخه در سیستم رخ داده است ، دقایقی بعد مجددا تلاش نمایید");
        
        return (result, false);


    }

    public async Task<(ResultDto result, bool Succeeded)> ConfirmCodeRegisterUserAsync(
        ResultConfirmCodeForRegisterUserDto request)
    
    {
        var result = new ResultDto();
        var getUserInfo = await _userManager.FindByNameAsync(request.PhoneNumber);

        if (getUserInfo == null)
        {
            result.AddError("شماره وارد شده معتبر نیست");
            return (result, false);
        }

        if (getUserInfo != null)
        {
            var isCodeValid = await _userManager.VerifyUserTokenAsync(getUserInfo, "Phone", request.PhoneNumber, request.ConfirmCode);
            if (!isCodeValid)
            {
                result.AddError("کد تایید وارد شده معتبر نیست");
                return (result, false);
            }
            if (isCodeValid)
            {
                getUserInfo.PhoneNumberConfirmed = true;
                getUserInfo.IsActive = true;
                var updateInfoUser = await _userManager.UpdateAsync(getUserInfo);
                if (!updateInfoUser.Succeeded)
                {
                    result.AddError("در تایید کد خطایی رخ اده است");
                    return (result, false);
                }
                if (updateInfoUser.Succeeded)
                {
                    var pass = getUserInfo.PhoneNumber.Substring(1, getUserInfo.PhoneNumber.Length - 2);
                    var addPasswordToUser =
                        await _userManager.AddPasswordAsync(getUserInfo, pass);
                   
                    if (!addPasswordToUser.Succeeded)
                    {
                        result.AddError("در تخصیص کلمه عبور رخ اده است");
                        return (result, false);
                    }

                    if (addPasswordToUser.Succeeded)
                    {
                        var sendSms = KaveNegar.SendSms2Token(request.PhoneNumber, "VerifyRegister", getUserInfo.PhoneNumber, pass, getUserInfo.PhoneNumber);
                        if (sendSms.IsFaulted)
                        {
                            result.AddError("در ارسال اطلاعات ورود خطایی رخ داده سا");
                            return (result, false);
                        }

                        await _context.SaveChangesAsync();
                        return (result, true);
                    }
                   
                }
                result.AddError("خطایی ناشناخه در سیستم رخ داده است ، دقایقی بعد مجددا تلاش نمایید");

                return (result, false);


            }
            result.AddError("خطایی ناشناخه در سیستم رخ داده است ، دقایقی بعد مجددا تلاش نمایید");

            return (result, false);

        }
        result.AddError("خطایی ناشناخه در سیستم رخ داده است ، دقایقی بعد مجددا تلاش نمایید");

        return (result, false);

    }

    public async Task<int> AddUserTokenAsync(string smsId, Guid userId, string smsProvider, string tokenNumber, clsUserToken.purpose purpose, IDataBaseContext context)
    {
        clsUserToken clsUserToken = new clsUserToken()
        {
            SMSId = Convert.ToString(smsId),
            UserId = userId,
            SMSProvider = smsProvider,
            TokenNumber = tokenNumber,
            SendPurpose = purpose
        };
        await context.MyUserTokens.AddAsync(clsUserToken);
        return await context.SaveChangesAsync();

    }


    public int GetdateAsync(DateTime insertTokenDateTime)
    {
        return  (DateTime.Now.Minute - insertTokenDateTime.Minute);
    }


    private Guid GetNationalityId()
    {
        return _context.ProvinceCities
            .FirstOrDefault(pc => pc.ParentId == null && pc.Name.ToLower() == "iran").ID;
    }
    private Guid GetLanguageId()
    {
        return _context.BaseInfoTypes
            .Where(b => b.Name == "Language")
            .Include(b => b.BaseInfos)
            .SelectMany(b => b.BaseInfos)
            .Where(bi => bi.Name == "fa-IR")
            .Select(bi => bi.ID)
            .FirstOrDefault(); // یا SingleOrDefault() بر اساس نیاز
    }




}
