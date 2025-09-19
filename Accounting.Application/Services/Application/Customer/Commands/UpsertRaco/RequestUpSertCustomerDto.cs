using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.Application.Customer.Commands.UpsertRaco;

public class RequestUpsertCustomerRacoDto
{
    public Guid CustomerId { get; set; }
    public Guid CityId { get; set; }
    public Guid LanguageId { get; set; }

    [Display(Name = "FirstName")]
    [Required(ErrorMessage = "The firstname cannot be empty")]
    public string FirstName { get; set; }
    [Display(Name = "LastName")]
    public string LastName { get; set; }
    public bool Gender { get; set; }
    [Display(Name = "MobileNumber")]
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public DateTime? BirthDate { get; set; }
    public Guid? CreatorId { get; set; }
    [MaxLength(10)]
    [Display(Name = "NationalCode")]
    public string? NationalCode { get; set; }
}