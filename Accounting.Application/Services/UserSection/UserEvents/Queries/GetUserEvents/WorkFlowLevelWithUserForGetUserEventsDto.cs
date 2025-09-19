namespace Accounting.Application.Services.UserSection.UserEvents.Queries.GetUserEvents;

public class WorkFlowLevelWithUserForGetUserEventsDto
{
    public int LevelNum { get; set; }
    public bool Status { get; set; }
    public Guid WorkFlowId { get; set; }
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public int ReceiverType { get; set; }
}