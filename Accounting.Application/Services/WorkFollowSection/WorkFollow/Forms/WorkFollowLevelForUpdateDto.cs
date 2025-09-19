namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Forms;

public class WorkFollowLevelForUpdateDto
{
    public int ReceiverType { get; set; }
    public Guid? ReceiverRoleId { get; set; }
    public Guid? ReceiverUserId { get; set; }
    public int Order { get; set; }
}