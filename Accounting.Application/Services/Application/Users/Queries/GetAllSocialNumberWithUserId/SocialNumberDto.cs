namespace Accounting.Application.Services.Application.Users.Queries.GetAllSocialNumberWithUserId;

public class SocialNumberDto
{
    public Guid SocialMediaId { get; set; }
    public Guid TypeId { get; set; }
    public string TypeName { get; set; }
}