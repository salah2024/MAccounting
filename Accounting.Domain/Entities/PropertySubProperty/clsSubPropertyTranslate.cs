using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.PropertySubProperty;

[Table("tblSubPropertyTranslate")]
public class clsSubPropertyTranslate:clsBaseEntity
{
    [ForeignKey("SubProperty")]
    public Guid SubPropertyId { get; set; }
    public clsSubProperty SubProperty { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}