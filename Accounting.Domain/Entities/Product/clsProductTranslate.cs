using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductTranslate")]
public class clsProductTranslate:clsBaseEntity
{
    [ForeignKey("Product")]
    public Guid ProductId { get; set; }
    public clsProduct Product { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}