using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.PlaceManagement;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.SellFactor;

/// <summary>
/// موجودیت پیش فاکتور مغازه ها
/// </summary>
[Table("tblCustomerPlaceInvoiceDrafts")]
[Index(nameof(Number), IsUnique = true)]
public class clsCustomerPlaceInvoiceDraft : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// آیدی مغازه
    /// برای کدام مغازه فاکتور صادر شده است
    /// </summary>
    public Guid CustomerPlaceId { get; set; }

    /// <summary>
    /// آیا ویزیتور پیش فاکتور خود را تکمیل کرده است
    /// </summary>
    public bool IsConfirm { get; set; }

    /// <summary>
    /// تاریخ ثبت نهایی پیش فاکتور توسط ویزیتور
    /// </summary>
    public DateTime? ConfirmDateTime { get; set; }

    /// <summary>
    /// کدام ویزیتور این پیش فاکتور را درست کرده است
    /// </summary>
    public Guid VisitorId { get; set; }

    /// <summary>
    /// این فاکتور توسط چه ویزیتوری تایید شده است
    /// امکان دارد که سازنده فاکتور یک ویزیتور باشد
    /// ولی مغازه به یک ویزیتور دیگر انتقال یابد این فاکتور توسط ویزیتور دیگری تایید شود
    /// </summary>
    public Guid? ConfirmedByVisitorId { get; set; }

    /// <summary>
    /// شماره پیش فاکتور
    /// به ترتیب افزایش می یابد
    /// </summary>
    public int Number { get; set; }

    #endregion

    #region Relations

    public clsUserInfo Visitor { get; set; } = null!;

    public clsUserInfo ConfirmedByVisitor { get; set; } = null!;

    public clsCustomerPlaceInfo CustomerPlace { get; set; } = null!;

    public ICollection<clsCustomerPlaceInvoiceDraftProduct> Products { get; set; } = new List<clsCustomerPlaceInvoiceDraftProduct>();

    #endregion
}