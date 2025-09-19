using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Accounting.Application.Interface.OtherSection.FacadPattern.Users;
using Accounting.Application.Interface.IdentitySection;
using Accounting.Application.Interface.OtherSection.FacadPattern.Store.User;
using Accounting.Application.Services.Store.User.LoginUser.Commands;
using Accounting.Application.Services.Store.User.RegisterUser.Commands;
using Accounting.Common.IdentityToolkit;
using System.Text.Json;

namespace EndPoint.Store.Controllers;

public class LoginController : Controller
{
    private readonly IStoreUserFacad _storeUserFacad;
    private readonly IUserFacad _userFacad;
    private readonly IApplicationUserManager _userManager;
    private readonly IApplicationSignInManager _signInManager;
    
    
    public LoginController(IUserFacad userFacad, IApplicationUserManager userManager, IApplicationSignInManager signInManager, IStoreUserFacad storeUserFacad)
    {
        _userFacad = userFacad;
        _userManager = userManager;
        _signInManager = signInManager;
        _storeUserFacad = storeUserFacad;
    }
   
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    /*public async Task<int> Index([FromBody] RequestLoginUserStoreDto request)
    {
        if (!ModelState.IsValid)
        {
            return 3;
        }
        var user = await _storeUserFacad.LoginUserStoreService.LoginUserStore(request);

        if (user.IsSuccess)
        {
            if (user.Data.ResponseCode == "1")
            {
                ModelState.AddModelError("UserName", "نام کاربری و یا کلمه‌ی عبور وارد شده معتبر نیستند.");
                return 1;
            }
            if (user.Data.ResponseCode == "2")
            {
                ModelState.AddModelError("UserName", "عدم فعال بودن حساب کاربری");
                return 4;
            }
            if (user.Data.ResponseCode == "3")
            {
                ModelState.AddModelError("UserName", "عدم ثبت فروشگاه مشتری.");
                return 3;
            }


            var superVisor = user.Data.RoleName.Contains("SuperVisor");
            var visitor = user.Data.RoleName.Contains("Visitor");
            var customer = user.Data.RoleName.Contains("Customer");
            List<Claim> clm = new List<Claim>();
            clm.Add(new Claim("Customer", "truefrd"));
            clm.Add(new Claim(ClaimTypes.Name, user.Data.UserId.ToString()));
            var serializedGuilds = JsonSerializer.Serialize(user.Data.Guilds);
            clm.Add(new Claim("Guilds", serializedGuilds));
            if (superVisor)
            {
                clm.Add(new Claim("superVisor", "true"));
                clm.Add(new Claim("visitor", "true"));
            }
            if (visitor)
            {
                clm.Add(new Claim("visitor", "true"));
            }
            var identity = new ClaimsIdentity(clm, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var properties = new AuthenticationProperties()
            {
                IsPersistent = true
            };
            _signInManager.SignInAsync(,false);
            var x = identity.GetUserClaimValue(ClaimTypes.NameIdentifier);
            return 0;

        }
        if (user.Data.ResponseCode == "1")
        {
            ModelState.AddModelError("UserName", "نام کاربری و یا کلمه‌ی عبور وارد شده معتبر نیستند.");
            return 1;
        }
        if (user.Data.ResponseCode == "4")
        {
            ModelState.AddModelError("UserName", "خطایی رخ داده است");
            return 2;
        }

        return 5;



    }*/

    public async Task<int> Index([FromBody] RequestLoginUserStoreDto request)
    {
        var user = await _storeUserFacad.LoginUserStoreService.LoginUserStore(request);
        if (user == null)
        {
            return 1;
        }
        if (!user.IsActive)
        {
            return 2;
        }
        var result = await _signInManager.PasswordSignInAsync(
            user,
            request.Password, true, false);
        if (result.Succeeded)
        {
            await _signInManager.SignInAsync(user, false);
            return 0;
        }
        return 1;
    }

    [Route("Logout")]
    public IActionResult Logout()
    {
        HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/");
    }
    [HttpGet]
    public IActionResult CheckLogin()
    {
        bool IsUserLogined = true;// User.Identity.IsAuthenticated;
        return new JsonResult(IsUserLogined);
    }
    
    [Route("LogOff")]
    public async Task<IActionResult> LogOff()
    {
        var user = User.Identity is { IsAuthenticated: true }
            ? await _userManager.FindByNameAsync(User.Identity.Name)
            : null;
        await _signInManager.SignOutAsync();
        if (user != null)
        {
            await _userManager.UpdateSecurityStampAsync(user);
        }

        return RedirectToAction(nameof(LoginController.Index), "Login");
    }
    [Route(nameof(Register))]
    [HttpGet]
    public async Task<IActionResult> Register()
    {
        
        return View();
    }
    [Route(nameof(Register))]
    [HttpPost]
    public async Task<IActionResult> Register([FromBody] RequestRegisterUserDto model)
    {
        try
        {
            var result = await _storeUserFacad.RegisterUserServices.RegisterUserAsync(model);
            if (result.Succeeded)
            {
                return new JsonResult(true);
            }
            else
            {
                return new JsonResult(result.Result.Errors);
            }    
        }
        catch (Exception e)
        {
            return new JsonResult(e.Message);
        }
    }
    [Route(nameof(ConfirmRegisterCode))]
    [HttpPost]
    public async Task<IActionResult> ConfirmRegisterCode([FromBody] ResultConfirmCodeForRegisterUserDto model)
    {

        var result = await _storeUserFacad.RegisterUserServices.ConfirmCodeRegisterUserAsync(model);
        if (result.Succeeded)
        {
            return new JsonResult(true);
        }
        else
        {
            return new JsonResult(result.result.Errors);
        }

    }

    
}