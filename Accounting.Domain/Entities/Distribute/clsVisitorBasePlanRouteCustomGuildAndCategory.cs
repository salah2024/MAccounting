using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Guilds;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// در یک مسیر خاص یک صنف و یا یک دسته بندی خاصل را بفروشد
/// </summary>
[Table("tblVisitorBasePlanRouteCustomGuildsAndCategories")]
public class clsVisitorBasePlanRouteCustomGuildAndCategory : clsBaseEntity
{
    #region Properties

    public Guid VisitorBasePlanRouteId { get; set; }

    public Guid? GuildId { get; set; }

    public Guid? CategoryId { get; set; }

    #endregion

    #region Relations

    public clsVisitorBasePlanRoute VisitorBasePlanRoute { get; set; }

    public clsGuild Guild { get; set; }

    public clsCategory Category { get; set; }

    #endregion
}