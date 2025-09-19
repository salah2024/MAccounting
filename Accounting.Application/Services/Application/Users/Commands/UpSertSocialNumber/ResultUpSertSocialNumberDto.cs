namespace Accounting.Application.Services.Application.Users.Commands.UpSertSocialNumber;

public class ResultUpSertSocialNumberDto
{
    public Guid UserInfoId { get; set; }
    public Guid SocialMediaId { get; set; }
    public Guid TypeId { get; set; }
    public string Message { get; set; }
    public Type Type { get; set; }
}
public enum Type
{
    Update,
    Insert
}