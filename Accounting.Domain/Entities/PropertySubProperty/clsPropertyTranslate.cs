using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PropertySubProperty;

[Table("tblPropertyTranslate")]
public class clsPropertyTranslate:clsBaseEntity
{
    [ForeignKey("Property")]
    public Guid PropertyId { get; set; }
    public clsProperty Property { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}