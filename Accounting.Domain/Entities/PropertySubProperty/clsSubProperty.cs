using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PropertySubProperty;

[Table("tblSubProperty")]
public class clsSubProperty:clsBaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public ICollection<clsSubPropertyTranslate> SubPropertyTranslates { get; set; }
    public ICollection<clsPropertySubProperty> PropertySubProperties { get; set; }
}