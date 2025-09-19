using Accounting.Application.Services.IraqSection.UserSection.Customer.Commands.InsertCustomerPlaceInfo;
using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.IraqSection.UserSection.Customer.Forms;

public class NewCustomerPlaceInfoIraqFrm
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
    public string DistrictNumber { get; set; }
    [Required]
    public Guid RouteId { get; set; }
    public string Address { get; set; }
    public decimal Metrazh { get; set; }
    public bool HasLicense { get; set; } = true;
    public bool WholeSaler { get; set; } = false;
    public Guid OwnershipTypeId { get; set; }
    //public Guid GuildId { get; set; }
    public Guid CustomerPlaceInfoClassId { get; set; }
    public RequestCompanyInfoInPlaceIraq CompanyInfo { get; set; }

}