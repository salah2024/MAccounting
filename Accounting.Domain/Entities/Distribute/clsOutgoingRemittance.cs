using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// حواله خروج
/// </summary>
[Table("tblOutgoingRemittances")]
[Index(nameof(Number), IsUnique = true)]
public class clsOutgoingRemittance : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// شماره حواله خروج
    /// </summary>
    public int Number { get; set; }

    /// <summary>
    /// موزع
    /// توزیع کننده
    /// </summary>
    public Guid DistributorId { get; set; }

    /// <summary>
    /// راننده
    /// </summary>
    public Guid DriverId { get; set; }

    #endregion

    #region Relations

    public clsUserInfo Distributor { get; set; }

    public clsUserInfo Driver { get; set; }

    public ICollection<clsOutgoingRemittanceFactor> Factors { get; set; }
        = new List<clsOutgoingRemittanceFactor>();

    #endregion
}