using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.ToolsOnForm;

[Table("tblRoleTaskFunctionsRelatedToTaskDate")]
public class clsRoleTaskFunctionsRelatedToTaskDate:clsBaseEntity
{
    [ForeignKey("RoleTaskFunctionsRelatedToTask")]
    public Guid RoleTaskFunctionsRelatedToTaskId { get; set; }
    public clsRoleTaskFunctionsRelatedToTask RoleTaskFunctionsRelatedToTask { get; set; }
    public string DaysNum { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
}