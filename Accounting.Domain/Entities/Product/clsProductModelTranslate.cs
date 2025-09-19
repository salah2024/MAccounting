using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelTranslate")]
public class clsProductModelTranslate : clsBaseEntity
{
    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public clsProductModel ProductModel {get;set;}
    public string Name { get; set; }
    public string Description { get; set; }
    public string KeyWord { get; set; }
    [ForeignKey("Language")]
    public Guid LanguageId { get; set; }
    public clsBaseInfo Language { get; set; }
}