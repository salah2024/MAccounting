using Accounting.Application.Services.UserSection.User.Commands.RegisterUserAdminMoreInfo;
using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Forms;

public class RegisterUserAdminMoreInfoFrm
{
    //[Display(Name = "نام کاربری")]
    //[Required(ErrorMessage = "نام کاربری نبایستی خالی باشد")]
    //public string UserName { get; set; }
    //[Display(Name = "کلمه عبور")]
    //[Required(ErrorMessage = "کلمه عبور نبایستی خالی باشد")]
    //public string Password { get; set; }
    //[Display(Name = "تکرار کلمه عبور")]
    //[Required(ErrorMessage = "تکرار کلمه عبور نبایستی خالی باشد")]
    //[Compare("Password",ErrorMessage ="کلمه عبور با تکرار آن برابر نیست")]
    //public string ConfirmPassword { get; set; }
    public Guid UserId { get; set; }
    [Display(Name = "ایمیل")]
    [EmailAddress(ErrorMessage = "آدرس ایمیل وارد شده نامعتبر میباشد")]
    public string Email { get; set; }
    //[Display(Name = "نام")]
    //[Required(ErrorMessage = "نام نبایستی خالی باشد")]
    //[MaxLength(30)]
    //public string FirstName { get; set; }
    //[Display(Name = "نام خانوادگی")]
    //[Required(ErrorMessage = "نام خانوادگی نبایستی خالی باشد")]
    //[MaxLength(30)]
    //public string LastName { get; set; }
    [Display(Name = "نام نمایشی")]
    [MaxLength(60)]
    public string DisplayName { get; set; }
    public bool Gender { get; set; }
    public string BirthDate { get; set; }
    //[Display(Name = "شماره موبایل")]
    //[MaxLength(11)]
    //[Required(ErrorMessage = "شماره موبایل نبایستی خالی باشد")]
    //[RegularExpression("[0]{1}[9]{1}[0-9]{9}", ErrorMessage = "شماره موبایل وارد شده معتبر نمی باشد!!!")]
    //public string Mobile { get; set; }
    //[MaxLength(10)]
    //[Display(Name = "کد ملی")]
    //[Required(ErrorMessage = "کد ملی نبایستی خالی باشد")]
    //[RegularExpression("[0-9]{10}", ErrorMessage = "NationalCode must be numeric and 10 digit")]
    //public string NationalCode { get; set; }
    [RegularExpression("^0$|^[1-9][0-9]?$|^100$", ErrorMessage="Percent Off range shoud be 0 to 100")]
    public int PercentOff { get; set; }
    //public Guid UserGroupId { get; set; }
    public Guid LanguageId { get; set; }
    //public List<RequestRolesRegisterUserWithRolesDto> lstRoles { get; set; }
    //public List<RequestCustomerPlaceInfoRegisterWithRolesDto> lstCustomerPlaceInfo { get; set; }
    //public List<RequestUserInfoGuildsRegisterWithRolesDto> lstUserInfoGuilds { get; set; }
    public List<RequestCreditLimitForCustomerRegisterWithRolesDto> lstCreditLimitForCustomer { get; set; }
}