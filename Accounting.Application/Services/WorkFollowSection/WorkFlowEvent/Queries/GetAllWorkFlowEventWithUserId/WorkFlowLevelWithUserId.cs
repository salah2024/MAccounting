namespace Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Queries.GetAllWorkFlowEventWithUserId;

public class WorkFlowLevelWithUserId
{
    public string ReceiverTitle { get; set; }
    public int Receiver { get; set; }
    public Guid? UserId { get; set; }
    public Guid? RoleId { get; set; }
    public int Order { get; set; }
}