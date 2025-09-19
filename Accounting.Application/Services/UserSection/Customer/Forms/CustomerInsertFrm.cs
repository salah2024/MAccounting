using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.Customer.Forms;

public class CustomerInsertFrm
{
    public Guid NationalityId { get; set; }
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
    public string? Email { get; set; }
    public DateTime? BirthDate { get; set; }
    public Guid? CreatorId { get; set; }

    [MaxLength(10)]
    [Display(Name = "NationalCode")]
    public string? NationalCode { get; set; }
}