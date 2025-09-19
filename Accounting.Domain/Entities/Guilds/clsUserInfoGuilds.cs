using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Guilds;

[Table("tblUserInfoGuilds")]
public class clsUserInfoGuilds:clsBaseEntity
{
    [ForeignKey("clsUserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    [ForeignKey("clsGuilds")]
    public Guid GuildsId { get; set; }
    public clsGuild Guilds { get; set; }
}