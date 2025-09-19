using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Media;

[Table("tblProductMedia")]
public class clsProductMedia:clsBaseEntity
{
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    [ForeignKey("Product")]
    public Guid ProductId { get; set; }
    public clsProduct Product { get; set; }
    public int Order { get; set; }
}