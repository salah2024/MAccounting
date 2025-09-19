using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Supplier;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Media;

/// <summary>
/// در صورتی که مکاتبات با تامین کننده گان دارای عکس یا فایل باشد در این جدول ذخیره میگردند
/// </summary>
[Table("tblSupplierCorrespondenceMedia")]
public class clsSupplierCorrespondenceMedia:clsBaseEntity
{
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    [ForeignKey("SupplierCorrespondence")]
    public Guid SupplierCorrespondenceId { get; set; }
    public clsSupplierCorrespondence SupplierCorrespondence { get; set; }
    public int Order { get; set; }
}
