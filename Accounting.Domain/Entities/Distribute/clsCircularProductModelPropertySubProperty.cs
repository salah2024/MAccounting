using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PropertySubProperty;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Domain.Entities.Distribute;

/// <summary>
/// در صورتی که نوع بخشنامه محصول تعیین شد، 
/// بایستی در صورت داشتن خصوصیت، خصوصیات مربوطه ارسال گردد
/// </summary>
[Table("tblCircularPropertySubProperty")]
public class clsCircularPropertySubProperty:clsBaseEntity
{
    [ForeignKey("Circular")]
    public Guid CircularId { get; set; }
    public clsCircular Circular { get; set; }
    [ForeignKey("PropertySubProperty")]
    public Guid PropertySubPropertyId { get; set; }
    public clsPropertySubProperty PropertySubProperty { get; set; }
}
