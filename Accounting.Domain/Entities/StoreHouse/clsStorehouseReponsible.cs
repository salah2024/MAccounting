using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.StoreHouse;

[Table("tblStorehouseReponsible")]
public class clsStorehouseReponsible:clsBaseEntity
{
    [ForeignKey("UserInfo")]
    public Guid UserInfoId { get; set; }
    public clsUserInfo UserInfo { get; set; }
    [ForeignKey("Storehouse")]
    public Guid StorehouseId { get; set; }
    public clsStorehouse Storehouse { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public bool IsActive { get; set; }

}