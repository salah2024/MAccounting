using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.AuditableEntity;

namespace Accounting.Domain.Entities.Identity;

[Table("tblUserInRole")]
public class clsUserInRole : IdentityUserRole<Guid>, IAuditableEntity
{
    #region BaseEntityProperties
    public Guid ID { get; set; } = Guid.NewGuid();
    public DateTime InsertDateTime { get; set; } = DateTime.Now;
    public bool IsDeleted { get; set; } = false;
    public DateTime? UpdateDateTime { get; set; }
    public DateTime? RemoveDateTime { get; set; }
    public Guid? CreatorId { get; set; }
    public Guid? UpdaterId { get; set; }
    public Guid? DeleterId { get; set; }

    #endregion
    public virtual clsUserInfo UserInfo { get; set; }
    public virtual clsRole Role { get; set; }
}