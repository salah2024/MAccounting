using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Guilds;

namespace Accounting.Domain.Entities.Visitor;

/// <summary>
/// صنف ویزیتور ها
/// صنف ها از مغازه های ویزیتور ها گرفته میشود
/// </summary>
[Table("tblVisitorGuilds")]
public class clsVisitorGuild
{
    #region Properties

    public Guid VisitorId { get; set; }

    public Guid GuildId { get; set; }

    #endregion

    #region Relations

    public clsVisitor Visitor { get; set; } = null!;
    public clsGuild Guild { get; set; } = null!;

    #endregion
}