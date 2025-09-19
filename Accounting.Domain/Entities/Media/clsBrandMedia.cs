using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Media;

[Table("tblBrandMedia")]
public class clsBrandMedia:clsBaseEntity
{
    [ForeignKey("Media")]
    public Guid MediaId { get; set; }
    public clsMedia Media { get; set; }
    [ForeignKey("Brand")]
    public Guid BrandId { get; set; }
    public clsBrand Brand { get; set; }
    public int Order { get; set; }
}