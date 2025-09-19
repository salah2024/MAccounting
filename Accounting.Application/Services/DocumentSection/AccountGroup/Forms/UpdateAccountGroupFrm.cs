using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Forms;

public class UpdateAccountGroupFrm
{
    [Required]
    public Guid AccountGroupId { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    [RegularExpression("^[0-9]*$", ErrorMessage = "The code entered is not valid")]
    public string Code { get; set; }
    public string Description { get; set; }
    public Guid Nature { get; set; }
    public bool IsAlways { get; set; }
    public string Color { get; set; }
}