namespace Accounting.Application.Services.UserSection.User.Commands.InsertUserRole;

public class RequestUserRoleListForInsertDto
{
    public List<Guid> lstRoleId { get; set; }
    public Guid UserId { get; set; }
}