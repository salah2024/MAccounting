namespace Accounting.Application.Services.Application.Users.Commands.UpSertSocialNumber;

public class RequestUpSertSocialNumberDto
{
    public Guid UserSocialMediaId { get; set; }
    public Guid UserInfoId { get; set; }
    public Guid TypeId { get; set; }
    public string MobileNumber { get; set; }
}