using Accounting.Domain.Entities.AuditableEntity;
using Microsoft.AspNetCore.Identity;

namespace Accounting.Domain.Entities.Identity;

public class RoleClaim : IdentityRoleClaim<Guid>, IAuditableEntity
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

    #region Relations

    public clsRole Role { get; set; }

    #endregion
}