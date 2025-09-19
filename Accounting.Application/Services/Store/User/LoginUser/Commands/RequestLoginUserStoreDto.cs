using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.Store.User.LoginUser.Commands;

public class RequestLoginUserStoreDto
{
    [Display(Name = "نام کاربری")]
    [Required(ErrorMessage = "نام کاربری را وارد نمایید")]
    public string UserName { get; set; }

    [Display(Name = "کلمه عبور")]
    [Required(ErrorMessage = "کلمه عبور را وارد نمایید")]
    public string Password { get; set; }
}