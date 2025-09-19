using System.ComponentModel.DataAnnotations.Schema;
using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Commons.Enums.Distribute;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.Supplier;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// موجودیت بخشنامه ها
/// نوع هر بخشنامه کلا سه نوع است
/// یا برای یک محصول خاص است
/// یا برای یک دسته بندی خاص است
/// یا روی کل فاکتور اعمال میگردد، در صورتی که دو مورد بالا نال باشند
/// </summary>
[Table("tblCirculars")]
public class clsCircular : clsBaseEntity
{
    #region Properties

    /// <summary>
    /// کد بخشنامه
    /// Unique
    /// </summary>
    public int Code { get; set; }

    /// <summary>
    /// نوع بخشنامه
    /// </summary>
    public CircularType CircularType { get; set; }

    /// <summary>
    /// طبق کدام بخشنامه تامین کننده بوده است
    /// </summary>

    [ForeignKey("SupplierCircular")]
    public Guid? SupplierCircularId { get; set; }
    public clsSupplierCircular? SupplierCircular { get; set; }

    /// <summary>
    /// این بخشنامه برای چه مدل محصولی ایجاد شده است
    /// </summary>
    public Guid? ProductModelId { get; set; }

    /// <summary>
    /// این بخشنامه برای چه دسته بندی ایجاد شده است
    /// </summary>
    public Guid? CategoryId { get; set; }

    /// <summary>
    /// از تاریخ
    /// </summary>
    public DateTime FromDate { get; set; }

    /// <summary>
    /// تا تاریخ
    /// </summary>
    public DateTime ToDate { get; set; }

    /// <summary>
    /// این بخشنامه در چه سال مالی ایجاد شده است
    /// </summary>
    public Guid FinancialYearId { get; set; }

    /// <summary>
    /// گیرنده این بخشنامه چه نقشی است
    /// </summary>
    public Guid ReceiverId { get; set; }

    /// <summary>
    /// این بخشنامه فعال باشد یا خیر
    /// </summary>
    public bool IsActive { get; set; } = true;

    #endregion

    #region Relations

    public clsProductModel ProductModel { get; set; }

    public clsCategory Category { get; set; }

    public clsFinancialYear FinancialYear { get; set; }

    public clsRole Receiver { get; set; }

    public ICollection<clsCircularStep> CircularSteps { get; set; }
    public ICollection<clsCircularPropertySubProperty> CircularPropertySubProperties { get; set; }

    #endregion
}