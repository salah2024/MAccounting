using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.AccountingHeadRole;
using Accounting.Domain.Entities.AuditableEntity;
using Accounting.Domain.Entities.WorkFollow;
using Accounting.Domain.Entities.UserManager;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Domain.Entities.Identity;

[Table("tblRole")]
public class clsRole : IdentityRole<Guid>, IAuditableEntity
{
    #region BaseEntityProperties

    public DateTime InsertDateTime { get; set; } = DateTime.Now;
    public bool IsDeleted { get; set; } = false;
    public DateTime? UpdateDateTime { get; set; }
    public DateTime? RemoveDateTime { get; set; }
    public Guid? CreatorId { get; set; }
    public Guid? UpdaterId { get; set; }
    public Guid? DeleterId { get; set; }

    #endregion

    [Display(Name = "توضیحات")]
    [MaxLength(200)]
    public string Description { get; set; }
    public virtual ICollection<clsUserInRole> UserInRoles { get; set; }
    public virtual ICollection<clsRoleTask> RoleTasks { get; set; }
    public virtual ICollection<clsAccountingHeadRoles> AccountingHeadRoles { get; set; }
    public virtual ICollection<clsWorkFollowLevel> WorkFollowLevels { get; set; }
    public virtual ICollection<RoleClaim> RoleClaims { get; set; }
    public virtual ICollection<clsRoleTranslate> RoleTranslates { get; set; }
    public virtual ICollection<clsRoleClaimJWT> RoleClaimJwts { get; set; }
}