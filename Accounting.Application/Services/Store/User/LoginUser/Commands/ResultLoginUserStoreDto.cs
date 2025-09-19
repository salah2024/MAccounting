namespace Accounting.Application.Services.Store.User.LoginUser.Commands;

public class ResultLoginUserStoreDto
{
    public Guid UserId { get; set; }
    public string Token { get; set; }
    public string ResponseCode { get; set; }
    public bool IsVerificationCode { get; set; }
    public bool IsActive { get; set; }
    public List<string?> RoleName { get; set; }
    public Dictionary<Guid,string>? Guilds { get; set; }
}