using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.RouteSection.ProvinceCity.Forms;

public class NewProvinceCityFrm
{
    public Guid? ParentId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Des { get; set; }
}