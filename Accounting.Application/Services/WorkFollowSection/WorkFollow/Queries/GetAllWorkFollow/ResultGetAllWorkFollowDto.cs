namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllWorkFollow;

public class ResultGetAllWorkFollowDto
{
    public Guid Id { get; set; }
    public string WorkFollowName { get; set; }
    public bool IsActive { get; set; }
    public List<WorkFollowLevelForGetAllWorkFollowDto> lstWorkFollowLevel { get; set; }
}