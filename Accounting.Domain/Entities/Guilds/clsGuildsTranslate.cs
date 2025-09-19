using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Guilds;

[Table("tblGuildsTranslate")]
public class clsGuildsTranslate:clsBaseEntity
{
    [ForeignKey("Guild")]
    public Guid GuildId { get; set; }
    public clsGuild Guild { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}