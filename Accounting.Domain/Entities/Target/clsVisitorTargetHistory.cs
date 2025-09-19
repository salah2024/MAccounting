using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Commons.Enums;

namespace Accounting.Domain.Entities.Target;

/// <summary>
/// سابقه تارگت ویزیتور
/// </summary>
[Table("tblVisitorTargetHistories")]
public class clsVisitorTargetHistory : HistoryBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی تارگت ویزیتور
    /// </summary>
    public Guid VisitorTargetId { get; set; }

    /// <summary>
    /// نوع عملیات
    /// </summary>
    public HistoryOperationType OperationType { get; set; }

    #endregion

    #region Relations

    public clsVisitorTarget VisitorTarget { get; set; }

    #endregion
}