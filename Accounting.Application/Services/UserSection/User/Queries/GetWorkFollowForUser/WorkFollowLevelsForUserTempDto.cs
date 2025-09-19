namespace Accounting.Application.Services.UserSection.User.Queries.GetWorkFollowForUser;

public class WorkFollowLevelsForUserTempDto
{
    public Guid? RoleReceiverId { get; set; }
    public Guid? UserReceiverId { get; set; }
    public int Order { get; set; }
}