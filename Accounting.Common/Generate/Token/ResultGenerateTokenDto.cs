namespace Accounting.Common.Generate.Token;

public class ResultGenerateTokenDto
{
    public string Token { get; set; }
    public string RefreshToken { get; set; }
    public DateTime TokenExpire { get; set; }
    public DateTime RefreshTokenExpire { get; set; }
}