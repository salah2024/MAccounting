namespace Accounting.Application.Services.WorkFollowSection.WorkFlowEvent.Commands.WorkFlowEventConfirmReject;

public class WorkFlowEventConfirmRejectDto
{
    public Guid workFlowEventStateId { get; set; }
    //public Guid workFollowId { get; set; }
    //public Guid recordId { get; set; }
    public bool confirm { get; set; }//true=confirm/false=reject
    public string description { get; set; }
}