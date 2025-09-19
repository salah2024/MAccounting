namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetWorkFollowWithId;

public class ResultWorkFollowWithIdDto
{
    public string WorkFollowName { get; set; }
    public List<WorkFollowLevelForWorkFollowWithIdDto> lstWorkFollowLevel { get; set; }
}