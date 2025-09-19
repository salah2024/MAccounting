using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.Identity;
using Accounting.Domain.Entities.ToolsOnForm;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.UserManager;

[Table("tblRoleTask")]
public class clsRoleTask:clsBaseEntity
{
    [ForeignKey("clsRole")]
    public Guid RoleId { get; set; }
    public virtual clsRole Role { get; set; }
    [ForeignKey("clsTask")]
    public Guid TaskId { get; set; }
    public virtual clsTask Task { get; set; }
    public ICollection<clsRoleTaskDate> RoleTaskDates { get; set;}
    public ICollection<clsRoleTaskFunctionsRelatedToTask> RoleTaskFunctionsRelatedToTasks { get; set; }
}