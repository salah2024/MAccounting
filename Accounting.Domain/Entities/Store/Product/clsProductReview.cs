using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Store.Product;

[Table("tblProductReview")]
public class clsProductReview:clsBaseEntity
{
    [ForeignKey("Product")]
    public Guid ProductId { get; set; }
    public clsProduct Product { get; set; }
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    public string Review { get; set; }
}