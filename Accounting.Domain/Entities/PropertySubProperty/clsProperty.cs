using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PropertySubProperty;

[Table("tblProperty")]
public class clsProperty:clsBaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public ICollection<clsPropertySubProperty> PropertySubProperties { get; set; }
    public ICollection<clsPropertyTranslate> PropertyTranslates { get; set; }
}