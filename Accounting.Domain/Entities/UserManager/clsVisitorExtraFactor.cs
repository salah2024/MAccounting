using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblVisitorExtraFactor")]
public class clsVisitorExtraFactor : clsBaseEntity
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int Count { get; set; }
    public bool IsActive { get; set; }
    [ForeignKey("userInfo")]
    public Guid UserId { get; set; }
    public clsUserInfo userInfo { get;set;}
}