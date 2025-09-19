using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PlaceManagement;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Guilds;

/// <summary>
/// موجودیت صنف های مغازه ها
/// هر مغازه یک صنف فعال باید داشته باشد
/// </summary>
[Table("tblCustomerPlaceInfoGuilds")]
public class clsCustomerPlaceInfoGuild : CustomBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی مغازه
    /// </summary>
    public Guid CustomerPlaceInfoId { get; set; }

    /// <summary>
    /// آیدی صنف
    /// </summary>
    public Guid GuildId { get; set; }

    #endregion


    #region Relations

    public clsCustomerPlaceInfo CustomerPlaceInfo { get; set; }

    public clsGuild Guild { get; set; }

    #endregion
}