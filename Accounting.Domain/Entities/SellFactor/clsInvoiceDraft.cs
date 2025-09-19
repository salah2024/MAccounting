using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.SellFactor;

/// <summary>
/// موجودیت پیش فاکتور
/// </summary>
[Table("tblInvoiceDrafts")]
[Index(nameof(Number), IsUnique = true)]
public class clsInvoiceDraft : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی کاربر
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// آیا کاربر پیش فاکتور خود را تکمیل کرده است
    /// </summary>
    public bool IsConfirm { get; set; }

    /// <summary>
    /// تاریخ ثبت نهایی پیش فاکتور
    /// </summary>
    public DateTime? ConfirmDateTime { get; set; }

    /// <summary>
    /// آیا این پیش فاکتور پرینت شده است
    /// </summary>
    public bool IsPrinted { get; set; }

    /// <summary>
    /// شماره پیش فاکتور
    /// </summary>
    public int Number { get; set; }

    #endregion

    #region Relations

    public clsUserInfo User { get; set; } = null!;

    public ICollection<clsInvoiceDraftProduct> Products { get; set; }
        = new List<clsInvoiceDraftProduct>();

    #endregion
}