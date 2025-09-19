namespace Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Queries.GetAllWorkFlowEventWithUserId;

public class ResultGetAllWorkFlowWithUserIdDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int WorkFlowLevelNum { get; set; }
    public string WorkFlowName { get; set; }
    public Guid WorkFlowTypeId { get; set; }
}