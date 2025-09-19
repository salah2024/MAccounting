using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Commands.RegisterUserAdminMoreInfo;

public class RequestCustomerPlaceInfoRegisterWithRolesDto
{
    public string Name { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    [MaxLength(10)]
    [Display(Name = "Phone Number")]
    [RegularExpression("([0-9]+)", ErrorMessage = "Please enter valid Number")]
    public string Phone { get; set; }
    [MaxLength(10)]
    [Display(Name = "Postal Code")]
    [Required(ErrorMessage = "The postal code should not be empty")]
    [RegularExpression("([0-9]+)", ErrorMessage = "Please enter valid Number")]
    public string PostalCode { get; set; }
    public Guid RouteId { get; set; }
    public string Address { get; set; }
    public string RegisterCode { get; set; }
    public string NationalCode { get; set; }
    public string EconomicCode { get; set; }
}