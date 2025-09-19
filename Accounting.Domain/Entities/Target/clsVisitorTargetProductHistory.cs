using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Commons.Enums;

namespace Accounting.Domain.Entities.Target;

/// <summary>
/// سابقه محصول تارگت ویزیتور
/// </summary>
[Table("tblVisitorTargetProductHistories")]
public class clsVisitorTargetProductHistory : HistoryBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی محصول تارگت ویزیتور
    /// </summary>
    public Guid VisitorTargetProductId { get; set; }

    /// <summary>
    /// نوع عملیات
    /// </summary>
    public HistoryOperationType OperationType { get; set; }

    #endregion

    #region Relations

    public clsVisitorTargetProduct VisitorTargetProduct { get; set; }

    #endregion
}