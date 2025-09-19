using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblUserInfoOtherCallNumbers")]
public class clsUserInfoOtherCallNumbers:clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    public string Name { get; set; }
    public string Number { get; set; }
    [ForeignKey("Post")]
    public Guid PostId { get; set; }
    public clsBaseInfo Post { get; set; }
}