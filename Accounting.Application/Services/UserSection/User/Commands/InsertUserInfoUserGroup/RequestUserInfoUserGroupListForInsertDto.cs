namespace Accounting.Application.Services.UserSection.User.Commands.InsertUserInfoUserGroup;

public class RequestUserInfoUserGroupListForInsertDto
{
    public List<Guid> lstGroupId { get; set; }
    public Guid UserId { get; set; }
}