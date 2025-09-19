using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.Product;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Supplier;
[Table("tblSupplierInfos")]
public class clsSupplierInfos : clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    /// <summary>
    /// برند تامین کننده
    /// </summary>
    [ForeignKey("Brand")]
    public Guid? BrandId { get; set; }
    public clsBrand? Brand { get; set; }
    /// <summary>
    /// حقیقی یا حقوقی
    /// ترو حقوقی، فالس حقیقی
    /// </summary>
    public bool IsLegal { get; set; }
    public string? RegisterCode { get; set; }
    public string? NationalCode { get; set; }
    public string? EconomicCode { get; set; }
    public ICollection<clsSupplierInfoAddresses> supplierInfoAddresses { get; set; }
    public ICollection<clsSupplierCorrespondence> SupplierCorrespondence { get; set; }
    public ICollection<clsSupplierCircular> supplierCirculars { get; set; }
}
