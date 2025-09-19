namespace Accounting.Application.Services.UserSection.User.Commands.DeleteUserMedia;

public class RequestDeleteUserInfoMediaDto
{
    public Guid MediaId { get; set; }
    public Guid UserInfoId { get; set; }
}