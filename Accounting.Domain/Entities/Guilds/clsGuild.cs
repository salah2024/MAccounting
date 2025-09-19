using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Guilds;

[Table("tblGuilds")]
public class clsGuild : clsBaseEntity
{
    public string Name { get; set; }
    public string? Description { get; set; }

    //public ICollection<clsCustomerPlaceInfo> CustomerPlaceInfo { get; set; }
    public ICollection<clsGuildMedia> GuildMedias { get; set; }
    public virtual ICollection<clsUserInfoGuilds> UserInfoGuilds { get; set; }
    public ICollection<clsProductGuild> ProductsGuilds { get; set; }
    public ICollection<clsGuildsTranslate> GuildsTranslates { get; set; }
    public ICollection<clsCategoryGuild> CategoryGuilds { get; set; }
}