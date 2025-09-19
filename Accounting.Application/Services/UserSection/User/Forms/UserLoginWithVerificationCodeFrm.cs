using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Forms;

public class UserLoginWithVerificationCodeFrm
{
    [Display(Name = "نام کاربری")]
    [Required(ErrorMessage = "نام کاربری نبایستی خالی باشد")]
    public string UserName { get; set; }
    [Display(Name = "کلمه عبور")]
    [Required(ErrorMessage = "کلمه عبور نبایستی خالی باشد")]
    public string Password { get; set; }

    [Display(Name = "کد تایید")]
    [Required(ErrorMessage = "کد تایید نبایستی خالی باشد")]
    public string VerificationCode { get; set; }
}