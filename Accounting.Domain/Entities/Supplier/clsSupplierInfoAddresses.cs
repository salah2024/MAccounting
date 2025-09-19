using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.PlaceManagement;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.Supplier;

[Table("tblSupplierInfoAddresses")]
public class clsSupplierInfoAddresses : clsBaseEntity
{
    [ForeignKey("SupplierInfo")]
    public Guid SupplierInfoId { get; set; }
    public clsSupplierInfos SupplierInfo { get; set; }
    [ForeignKey("UserFromOtherCallNumber")]
    public Guid? UserFromOtherCallNumberId { get; set; }
    public clsCustomerPlaceInfoOtherCallNumbers? UserFromOtherCallNumber { get; set; }
    //[ForeignKey("userInfoOtherCallNumber")]
    //public Guid? UserFromOtherCallNumberId { get; set; }
    //public clsUserInfoOtherCallNumbers? userInfoOtherCallNumber { get; set; }
    public string Address { get; set; }
    public string Phone { get; set; }
    public string Description { get; set; }
}
