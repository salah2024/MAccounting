using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Media;

[Table("tblUserInfoMedia")]
public class clsUserInfoMedia:clsBaseEntity
{
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    public int Order { get; set; }
}