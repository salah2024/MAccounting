using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.VerificationCodeManagment;

[Table("tblVerificationCode")]
public class clsVerificationCode:clsBaseEntity<long>
{
    [ForeignKey("clsUserInfo")]
    public Guid UserInfoId { get; set; } 
    public string VerificationCode { get; set;}
    public virtual clsUserInfo UserInfo { get; set; }

}