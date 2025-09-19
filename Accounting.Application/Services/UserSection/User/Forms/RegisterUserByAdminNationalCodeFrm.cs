using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Forms.RegisterUserByAdminNationalCode;

public class RegisterUserByAdminNationalCodeFrm
{
    [Display(Name = "NationalCode")]
    [Required(ErrorMessage = "NationalCode must not be empty")]
    [RegularExpression("[0-9]{10}", ErrorMessage = "the NationalCode must be numeric and 10 digit")]
    public string NationalCode { get; set; }
    [Display(Name = "Name")]
    [Required(ErrorMessage = "Name must not be empty")]
    [MaxLength(30)]
    public string FirstName { get; set; }
    [Display(Name = "LastName")]
    [Required(ErrorMessage = "LastName must not be empty")]
    [MaxLength(30)]
    public string LastName { get; set; }

}