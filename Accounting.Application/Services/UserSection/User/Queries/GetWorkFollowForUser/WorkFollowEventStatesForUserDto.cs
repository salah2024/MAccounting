namespace Accounting.Application.Services.UserSection.User.Queries.GetWorkFollowForUser;

public class WorkFollowEventStatesForUserDto
{
    public Guid Id { get; set; }
    public Guid WorkFollowId { get; set; }
    public Guid RecordId { get; set; }
    public int LevelNum { get; set; }
    public string Description { get; set; }
    public string Title { get; set; }
}