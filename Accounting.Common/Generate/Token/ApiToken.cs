using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Accounting.Common.Generate.Token;

public class ApiToken
{
    private const string JwtSecretKey = "{16D9BBF8-FA00-4D89-9BB5-99610E95BA70}";
    private const string Issuer = "localhost";
    private const string Audience = "localhost";

    public static string CreateNewToken(string userId)
    {
        var secretKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes("OurVerifyTokenPakhshKurdistan"));
        var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
        var tokenOption = new JwtSecurityToken(
            issuer: "http://localhost:7129",
            claims: new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            },
            expires: DateTime.Now.AddMinutes(43200),
            signingCredentials: signinCredentials
        );
        var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOption);
        return tokenString;
    }

    public static ResultGenerateTokenDto GenerateNewToken(string userId, string languageId, string firstName, string lastName, DateTime tokenExpire, List<string> roles)
    {
        string rolesString = string.Join(",", roles);
        // var tokenExpireDate = tokenExpire.AddMinutes(20);
        var tokenExpireDate = tokenExpire.AddDays(20);
        // var refreshTokenExpireDate = tokenExpire.AddMinutes(60);
        var refreshTokenExpireDate = tokenExpire.AddDays(60);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim("Roles", rolesString),
            new Claim("UserId", userId.ToString()),
            new Claim("UserFirstName", firstName.ToString()),
            new Claim("UserLastName", lastName.ToString()),
            new Claim("LanguageId", languageId.ToString()),
            new Claim("TokenExpire", tokenExpireDate.ToString())
        };

        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSecretKey));
        var credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: "localhost",
            audience: "localhost",
            expires: tokenExpireDate,
            notBefore: DateTime.Now,
            claims: claims,
            signingCredentials: credentials
        );
        var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);
        var refreshToken = Guid.NewGuid().ToString();
        return new ResultGenerateTokenDto()
        {
            Token = jwtToken,
            RefreshToken = refreshToken,
            TokenExpire = tokenExpireDate,
            RefreshTokenExpire = refreshTokenExpireDate
        };
    }
    public static ResultGetTokenDto GetDataFromToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(JwtSecretKey);
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = Issuer,
            ValidateAudience = true,
            ValidAudience = Audience,
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };

        ClaimsPrincipal claimsPrincipal = tokenHandler.ValidateToken(token, tokenValidationParameters, out _);
        var userId = claimsPrincipal.FindFirst("UserId")?.Value;
        var languageId = claimsPrincipal.FindFirst("LanguageId")?.Value;
        var firstName = claimsPrincipal.FindFirst("UserFirstName")?.Value;
        var lastName = claimsPrincipal.FindFirst("UserLastName")?.Value;
        var roles = claimsPrincipal.FindFirst("Roles")?.Value;

        return new ResultGetTokenDto()
        {
            UserId = userId,
            LanguageId = languageId,
            FullName = $"{firstName} {lastName}",
            HasManagerRole = roles.Contains("Manager"),
            HasOperatorRole = roles.Contains("Operator")
        };
    }

    public static UserTokenDto DeserializeUserToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(JwtSecretKey);
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = Issuer,
            ValidateAudience = true,
            ValidAudience = Audience,
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };

        ClaimsPrincipal claimsPrincipal = tokenHandler.ValidateToken(token, tokenValidationParameters, out _);
        var userId = claimsPrincipal.FindFirst("UserId")?.Value;
        var languageId = claimsPrincipal.FindFirst("LanguageId")?.Value;

        return new UserTokenDto
        {
            UserId = Guid.Parse(userId),
            LanguageId = Guid.Parse(languageId)
        };
    }
}