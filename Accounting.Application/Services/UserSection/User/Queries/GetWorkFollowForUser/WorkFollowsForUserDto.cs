namespace Accounting.Application.Services.UserSection.User.Queries.GetWorkFollowForUser;

public class WorkFollowsForUserDto
{
    public Guid WorkFollowId { get; set; }
    public string WorkFollowTypeName { get; set; }
    public List<WorkFollowLevelsForUserTempDto> lstWorkFollowLevels { get; set; }
}