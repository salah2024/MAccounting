namespace Accounting.Application.Services.Application.Users.Queries.GetAllSocialNumberWithUserId;

public class ResultGetAllSocialNumberWithUserIdDto
{
    public Guid UserInfoId { get; set; }
    public List<SocialNumberDto> SocialNumbers { get; set; } 
}