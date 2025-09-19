using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Forms.UpdateStorehouseArrangement;

public class UpdateStorehouseArrangementFrm
{
    public Guid StorehouseArrangementId { get; set; }
    public string Name { get; set; }
    [Required]
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    public string Code { get; set; }
    public string Description { get; set; }
}