using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblUserInfoUserGroup")]
public class clsUserInfoUserGroup : clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public virtual clsUserInfo UserInfo {get;set;}
    [ForeignKey("UserGroup")]
    public Guid UserGroupId { get; set; }
    public virtual clsUserGroup UserGroup { get; set; }
}