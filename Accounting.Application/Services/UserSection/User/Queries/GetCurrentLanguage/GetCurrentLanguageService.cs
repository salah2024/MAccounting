using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.GetCurrentLanguage;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.UserSection.User.Queries.GetCurrentLanguage;

public class GetCurrentLanguageService: IGetCurrentLanguageService
{
    private readonly IDataBaseContext _context;
    public GetCurrentLanguageService(IDataBaseContext context)
    {
        _context = context;
    }
    public ResultDto<ResultGetCurrentLanguageForUserDto> GetCurrentLanguage(RequestGetCurrentLanguageForUserDto Request)
    {
        var CurrentLanguage = _context.Users.Include(x => x.Language).Where(x => x.Id == Request.UserId)
            .Select(p => new ResultGetCurrentLanguageForUserDto()
            {
                LangName = p.Language.Name,
            }).FirstOrDefault();

        return new ResultDto<ResultGetCurrentLanguageForUserDto>()
        {
            Data = CurrentLanguage,
            IsSuccess = true,
            Message = "The item was returned correctly",
        };
    }
}