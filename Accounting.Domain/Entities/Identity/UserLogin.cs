using Microsoft.AspNetCore.Identity;
using Accounting.Domain.Entities.AuditableEntity;

namespace Accounting.Domain.Entities.Identity;

public class UserLogin : IdentityUserLogin<Guid>, IAuditableEntity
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

    public clsUserInfo User { get; set; }
   

    #endregion
}
