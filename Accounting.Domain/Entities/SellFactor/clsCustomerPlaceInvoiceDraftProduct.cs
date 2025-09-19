using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PlaceManagement;
using Accounting.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Domain.Entities.SellFactor;

/// <summary>
/// موجودیت محصولات پیش فاکتور مغازه ها
/// </summary>
[Table("tblCustomerPlaceInvoiceDraftProducts")]
[Index(nameof(ProductModelId), nameof(CustomerPlaceInvoiceDraftId), IsUnique = true)]
public class clsCustomerPlaceInvoiceDraftProduct : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// این محصول برای کدام پیش فاکتور است
    /// </summary>
    public Guid CustomerPlaceInvoiceDraftId { get; set; }

    /// <summary>
    /// محصول
    /// </summary>
    public Guid ProductModelId { get; set; }

    /// <summary>
    /// تعداد محصول در پیش فاکتور
    /// </summary>
    public int Count { get; set; }

    #endregion

    #region Relations

    public clsCustomerPlaceInvoiceDraft CustomerPlaceInvoiceDraft { get; set; } = null!;

    public clsProductModel ProductModel { get; set; } = null!;

    #endregion
}