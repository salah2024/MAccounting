using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Forms.RegisterUserByAdminMobile;

public class RegisterUserByAdminMobileFrm
{
    public Guid UserId { get; set; }
    [Display(Name = "Mobile")]
    [MaxLength(11)]
    [Required(ErrorMessage = "Mobile number must not be empty")]
    [RegularExpression("[0]{1}[9]{1}[0-9]{9}", ErrorMessage = "The mobile number entered is not valid")]
    public string Mobile { get; set; }
}