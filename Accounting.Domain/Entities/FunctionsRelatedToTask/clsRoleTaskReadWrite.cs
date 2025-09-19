using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.ToolsOnForm;

[Table("tblRoleTaskReadWrite")]
public class clsRoleTaskReadWrite:clsBaseEntity
{
    public Guid RoleTaskId { get; set; }
    [ForeignKey("BaseInfo")]
    public Guid NatureTypeSelected { get; set; }
    public virtual clsBaseInfo BaseInfo { get; set; }
    public ICollection<clsRoleTaskReadWriteDate> RoleTaskReadWriteDates { get; set; }
}