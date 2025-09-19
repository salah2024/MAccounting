namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;

public class WorkFollowForInsertFrm
{
    public Guid WorkFollowTypeId { get; set; }
    public List<WorkFollowLevelForInsertDto>? lstWorkFollowLevel { get; set; }
}