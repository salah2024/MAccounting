using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Forms;

public class UserUpdateFrm
{
    public Guid UserId { get; set; }
    public Guid LanguageId { get; set; }
    [Display(Name = "FirstName")]
    [Required(ErrorMessage = "The firstname cannot be empty")]
    public string FirstName { get; set; }
    [Display(Name = "LastName")]
    public string LastName { get; set; }
    public bool Gender { get; set; }
    [Display(Name = "MobileNumber")]
    //[MaxLength(11)]
    //[Required(ErrorMessage = "The mobile number cannot be empty")]
    //[RegularExpression("[0]{1}[9]{1}[0-9]{9}", ErrorMessage = "The mobile number is not valid")]
    //[RegularExpression("^[0-9]*$", ErrorMessage = "The mobile number is not valid")]
    public string? Mobile { get; set; }
    public List<OtherCallNumbersForUpdateUserDto>? lstOtherCallNumbers { get; set; }
    public List<SocialNumbersForUpdateUserDto>? lstSocialNumbers { get; set; }
    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "The Email Address is not valid")]
    public string? Email { get; set; }
    [Display(Name = "DisplayName")]
    [MaxLength(60)]
    public string? DisplayName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Address { get; set; }
}

public class SocialNumbersForUpdateUserDto
{
    public Guid TypeId { get; set; }
    [RegularExpression("^[0-9]*$", ErrorMessage = "The mobile number is not valid")]
    public string Number { get; set; }
}

public class OtherCallNumbersForUpdateUserDto
{
    public string Name { get; set; }
    [RegularExpression("^[0-9]*$", ErrorMessage = "The mobile number is not valid")]
    public string Number { get; set; }
}