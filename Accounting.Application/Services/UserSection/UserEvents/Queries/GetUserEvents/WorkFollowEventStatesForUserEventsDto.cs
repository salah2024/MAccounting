namespace Accounting.Application.Services.UserSection.UserEvents.Queries.GetUserEvents;

public class WorkFollowEventStatesForUserEventsDto
{
    public int WorkFlowLevelNum { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string WorkFlowTypeName { get; set; }
    public Guid RecordId { get; set; }
    public Guid WorkFlowId { get; set; }
    public Guid WorkFlowEventStateId { get; set; }
    public DateTime InsertDateTime { get;set; }
}