using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblUserTokenJWT")]
public class clsUserTokenJWT:clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    public string TokenHash { get; set; }
    public DateTime TokenExpire { get; set; }
    public string? TokenRefreshHash { get; set; }
    public DateTime? TokenRefreshExpire { get; set; }
}