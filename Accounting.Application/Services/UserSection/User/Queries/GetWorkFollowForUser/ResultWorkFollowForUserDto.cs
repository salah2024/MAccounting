namespace Accounting.Application.Services.UserSection.User.Queries.GetWorkFollowForUser;

public class ResultWorkFollowForUserDto
{
    public Guid WorkFollowEventStateId { get; set; }
    public Guid WorkFollowId { get; set; }
    public string WorkFollowTypeName { get; set; }
    public Guid RecordId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
}