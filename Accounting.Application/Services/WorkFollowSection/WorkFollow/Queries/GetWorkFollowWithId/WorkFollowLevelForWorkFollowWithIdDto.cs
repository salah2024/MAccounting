namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetWorkFollowWithId;

public class WorkFollowLevelForWorkFollowWithIdDto
{
    public string? Receiver { get; set; }
    public int ReceiverType { get; set; }
    public int Order { get; set; }
    public Guid? UserReceiverId { get; set; }
    public Guid? RoleReceiverId { get; set; }
}