using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblCategoryTranslate")]
public class clsCategoryTranslate:clsBaseEntity
{
    [ForeignKey("Category")]
    public Guid CategoryId { get; set; }
    public clsCategory Category { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}