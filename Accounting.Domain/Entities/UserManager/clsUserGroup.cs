using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.AccountingHead;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblUserGroup")]
public class clsUserGroup : clsBaseEntity
{
    public string Name { get; set; }
    public string Color { get; set; }
    public string Description { get; set; }
    [ForeignKey("UserGroup")]
    public Guid? ParentId { get; set; }
    public virtual clsUserGroup UserGroup { get; set; }
    public virtual ICollection<clsUserInfoUserGroup> UserInfoUserGroups { get; set; }
    public virtual ICollection<clsAccountingHeadUserGroup> AccountingHeadUserGroups { get; set; }
    public virtual ICollection<clsUserGroupTranslate> UserGroupTranslates { get; set; }
}