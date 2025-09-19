using Accounting.Domain.Entities.BaseInfo;
using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.WorkFollow;

[Table("tblWorkFollow")]
public class clsWorkFollow:clsBaseEntity
{
    [ForeignKey("WorkFollowType")]
    public Guid WorkFollowTypeId { get; set; }
    public clsBaseInfo WorkFollowType { get; set; }
    public virtual ICollection<clsWorkFollowEvent> WorkFollowEvents { get; set; }
    public virtual ICollection<clsWorkFollowLevel> WorkFollowLevels { get; set; }
    public virtual ICollection<clsWorkFollowActiveDeActiveDate> WorkFollowActiveDeActiveDates { get; set; }
        
}