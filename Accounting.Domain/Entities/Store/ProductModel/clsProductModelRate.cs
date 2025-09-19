using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Store.ProductModel;

[Table("tblProductModelRate")]
public class clsProductModelRate:clsBaseEntity
{
    [ForeignKey("ProductModel")]
    public Guid ProductModelId { get; set; }
    public clsProductModel ProductModel { get; set; }
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    public int Rate { get; set; }
}