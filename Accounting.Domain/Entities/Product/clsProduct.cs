using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Media;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProduct")]
public class clsProduct : clsBaseEntity
{
    [ForeignKey("Category")]
    public Guid CategoryId { get; set; }
    public clsCategory Category { get; set; }
    [ForeignKey("Brand")]
    public Guid? BrandId { get; set; }
    public clsBrand? Brand { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }
    public string AdditionalCode { get; set; }
    public string NickName { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
    public ICollection<clsProductModel> ProductModels { get; set; }
    public ICollection<clsProductMedia> ProductMedias { get; set; }
    public ICollection<clsProductGuild> ProductsGuilds { get; set; }
    = new List<clsProductGuild>();
    public ICollection<clsProductTranslate> ProductTranslates { get; set; }
    public ICollection<clsProductCategory> ProductCategories { get; set; } = new List<clsProductCategory>();
}