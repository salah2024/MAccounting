using System.ComponentModel.DataAnnotations;
using Accounting.Common.Attributes;

namespace Accounting.Application.Services.DistributeSection.Circular.Forms;

/// <summary>
/// درخواست ایجاد بخشنامه جدید
/// </summary>
public class InsertCircularFrm
{
    /// <summary>
    /// طبق کدام بخشنامه تامین کننده بوده است
    /// </summary>
    public Guid? SupplierCircular { get; set; }

    public Guid? CategoryId { get; set; }

    public Guid? ProductModelId { get; set; }

    public DateTime FromDate { get; set; }

    [GreaterThan(nameof(FromDate))]
    public DateTime ToDate { get; set; }

    /// <summary>
    /// گیرنده
    /// </summary>
    [Required]
    public Guid ReceiverId { get; set; }
}