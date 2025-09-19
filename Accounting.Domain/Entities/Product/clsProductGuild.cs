using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Guilds;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

/// <summary>
/// جدول واسط بین محصولات و صنف ها
/// هر محصول از چه تاریخی تا چه تاریخی فلان صنف ها را داشته است
/// </summary>
[Table("tblProductGuild")]
public class clsProductGuild : CustomBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی محصول
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// آیدی صنف
    /// </summary>
    public Guid GuildId { get; set; }

    #endregion

    #region Relations

    public clsProduct Product { get; set; }

    public clsGuild Guild { get; set; }

    #endregion
}