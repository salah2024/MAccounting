using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Forms;

public class NewAccountingHeadFrm
{
    public Guid ParentId { get; set; }
    [Display(Name = "Title")]
    [Required(ErrorMessage = "the title should not be empty")]
    public string Name { get; set; }
    [Required(ErrorMessage = "the code should not be empty")]
    [RegularExpression("^[0-9]*([.,][0-9]*)?$", ErrorMessage = "The code entered is not valid")]
    public string Code { get; set; }
    public string Color { get; set; }
    [MaxLength(200)]
    public string? Description { get; set; }
    public string DisplayName { get; set; }
    /// <summary>
    /// 1-بستانکار
    /// 2-بدهکار
    /// 3-خنثی
    /// </summary>
    /// 
    [Required]
    public Guid Nature { get; set; }
    [RegularExpression(@"^\d*.?\d+$", ErrorMessage = "quick code must be numeric")]
    public string QuickCode { get; set; }
    [Required]
    public bool IsPerson { get; set; } = false;
    [Required]
    public bool IsHasChild { get; set; } = false;
    public bool IsCheque { get; set; } = false;
    public bool IsPos { get; set; } = false;
    public bool IsCart { get; set; } = false;
    public bool IsDetailed { get; set; } = false;
    [Required]
    public bool IsHasActionToChild { get; set; } = false;
    [Required]
    public bool UseBuyAndSell { get; set; } = false;
    [Required]
    public bool IsCommercial { get; set; } = false;
    [Required]
    public bool IsAlways { get; set; } = false;    
    public List<Guid> lstRequiredDetailed { get; set; }
    //public AccountingHeadRequiredDetailedForAHInsertDto RequiredDetailed { get; set; }
    public List<UserGroupDto> lstUserGroups { get; set; }
    public List<CostCenterDto> lstCostCenters { get; set; }

}

//public class AccountingHeadRequiredDetailedForAHInsertDto
//{
//    public bool IsColor { get; set; }
//    public bool IsProperties { get; set; }
//    public bool IsSize { get; set; }
//    public bool IsWeight { get; set; }
//    public bool IsStorehouse { get; set; }
//    public bool IsProductModelStock { get; set; }
//    public bool IsProductModelStockCount { get; set; }
//    public bool IsAccountNumber { get; set; }
//}