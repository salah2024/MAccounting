using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.WorkFollow;

[Table("tblWorkFollowEventState")]
public class clsWorkFollowEventState : clsBaseEntity
{
    [ForeignKey("WorkFollowEvent")]
    public Guid WorkFollowEventId { get; set; }
    public clsWorkFollowEvent WorkFollowEvent { get; set; }
    public int WorkFollowLevelNum { get; set; }
    public bool? Confirm { get; set; }
    //اگر به نال تبدیل شود و کانفیرم هم نال باشد، یعنی کاربر رویداد را مشاهده نموده و بدون نظر دوباره آنرا معلق نموده
    //بطور پیشفرض برابر با 
    //false
    //میباشد
    public bool? IsView { get; set; } = false;
    [ForeignKey("UserConfirmReject")]
    public Guid? UserConfirmRejectId { get; set; }
    public clsUserInfo? UserConfirmReject { get; set; }
    [ForeignKey("UserViewer")]
    public Guid? UserViewerId { get; set; }
    public clsUserInfo? UserViewer { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
}