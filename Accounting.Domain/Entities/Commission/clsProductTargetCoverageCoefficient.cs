using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.Commission;

/// <summary>
/// موجودیت ضریب پوشش هدف کالایی و تشویقی کالا
/// </summary>
[Table("tblProductTargetCoverageCoefficients")]
[Index(nameof(CommissionGradeId), nameof(IsEncouragement), nameof(IsDeleted), IsUnique = true)]
public class clsProductTargetCoverageCoefficient : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// گرید این ضریب
    /// </summary>
    public Guid CommissionGradeId { get; set; }

    /// <summary>
    /// ضریب پوشش رسیدن به تارگت فروش ویزیتور
    /// عالی
    /// </summary>
    [Precision(5, 2)]
    public decimal ExcellentCoveragePercent { get; set; }

    /// <summary>
    /// وزن پورسانت عالی
    /// </summary>
    [Precision(5, 2)]
    public decimal ExcellentCommissionPercent { get; set; }

    /// <summary>
    /// ضریب پوشش رسیدن به تارگت فروش ویزیتور
    /// خوب
    /// </summary>
    [Precision(5, 2)]
    public decimal GoodCoveragePercent { get; set; }

    /// <summary>
    /// وزن پورسانت خوب
    /// </summary>
    [Precision(5, 2)]
    public decimal GoodCommissionPercent { get; set; }

    /// <summary>
    /// ضریب پوشش رسیدن به تارگت فروش ویزیتور
    /// متوسط
    /// </summary>
    [Precision(5, 2)]
    public decimal AverageCoveragePercent { get; set; }

    /// <summary>
    /// وزن پورسانت متوسط
    /// </summary>
    [Precision(5, 2)]
    public decimal AverageCommissionPercent { get; set; }

    /// <summary>
    /// ضریب پوشش رسیدن به تارگت فروش ویزیتور
    /// ضغیف
    /// </summary>
    [Precision(5, 2)]
    public decimal BadCoveragePercent { get; set; }

    /// <summary>
    /// وزن پورسانت ضغیف
    /// </summary>
    [Precision(5, 2)]
    public decimal BadCommissionPercent { get; set; }

    /// <summary>
    /// آیا این رکورد تشویقی است ؟
    /// </summary>
    public bool IsEncouragement { get; set; }

    #endregion

    #region Relations

    /// <summary>
    /// گرید این ضریب
    /// </summary>
    public clsCommissionGrade CommissionGrade { get; set; }

    public ICollection<clsProductTargetCoverageCoefficientHistory> ProductTargetCoverageCoefficientHistories { get; set; }

    #endregion
}