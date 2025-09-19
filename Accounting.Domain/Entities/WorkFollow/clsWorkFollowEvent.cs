using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.WorkFollow;

[Table("tblWorkFollowEvent")]
public class clsWorkFollowEvent:clsBaseEntity
{
    [ForeignKey("WorkFollow")]
    public Guid WorkFollowId { get; set; }
    public clsWorkFollow WorkFollow { get; set; }
    public Guid RecordId { get; set; }
    public virtual ICollection<clsWorkFollowEventState> WorkFollowEventStates { get; set; }
}