using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.SellFactor;

/// <summary>
/// محصول داخل پیش فاکتور
/// </summary>
[Table("tblInvoiceDraftProducts")]
[Index(nameof(InvoiceDraftId), nameof(ProductModelId), IsUnique = true)]
public class clsInvoiceDraftProduct : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// این محصول برای چه پیش فاکتوری است
    /// </summary>
    public Guid InvoiceDraftId { get; set; }

    /// <summary>
    /// محصول
    /// </summary>
    public Guid ProductModelId { get; set; }

    /// <summary>
    /// تعداد محصول در پیش فاکتور
    /// </summary>
    public int Count { get; set; }

    #endregion

    #region Relastions

    public clsInvoiceDraft InvoiceDraft { get; set; } = null!;

    public clsProductModel ProductModel { get; set; } = null!;

    #endregion
}