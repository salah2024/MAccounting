using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.IraqSection.UserSection.LoginUser;

public class UserLoginIraqFrm
{
    [Display(Name = "نام کاربری")]
    [Required(ErrorMessage = "نام کاربری را وارد نمایید")]
    public string UserName { get; set; }

    [Display(Name = "کلمه عبور")]
    [Required(ErrorMessage = "کلمه عبور را وارد نمایید")]
    public string Password { get; set; }

    public string? DeviceId { get; set; } 
    public string? DeviceName { get; set; }

    /// <summary>
    /// آیا درخواست از سمت اپلیکیشن آمده است ؟
    /// </summary>
    public bool FromApplication { get; set; } 
}