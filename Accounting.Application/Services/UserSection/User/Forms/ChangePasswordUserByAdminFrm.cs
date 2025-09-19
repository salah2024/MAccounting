using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Forms;

public class ChangePasswordUserByAdminFrm
{
    
    [Required]
    public Guid UserId { get; set; }

    [Display(Name = "کلمه عبور جدید")]
    [Required(ErrorMessage = "کلمه عبور جدید نبایستی خالی باشد")]
    public string Password { get; set; }
    [Display(Name = "تکرار کلمه عبور جدید")]
    [Required(ErrorMessage = "تکرار کلمه عبور جدید نبایستی خالی باشد")]
    //[Compare("Password", ErrorMessage = "کلمه عبور جدید با تکرار آن برابر نیست")]
    public string ConfirmPassword { get; set; }
}