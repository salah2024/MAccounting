using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.ToolsOnForm;

[Table("tblRoleTaskReadWriteDate")]
public class clsRoleTaskReadWriteDate:clsBaseEntity
{
    [ForeignKey("RoleTaskReadWrite")]
    public Guid RoleTaskReadWriteId { get; set; }
    public clsRoleTaskReadWrite RoleTaskReadWrite { get; set; }
    public string DaysNum { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
}