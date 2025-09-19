namespace Accounting.Application.Services.WorkFollowSection.WorkFollow.Queries.GetAllUsersWithRoleIdForWorkFollow;

public class ResultAllUsersForWorkFollowDto
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public string FullName { get; set; }
}