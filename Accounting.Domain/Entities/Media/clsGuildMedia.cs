using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.Media;

[Table("tblGuildMedia")]
public class clsGuildMedia:clsBaseEntity
{
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    [ForeignKey("Guild")]
    public Guid GuildId { get; set; }
    public clsGuild Guild { get; set; }
    public int Order { get; set; }
}
