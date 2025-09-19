using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Identity;

public class clsUserInfoBankRank:clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    public DateTime GetDateCode { get; set; }
    public long Code { get; set; }  
    public long Rank { get; set; }
}
