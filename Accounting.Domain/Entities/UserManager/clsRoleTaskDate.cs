using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblRoleTaskDate")]
public class clsRoleTaskDate:clsBaseEntity
{
    [ForeignKey("clsRoleTask")]
    public Guid RoleTaskId { get; set; }
    public virtual clsRoleTask RoleTask { get; set; }
    public string DaysNum { get;set; }
    public DateTime FromDate { get;set; }
    public DateTime ToDate { get;set; } 
}