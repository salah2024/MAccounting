using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Commands.UpdateCurrentLanguage;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Identity;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Commands.UpdateCurrentLanguage;

public class UpdateCurrentLanguageService : IUpdateCurrentLanguageService
{
    private readonly IDataBaseContext _context;
    public UpdateCurrentLanguageService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultUpdateCurrentLanguageDto> UpdateCurrentLanguage(RequestUpdateCurrentLanguageDto request)
    {
        var tokens = new ResultGenerateTokenDto();
        clsUserInfo userInfo = _context.Users.Include(x => x.UserInRoles).ThenInclude(x => x.Role).FirstOrDefault(x => x.Id == request.UserId);
        if (userInfo != null)
        {
            tokens = ApiToken.GenerateNewToken(userInfo.Id.ToString(), request.LanguageId.ToString(), userInfo.FirstName.ToString(), userInfo.LastName.ToString(), DateTime.Now, userInfo.UserInRoles.Select(u => u.Role.Name).ToList());
            userInfo.LanguageId = request.LanguageId;
            _context.SaveChanges();
            return new ResultDto<ResultUpdateCurrentLanguageDto>()
            {
                IsSuccess = true,
                Message = "update was done correctly",
                Data = new ResultUpdateCurrentLanguageDto()
                {
                    IsActive = true,
                    IsVerificationCode = false,
                    RefreshToken = tokens.RefreshToken,
                    Token = tokens.Token,
                    TokenExpire = tokens.TokenExpire,
                    UserId = userInfo.Id,
                }
            };
        }
        else
        {
            return new ResultDto<ResultUpdateCurrentLanguageDto>()
            {
                IsSuccess = true,
                Message = "can not find user",
                Data = new ResultUpdateCurrentLanguageDto()
            };
        }
    }
}