using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Distribute;

namespace Accounting.Domain.Entities.BaseInfo;

/// <summary>
/// موجودیت سال مالی
/// قابل ویرایش نیست
/// </summary>
[Table("tblFinancialYears")]
public class clsFinancialYear : clsBaseEntity
{
    #region Properties

    [Required]
    [MaxLength(200)]
    public string Title { get; set; }

    public DateTime FromDate { get; set; }

    public DateTime ToDate { get; set; }

    /// <summary>
    /// آیا این سال مالی باز است
    /// </summary>
    public bool IsOpen { get; set; }

    #endregion

    #region Relations

    public ICollection<clsVisitorBasePlan> VisitorConstantRoutes { get; set; }

    #endregion
}