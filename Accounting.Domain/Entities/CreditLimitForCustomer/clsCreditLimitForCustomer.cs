using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.CreditLimitForCustomer;

[Table("tblCreditLimitForCustomer")]
public class clsCreditLimitForCustomer:clsBaseEntity
{
    [ForeignKey("clsUserInfo")]
    public Guid UserInfoId { get; set; }
    public virtual clsUserInfo UserInfo { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }
    //public DateTime Date { get; set; }
    public bool IsActive { get; set; }
    public bool IsCash { get; set; }
}