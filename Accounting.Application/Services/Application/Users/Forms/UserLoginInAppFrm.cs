using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.Application.Users.Forms;

public class UserLoginInAppFrm
{
    [Display(Name = "نام کاربری")]
    [Required(ErrorMessage = "نام کاربری را وارد نمایید")]
    public string UserName { get; set; }

    [Display(Name = "کلمه عبور")]
    [Required(ErrorMessage = "کلمه عبور را وارد نمایید")]
    public string Password { get; set; }

    public string? DeviceId { get; set; }
}