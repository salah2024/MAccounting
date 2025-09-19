namespace Accounting.Application.Services.Application.Users.Commands.LoginUser;

public class ResultLoginUserInAppDto
{
    public Guid UserId { get; set; }
    public string Token { get; set; }
    public DateTime TokenExpire { get; set; }
    public string RefreshToken { get; set; }
    public bool IsVerificationCode { get; set; }
    public bool IsActive { get; set; }
    public List<string> RoleName { get; set; }
    public List<string> TaskNames { get; set; }
}