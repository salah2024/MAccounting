using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.WorkFollow;

[Table("tblWorkFollowLevel")]
public class clsWorkFollowLevel:clsBaseEntity
{
    [ForeignKey("WorkFollow")]
    public Guid WorkFollowId { get; set; }
    public clsWorkFollow WorkFollow { get; set; }
    /// <summary>
    /// 1-Role
    /// 2-User
    /// </summary>
    public int ReceiverType { get; set; }

    [ForeignKey("Role")]
    public Guid? RoleReceiverId { get; set; }
    public clsRole? Role { get; set; }
    [ForeignKey("User")]
    public Guid? UserReceiverId { get; set; }
    public clsUserInfo? User { get; set; }
    public int Order { get; set; }
}