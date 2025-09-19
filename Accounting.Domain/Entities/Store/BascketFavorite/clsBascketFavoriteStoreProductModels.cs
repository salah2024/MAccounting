using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Store.BascketFavorite;

[Table("tblBascketFavoriteStoreProductModels")]
public class clsBascketFavoriteStoreProductModels : clsBaseEntity
{
    [ForeignKey("UserBascketFavoriteStore")]
    public Guid UserBascketFavoriteStoreId { get; set; }
    public clsUserBascketFavoriteStore UserBascketFavoriteStore { get;set;}
    //[ForeignKey("ProductModel")]
    //public Guid ProductModelId { get; set; }
    //public clsProductModel ProductModel { get; set; }
    [ForeignKey("ProductModelStock")]
    public Guid ProductModelStockId { get; set; }
    public clsProductModelStock ProductModelStock { get; set; }
    public long Count { get; set; }
}