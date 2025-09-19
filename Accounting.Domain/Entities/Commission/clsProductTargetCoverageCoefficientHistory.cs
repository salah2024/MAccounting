using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Commons.Enums;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.Commission;

/// <summary>
/// موجودیت سابقه ضریب پوشش هدف کالایی
/// </summary>
[Table("tblProductTargetCoverageCoefficientHistories")]
public class clsProductTargetCoverageCoefficientHistory : HistoryBaseEntity
{
    #region Properties

    /// <summary>
    /// این سابقه کدام "ضریب پوشش هدف کالایی" است
    /// </summary>
    public Guid ProductTargetCoverageCoefficientId { get; set; }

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
    public decimal AverageGoodCoveragePercent { get; set; }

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
    public decimal BadGoodCoveragePercent { get; set; }

    /// <summary>
    /// وزن پورسانت ضغیف
    /// </summary>
    [Precision(5, 2)]
    public decimal BadCommissionPercent { get; set; }

    /// <summary>
    /// نوع عملیات
    /// </summary>
    public HistoryOperationType OperationType { get; set; }

    #endregion

    #region Relations

    /// <summary>
    /// گرید این ضریب
    /// </summary>
    public clsCommissionGrade CommissionGrade { get; set; }

    /// <summary>
    /// ضریب پوشش هدف کالایی این سابقه
    /// </summary>
    public clsProductTargetCoverageCoefficient ProductTargetCoverageCoefficient { get; set; }

    #endregion
}