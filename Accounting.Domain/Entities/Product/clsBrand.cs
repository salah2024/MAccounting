using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Media;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblBrand")]
public class clsBrand : clsBaseEntity
{
    public string Name { get; set; }
    public string Des { get; set; }
    public int Order { get; set; }
    public bool IsDisplay { get; set; } = true;
    public ICollection<clsBrandMedia> BrandMedias { get; set; }
    public ICollection<clsBrandTranslate> BrandTranslates { get; set; }
}