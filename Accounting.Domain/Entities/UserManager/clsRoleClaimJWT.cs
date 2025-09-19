using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblRoleClaimJWT",Schema = "dbo")]
public  class clsRoleClaimJWT:clsBaseEntity
{
    [ForeignKey("clsRole")]
    public Guid RoleId { get; set; }
    public virtual clsRole Role { get; set; }

    [MaxLength(255)]
    public string ClaimType { get; set; }

    [MaxLength(1500)]
    public string ClaimValue { get; set; }

}