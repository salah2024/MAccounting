using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Distribute;
using Accounting.Domain.Entities.Media;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Supplier;

[Table("tblSupplierCircular")]
public class clsSupplierCircular : clsBaseEntity
{
    [ForeignKey("SupplierInfo")]
    public Guid SupplierInfoId { get; set; }
    public clsSupplierInfos SupplierInfo { get; set; }
    public string? Topic { get; set; }
    public string? Description { get; set; }
    /// <summary>
    /// در صورتی که بخشنامه های تامین کننده گان دارای عکس یا فایل باشد در این جدول ذخیره میگردند
    /// </summary>
    public ICollection<clsSupplierCircularMedia> supplierCircularMedias { get; set; }
    /// <summary>
    /// بخش نامه های تعریفی در سیستم طبق این اطلاعات
    /// </summary>
    public ICollection<clsCircular> Circulars { get; set; }
}
