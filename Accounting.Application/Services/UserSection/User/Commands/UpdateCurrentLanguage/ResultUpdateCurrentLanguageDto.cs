namespace Accounting.Application.Services.UserSection.User.Commands.UpdateCurrentLanguage;

public class ResultUpdateCurrentLanguageDto
{
    public Guid UserId { get; set; }
    public string Token { get; set; }
    public DateTime TokenExpire { get; set; }
    public string RefreshToken { get; set; }
    public bool IsVerificationCode { get; set; }
    public bool IsActive { get; set; }
    public List<string> RoleName { get; set; }
}