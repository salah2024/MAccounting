namespace Accounting.Application.Services.WorkFollowSection.WorkFollowEvent.Commands.WorkFlowEventWithOutIdea;

public class WorkFlowEventWithOutIdeaDto
{
    public Guid WorkFlowEventStateId { get; set; }
    public Guid UserId { get; set; }
    public string Description { get; set; }
}