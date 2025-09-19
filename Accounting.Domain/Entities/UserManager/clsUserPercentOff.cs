using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblUserPercentOff")]
public class clsUserPercentOff:clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public virtual clsUserInfo UserInfo { get; set; }
    [Column(TypeName ="decimal(18,2)")]
    public decimal PercentOff { get; set; }
}