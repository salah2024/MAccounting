using Accounting.Domain.Entities.Commons;
using Accounting.Domain.Entities.UserManager;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.ToolsOnForm;

[Table("tblRoleTaskFunctionsRelatedToTask")]
public class clsRoleTaskFunctionsRelatedToTask:clsBaseEntity
{
    [ForeignKey("RoleTask")]
    public Guid RoleTaskId { get; set; }
    public virtual clsRoleTask RoleTask { get; set; }
    [ForeignKey("FunctionsRelatedToTask")]
    public Guid FunctionsRelatedToTaskId { get; set; }
    public virtual clsFunctionsRelatedToTask FunctionsRelatedToTask { get; set; }
    public ICollection<clsRoleTaskFunctionsRelatedToTaskDate> RoleTaskFunctionsRelatedToTaskDates { get; set; }
}