using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.OutgoingRemittance.Forms;

/// <summary>
/// فرم ایجاد حواله خروجی
/// </summary>
public class InsertOutgoingRemittanceFrm
{
    /// <summary>
    /// راننده
    /// </summary>
    public Guid DriverId { get; set; }

    /// <summary>
    /// موزع
    /// </summary>
    public Guid DistributorId { get; set; }

    /// <summary>
    /// فاکتور های این حواله
    /// </summary>
    [RequiredList]
    public HashSet<Guid> FactorIds { get; set; }
}