using Accounting.Application.Services.UserSection.User.Commands.UpdateUserByAdmin;
using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Forms;

public class UserUpdateUserByAdminFrm
{
    public Guid UserId { get; set; }
    [Display(Name = "ایمیل")]
    [EmailAddress(ErrorMessage = "آدرس ایمیل وارد شده نامعتبر میباشد")]
    public string Email { get; set; }
    [Display(Name = "نام")]
    [Required(ErrorMessage = "نام نبایستی خالی باشد")]
    [MaxLength(30)]
    public string FirstName { get; set; }
    [Display(Name = "نام خانوادگی")]
    [Required(ErrorMessage = "نام خانوادگی نبایستی خالی باشد")]
    [MaxLength(30)]
    public string LastName { get; set; }
    [Display(Name = "نام نمایشی")]
    [MaxLength(60)]
    public string DisplayName { get; set; }
    public bool Gender { get; set; }
    public DateTime BirthDate { get; set; }
    [Display(Name = "شماره موبایل")]
    [MaxLength(11)]
    [Required(ErrorMessage = "شماره موبایل نبایستی خالی باشد")]
    [RegularExpression("[0]{1}[9]{1}[0-9]{9}", ErrorMessage = "شماره تلفن وارد شده معتبر نمی باشد!!!")]
    public string Mobile { get; set; }
    [MaxLength(10)]
    [Display(Name = "کد ملی")]
    [Required(ErrorMessage = "کد ملی نبایستی خالی باشد")]
    [RegularExpression("[0-9]{10}", ErrorMessage = "NationalCode must be numeric and 10 digit")]
    public string NationalCode { get; set; }
    public int PercentOff { get; set; }
    public Guid UserGroupId { get; set; }
    public Guid LanguageId { get; set; }
    //public List<RequestRolesUpdateUserByAdminDto> lstRoles { get; set; }
    //public List<RequestUserInfoGuildsUpdateUserByAdminDto> lstUserInfoGuilds { get; set; }
    public List<RequestCreditLimitForCustomerUpdateUserByAdminDto> lstCreditLimitForCustomer { get; set; }
}