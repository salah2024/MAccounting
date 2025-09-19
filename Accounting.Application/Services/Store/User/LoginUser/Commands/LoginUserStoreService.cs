using Accounting.Application.Interface.Store.User.LoginUser.Commands;
using Accounting.Common.Dto;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto.Settings;
using Accounting.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Accounting.Application.Services.Store.User.LoginUser.Commands;

public class LoginUserStoreService : ILoginUserStoreService
{

    private readonly IApplicationSignInManager _signInManager;
    private readonly IOptionsSnapshot<SiteSettings> _siteOptions;
    private readonly IApplicationUserManager _userManager;
    private readonly IDataBaseContext _context;
    public LoginUserStoreService(
        IApplicationSignInManager signInManager,
        IApplicationUserManager userManager,
        IOptionsSnapshot<SiteSettings> siteOptions,
        IDataBaseContext context)
    {
        _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
        _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        _siteOptions = siteOptions ?? throw new ArgumentNullException(nameof(siteOptions));
        _context = context;
    }
    /*public async Task<ResultDto<ResultLoginUserStoreDto>> LoginUserStore(RequestLoginUserStoreDto model)
    {
        var resultDto = new ResultDto<ResultLoginUserStoreDto>();
        var user = await _userManager.FindByNameAsync(model.UserName);
        if (user == null)
        {
            resultDto.Message = "نام کاربری و یا کلمه‌ی عبور وارد شده معتبر نیستند.";
            resultDto.Data = new ResultLoginUserStoreDto()
            {
                ResponseCode = "1" 
            };
           
            return resultDto;
        }
        if (!user.IsActive)
        {
            resultDto.IsSuccess = true;
            resultDto.Data = new ResultLoginUserStoreDto()
            {
                ResponseCode = "2" //اکانت شما غیرفعال شده‌است
            };
            return resultDto;
        }

        //await _userManager.AddPasswordAsync(user, "123@456#Pass");
        //await _context.SaveChangesAsync();
        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password, true, false);
        if (result.Succeeded)
        {
            var isHasCustomerPlace = _context.CustomerPlaceInfo.Any(cpi => cpi.UserInfoId == user.Id);
            
            /*if (!isHasCustomerPlace)
            {
                resultDto.IsSuccess = true;
                resultDto.Message = "فروشگاه شما در سیستم ثبت نشده است";
                resultDto.Data = new ResultLoginUserStoreDto()
                {
                    ResponseCode = "3"
                };
                return resultDto;
            }#1#

            resultDto.IsSuccess = true;
            resultDto.Message = "اطلاعات کاربر تایید شد";
            resultDto.Data = new ResultLoginUserStoreDto()
            {
                IsActive = true,
                IsVerificationCode = false,
                Token = null,
                //RoleName = _context.UserInRoles.Where(u => u.UserId == user.Id).Select(x => x.Role.Name).ToList(),
                //RoleName = user.UserInRoles.Select(x=>x.Role.Name).ToList(),
                /*
                Guilds = _context.Users
                    .Where(c=>c.Id == user.Id)
                    .Include(c=>c.CustomerPlaceInfos)
                    .ThenInclude(c=>c.CustomerPlaceInfoGuilds)
                    .SelectMany(x=>x.CustomerPlaceInfos)
                    .SelectMany(c=>c.CustomerPlaceInfoGuilds)
                    .ToDictionary(item=>item.Guild.ID, item=>item.Guild.Name)
                    #1#
                
            };
            
            return resultDto;
           
            
        }

        if (!result.Succeeded)
        {
            resultDto.Message = "نام کاربری و یا کلمه‌ی عبور وارد شده معتبر نیستند.";
            resultDto.Data = new ResultLoginUserStoreDto()
            {
                ResponseCode = "1"
            };
           
            return resultDto;
        }

        resultDto.Message = "خطایی رخ داده است";
        resultDto.Data = new ResultLoginUserStoreDto()
        {
            ResponseCode = "4" //خطایی رخ داده است
        };
        resultDto.ListCount = 0;
        return resultDto;


    }*/

    public async Task<clsUserInfo> LoginUserStore(RequestLoginUserStoreDto model)
    {
        var user = await _userManager.FindByNameAsync(model.UserName);
        return user;
    }
}