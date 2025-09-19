using Accounting.Application.Interface.UserSection.User.Commands.RefreshToken;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.Helpers;
using Microsoft.EntityFrameworkCore;
using Accounting.Domain.Entities.UserManager;

namespace Accounting.Application.Services.UserSection.User.Commands.RefreshToken;

public class RefreshTokenService: IRefreshTokenService
{
    private IDataBaseContext _context;

    public RefreshTokenService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultRefreshTokenDto> RefreshToken(RequestRefreshTokenDto request)
    {
        ResultGenerateTokenDto tokens;
        var tokenRefresh = SecurityHelper.Getsha256Hash(request.TokenRefresh);
        var newTokenRefresh = Guid.NewGuid();
        var user = _context.UserTokenJwts.Include(u=>u.UserInfo).ThenInclude(p=>p.UserInRoles).ThenInclude(x=>x.Role).FirstOrDefault(u => u.TokenRefreshHash == tokenRefresh);
        if (user != null)
        {
            if (user.TokenRefreshExpire < DateTime.Now)
            {
                return new ResultDto<ResultRefreshTokenDto>()
                {
                    IsSuccess = false,
                    Message = "Token Expire",
                    Data = new ResultRefreshTokenDto()
                };
            }
            else
            {
                
                //var x =  (user.UserInfo.Id.ToString(), user.UserInfo.LanguageId.ToString(), user.UserInfo.FirstName.ToString(), user.UserInfo.LastName.ToString(),DateTime.Now);
                tokens = ApiToken.GenerateNewToken(user.UserInfo.Id.ToString(), user.UserInfo.LanguageId.ToString(), user.UserInfo.FirstName.ToString(), user.UserInfo.LastName.ToString(),DateTime.Now,user.UserInfo.UserInRoles.Select(u=>u.Role.Name).ToList());
                clsUserTokenJWT userTokenJwt = new clsUserTokenJWT()
                {
                    TokenHash = SecurityHelper.Getsha256Hash(tokens.Token),
                    TokenExpire = tokens.TokenExpire,
                    TokenRefreshHash = SecurityHelper.Getsha256Hash(tokens.RefreshToken),
                    TokenRefreshExpire = tokens.RefreshTokenExpire,
                    UserInfoId = user.UserInfo.Id,
                };
                user.IsDeleted = true;
                user.TokenRefreshHash = null;
                _context.UserTokenJwts.Add(userTokenJwt);
                _context.SaveChanges();
                return new ResultDto<ResultRefreshTokenDto>()
                {
                    IsSuccess = true,
                    Message = "the new token is created successfully",
                    Data = new ResultRefreshTokenDto()
                    {
                        RefreshToken = tokens.RefreshToken,
                        Token = tokens.Token
                    }
                };
            }
        }
        else
        {
            return new ResultDto<ResultRefreshTokenDto>()
            {
                IsSuccess = false,
                Message = "User Not Found",
                Data = new ResultRefreshTokenDto()
            };
        }
            
    }
}