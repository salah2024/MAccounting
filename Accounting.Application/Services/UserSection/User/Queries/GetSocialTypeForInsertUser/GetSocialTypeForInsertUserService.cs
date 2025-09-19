using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.UserSection.User.Queries.GetSocialTypeForInsertUser;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.UserSection.User.Queries.GetSocialTypeForInsertUser;

public class GetSocialTypeForInsertUserService: IGetSocialTypeForInsertUserService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetSocialTypeForInsertUserService(IDataBaseContext context)
    {
        _context = context;
    }
    public async Task<ResultDto<List<ResultGetSocialTypeForInsertUserDto>>> GetSocialTypeForInsertUser()
    {
        var socialType = await _context.BaseInfos.Include(b => b.BaseInfoType)
            .Where(x => x.BaseInfoType.Name.ToLower() == "socialnumbertype").Select(i =>
                new ResultGetSocialTypeForInsertUserDto()
                {
                    SocialId = i.ID,
                    SocialName = i.Name
                }).ToListAsync();
        return new ResultDto<List<ResultGetSocialTypeForInsertUserDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = socialType,
            ListCount = socialType.Count()
        };
    }
}