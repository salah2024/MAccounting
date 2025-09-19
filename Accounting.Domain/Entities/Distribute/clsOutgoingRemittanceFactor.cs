using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.SellFactor;

/// <summary>
/// فاکتور حواله خروج
/// </summary>
[Table("tblOutgoingRemittancesFactors")]
public class clsOutgoingRemittanceFactor : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// این فاکتور برای چه حواله خروجی است
    /// </summary>
    public Guid OutgoingRemittanceId { get; set; }

    /// <summary>
    /// فاکتور
    /// </summary>
    public Guid SellFactorId { get; set; }

    #endregion

    #region Relations

    public clsOutgoingRemittance OutgoingRemittance { get; set; }

    public clsSellFactor SellFactor { get; set; }

    #endregion
}