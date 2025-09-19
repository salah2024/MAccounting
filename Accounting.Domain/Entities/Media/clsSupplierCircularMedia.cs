using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using Accounting.Domain.Entities.Supplier;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.Media;

/// <summary>
/// در صورتی که بخشنامه های تامین کننده گان دارای عکس یا فایل باشد در این جدول ذخیره میگردند
/// </summary>
[Table("tblSupplierCircularMedia")]
public class clsSupplierCircularMedia : clsBaseEntity
{
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    [ForeignKey("SupplierCircular")]
    public Guid SupplierCircularId { get; set; }
    public clsSupplierCircular SupplierCircular { get; set; }
    public int Order { get; set; }
}
