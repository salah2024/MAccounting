using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.Customer.Commands.InsertCustomerWithGuildsWithPlaceInfoWithMediaForSiteApp;



public class RequestPlaceinfoListForInsertCustomerWithGuildsWithPlaceinfoWithMediaForSiteAppDto
{
    [Required]
    public Guid UserId { get; set; }
    [Required]
    public string Name { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    [RegularExpression("^[0-9]*$", ErrorMessage = "The mobile number is not valid")]
    public string Phone { get; set; }
    [Required]
    public string PostalCode { get; set; }
    [Required]
    public Guid RouteId { get; set; }
    public string Address { get; set; }
    public RequestCompanyInfoInPlaceinfoListForInsertCustomerWithGuildsWithPlaceinfoWithMediaForSiteAppDto CompanyInfoInPlaceinfoList { get; set; }
}