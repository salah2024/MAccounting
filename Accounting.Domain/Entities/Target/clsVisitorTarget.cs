using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.Target;

/// <summary>
/// موجودیت تارگت ویزیتور
/// </summary>
[Table("tblVisitorTargets")]
[Index(nameof(VisitorId), nameof(Year), nameof(Month), nameof(IsDeleted), IsUnique = true)]
public class clsVisitorTarget : CustomBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی ویزیتور
    /// </summary>
    public Guid VisitorId { get; set; }

    /// <summary>
    /// تاریخ شروع
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// تاریخ پایان
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// سال ایجاد تارگت
    /// از این مورد برای
    /// Unique
    /// کردن استفاده میشود
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// ماه ایجاد تارگت
    /// از این مورد برای
    /// Unique
    /// کردن استفاده میشود
    /// </summary>
    public byte Month { get; set; }

    /// <summary>
    /// در چه سال مالی این تارگت ایجاد شده است
    /// </summary>
    public Guid FinancialYearId { get; set; }

    #endregion

    #region Relations

    public clsFinancialYear FinancialYear { get; set; }

    public clsUserInfo Visitor { get; set; }

    public ICollection<clsVisitorTargetProduct> Products { get; set; }

    public ICollection<clsVisitorTargetHistory> Histories { get; set; }
        = new List<clsVisitorTargetHistory>();

    #endregion
}