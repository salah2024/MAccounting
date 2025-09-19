namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;

public class WorkFollowForUpdateFrm
{
    public Guid WorkFollowId { get; set; }
    public List<WorkFollowLevelForUpdateDto>? lstWorkFollowLevel { get; set; }
}