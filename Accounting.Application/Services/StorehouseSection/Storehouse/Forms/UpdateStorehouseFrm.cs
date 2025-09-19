using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.StorehouseSection.Storehouse.Forms;

public class UpdateStorehouseFrm
{
    public Guid StorehouseId { get; set; }
    public string Name { get; set; }
    [Required]
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    public string Code { get; set; }
    public string Description { get; set; }
    public Guid RouteId { get; set; }
    public string Tel { get; set; }
    public decimal Lang { get; set; }
    public decimal Lat { get; set; }
    public string Address { get; set; }
    [RegularExpression("^[0-9]*$", ErrorMessage = "The PostalCode entered is not valid")]
    public string PostalCode { get; set; }
}