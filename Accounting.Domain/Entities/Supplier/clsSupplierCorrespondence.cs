using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Media;
using Accounting.Domain.Entities.PlaceManagement;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Supplier;

/// <summary>
/// مکاتبات با تامین کننده
/// </summary>
[Table("tblSupplierCorrespondence")]
public class clsSupplierCorrespondence : clsBaseEntity
{
    [ForeignKey("SupplierInfo")]
    public Guid SupplierInfoId { get; set; }
    public clsSupplierInfos SupplierInfo { get; set; }
    /// <summary>
    /// کاربری که باهاش مکاتبه شده است
    /// ممکن است از کاربران وارد شده انتخاب شود و یا ممکن است 
    /// کاربری جدید بوده که بایستی نامش ثبت گردد
    /// </summary>
    [ForeignKey("CustomerPlaceInfoOtherCallNumber")]
    public Guid? UserFromOtherCallNumberId { get; set; }
    public clsCustomerPlaceInfoOtherCallNumbers? CustomerPlaceInfoOtherCallNumber { get; set; }
    /// <summary>
    /// کاربر جدید بوده که بایستی نامش ثبت گردد
    /// </summary>
    public string? UserFullName { get; set; }
    /// <summary>
    /// متن گفتگو
    /// </summary>
    public string? Dialog { get; set; }
    /// <summary>
    /// در صورتی که مکاتبات با تامین کننده گان دارای عکس یا فایل باشد در این جدول ذخیره میگردند
    /// </summary>
    public ICollection<clsSupplierCorrespondenceMedia> supplierCorrespondenceMedias { get; set; }
}
