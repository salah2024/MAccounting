using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Media;

[Table("tblCategoryMedia")]
public class clsCategoryMedia:clsBaseEntity
{
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    [ForeignKey("Category")]
    public Guid CategoryId { get; set; }
    public clsCategory Category { get; set; }
    public int Order { get; set; }
}