using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblUserInfoSocialNumber")]
public class clsUserInfoSocialNumber:clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    /// <summary>
    /// 1-telegram
    /// 2-whatsup
    /// 3-viber
    /// </summary>
    [ForeignKey("SocialType")]
    public Guid TypeId { get; set; }
    public clsBaseInfo SocialType { get; set; }
    public string Number { get; set; }
}