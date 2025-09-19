using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PropertySubProperty;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Store.Menu;

[Table("tblMenuPropertySubProperty")]
public class clsMenuPropertySubProperty:clsBaseEntity
{
    [ForeignKey("Menu")]
    public Guid MenuId { get; set; }
    public clsMenu Menu { get; set; }
    [ForeignKey("PropertySubProperty")]
    public Guid PropertySubPropertyId { get; set; }
    public clsPropertySubProperty PropertySubProperty { get; set; }
}