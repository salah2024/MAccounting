using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.AccountingHeadCostCenter;
using Accounting.Domain.Entities.AccountingHeadRole;
using Accounting.Domain.Entities.Document;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Setting;
using Accounting.Domain.Entities.StoreHouseReceipt;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.AccountingHead;

[Table("tblAccountingHead")]
[Index(nameof(JpTopicGroupId), IsUnique = true)]
[Index(nameof(JpTopicId), IsUnique = true)]
[Index(nameof(JpTopicCode), IsUnique = true)]
[Index(nameof(JpTopicGroupCode), IsUnique = true)]
public class clsAccountingHead : clsBaseEntity
{
    public Guid? ParentId { get; set; }
    [Display(Name = "Title")]
    [Required(ErrorMessage = "the title should not be empty")]
    public string Name { get; set; }
    [Required(ErrorMessage = "the code should not be empty")]
    //[RegularExpression(@"^\d+\.\d{0,2}$", ErrorMessage = "code must be numeric")]
    public string Code { get; set; }
    [MaxLength(200)]
    public string? Description { get; set; }
    public string Color { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    /// <summary>
    /// 1-بستانکار----Creditor
    /// 2-بدهکار----Debtor
    /// 3-خنثی----Neutral
    /// 
    /// For Get All fields have to select on BaseInfoType Table With TypeName="Nature"
    /// </summary>
    /// 
    [ForeignKey("BaseInfo")]
    public Guid Nature { get; set; }
    public virtual clsBaseInfo BaseInfo { get; set; }
    //[RegularExpression(@"^\d+\.\d{0,2}$", ErrorMessage = "code must be numeric")]
    public string QuickCode { get; set; } = "0";
    public bool IsPerson { get; set; } = false;
    public bool IsCheque { get; set; } = false;
    public bool IsPos { get; set; } = false;
    public bool IsCart { get; set; } = false;
    public bool IsHasChild { get; set; } = false;
    public bool IsHasActionToChild { get; set; } = false;
    public bool IsDetailed { get; set; } = false;
    public bool UseBuyAndSell { get; set; } = false;
    public bool IsCommercial { get; set; } = false;
    public bool IsAlways { get; set; } = false;
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// کد گروه حساب جهان پیوند
    /// </summary>
    [MaxLength(100)]
    public string? JpTopicGroupCode { get; set; }

    /// <summary>
    /// کد سرفصل جهان پیوند
    /// </summary>
    [MaxLength(100)]
    public string? JpTopicCode { get; set; }

    /// <summary>
    /// آیدی گروه حساب جهان پیوند
    /// </summary>
    public int? JpTopicGroupId { get; set; }

    /// <summary>
    /// آیدی سرفصل جهان پیوند
    /// </summary>
    public int? JpTopicId { get; set; }

    public virtual ICollection<clsDocumentDetails> DocumentDetailses { get; set; }
    public virtual ICollection<clsAccountingHeadCostCenter> AccountingHeadCostCenter { get; set; }
    public virtual ICollection<clsAccountingHeadRoles> AccountingHeadRoles { get; set; }
    public virtual ICollection<clsAccountingHeadUserGroup> AccountingHeadUserGroup { get; set; }
    public virtual ICollection<clsAccountingHeadDefaultForReciepts> AccountingHeadDefaultForRecieptses { get; set; }
    public virtual ICollection<clsAccountingHeadStoreHouseReceipt> AccountingHeadStoreHouseReceipts { get; set; }
    public virtual ICollection<clsAccountingHeadStoreHouseReceiptPayingTypeMixed> AccountingHeadStoreHouseReceiptPayingTypeMixeds { get; set; }
    public ICollection<clsAccountingHeadTranslate> AccountingHeadTranslates { get; set; }
    public clsAccountingHeadRequiredDetailed AccountingHeadRequiredDetaileds { get; set; }
    public ICollection<clsAccountingHeadRequiredDetailedValue> AccountingHeadRequiredDetailedValues { get; set; }
}