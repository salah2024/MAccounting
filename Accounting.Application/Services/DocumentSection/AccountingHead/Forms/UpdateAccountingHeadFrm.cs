using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Forms;

public class UpdateAccountingHeadFrm
{
    public Guid AccountingHeadId { get; set; }
    [Display(Name = "Title")]
    [Required(ErrorMessage = "the title should not be empty")]
    public string Name { get; set; }
    //[Required(ErrorMessage = "the code should not be empty")]
    //[RegularExpression(@"^\d*.?\d+$", ErrorMessage = "code must be numeric")]
    //public string Code { get; set; }
    [MaxLength(200)]
    public string? description { get; set; }

    public string Color { get; set; }
    public string Code { get; set; }
    public string DisplayName { get; set; }
    public Guid Nature { get; set; }
    //[RegularExpression(@"^\d+\.\d{0,2}$", ErrorMessage = "code must be numeric")]
    public string QuickCode { get; set; }
    [Required]
    public bool IsPerson { get; set; } = false;
    [Required]
    public bool IsHasChild { get; set; } = false;
    [Required]
    public bool IsHasActionToChild { get; set; } = false;
    [Required]
    public bool UseBuyAndSell { get; set; } = false;
    [Required]
    public bool IsCommercial { get; set; } = false;
    [Required]
    public bool IsAlways { get; set; } = false;
    public List<UserGroupForUpdateDto> lstUserGroups { get; set; }
    public List<CostCenterForUpdateDto> lstCostCenters { get; set; }

}