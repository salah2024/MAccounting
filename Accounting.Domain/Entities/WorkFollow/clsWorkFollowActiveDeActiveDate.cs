using Accounting.Domain.Entities.Commons;
using System.ComponentModel.DataAnnotations.Schema;

namespace Accounting.Domain.Entities.WorkFollow;

[Table("tblWorkFollowActiveDeActiveDate")]
public class clsWorkFollowActiveDeActiveDate : clsBaseEntity
{
    [ForeignKey("WorkFollow")]
    public Guid WorkFollowId { get; set; }
    public clsWorkFollow WorkFollow { get; set; }
    /// <summary>
    /// True=>Active
    /// False=>DeActive
    /// </summary>
    public bool Status { get; set; } = true;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}