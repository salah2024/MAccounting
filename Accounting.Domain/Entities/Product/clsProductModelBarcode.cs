using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Product;

[Table("tblProductModelBarcode")]
public class clsProductModelBarcode:clsBaseEntity
{
    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public clsProductModel ProductModel { get; set; }
    public string Barcode { get; set; }
    public string BarcodeName { get; set; }
    public string Description { get; set; }
}