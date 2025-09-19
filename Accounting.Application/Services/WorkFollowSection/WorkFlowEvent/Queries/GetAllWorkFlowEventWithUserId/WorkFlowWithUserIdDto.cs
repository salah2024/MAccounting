namespace Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Queries.GetAllWorkFlowEventWithUserId;

public class WorkFlowWithUserIdDto
{
    public bool Status { get; set; }
    public List<WorkFlowLevelWithUserId> lstWorkFlowLevelWithUserIds { get; set; }
}